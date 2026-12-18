using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using LibraTrack.Data;
using LibraTrack.Models;
using LibraTrack.Services;

namespace LibraTrack.Controllers;

[Authorize]
public class ReservationsController : Controller
{
    private const int MaxActiveReservation = 2;
    private const int PickupDays = 1;

    private readonly ApplicationDbContext _context;
    private readonly ReservationQueue _queue;
    public ReservationsController(ApplicationDbContext context, ReservationQueue queue)
    {
        _context = context;
        _queue = queue;
    }

    private IActionResult Fail(int bookId, string message)
    {
        TempData["Error"] = message;
        return RedirectToAction("Details", "Catalog", new { id = bookId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reserve(int bookId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var book = await _context.Books.FirstOrDefaultAsync(b => b.BookId == bookId && !b.IsDeleted);
        if (book == null)
        {
            return NotFound();
        }

        var error = await CheckEligibilityAsync(userId, bookId);
        if (error != null) { return Fail(bookId, error); }

        if (await _context.Reservations.AnyAsync(r => r.BookId == bookId && r.Status == ReservationStatus.Pending))
        {
            return Fail(bookId, "Other people are already waiting for this book. Please join the waitlist");
        }


        var copy = await _context.BookCopies.Where(c => c.BookId == bookId && !c.IsDeleted && c.Status == CopyStatus.Available).OrderBy(c => c.Branch).ThenBy(C => C.CopyId).FirstOrDefaultAsync();

        if (copy == null)
        {
            return Fail(bookId, "No copy is available right now.");
        }

        copy.Status = CopyStatus.Reserved;

        _context.Reservations.Add(new Reservation
        {
            BookId = bookId,
            UserId = userId,
            CopyId = copy.CopyId,
            Status = ReservationStatus.Approved,
            ReservedDate = DateTime.Now,
            ExpiryDate = DateTime.Now.AddDays(PickupDays)
        });

        _context.Notifications.Add(new Notification
        {
            UserId = userId,
            Type = Notification_Type.Reservation,
            Message = $"Your reservation for \"{book.Title}\" is approved. Please pick it up at {copy.Branch ?? "the library"} by {DateTime.Now.AddDays(PickupDays):MMM d}.",
            CreatedDate = DateTime.Now
        });

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Fail(bookId, "Someone just reserved the last copy. Please try again");
        }

        TempData["Success"] = "Reservation approved. Check your notifications.";
        return RedirectToAction("Details", "Catalog", new { id = bookId });
    }


    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> JoinWaitList(int bookId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var book = await _context.Books.Include(b => b.Copies).FirstOrDefaultAsync(b => b.BookId == bookId && !b.IsDeleted);
        if (book == null)
        {
            return NotFound();
        }

        var error = await CheckEligibilityAsync(userId, bookId);
        if (error != null) { return Fail(bookId, error); }

        var copies = book.Copies.Where(c => !c.IsDeleted).ToList();
        if (!copies.Any())
        {
            return Fail(bookId, "This book has no copies, so there is nothing to wait for.");
        }

        bool userWaiting = await _context.Reservations.AnyAsync(r => r.BookId == bookId && r.Status == ReservationStatus.Pending);
        if (!userWaiting && copies.Any(c => c.Status == CopyStatus.Available))
        {
            return Fail(bookId, "A copy is available right now.");
        }

        int position = await _context.Reservations.CountAsync(r => r.BookId == bookId && r.Status == ReservationStatus.Pending) + 1;

        _context.Reservations.Add(new Reservation
        {
            BookId = bookId,
            UserId = userId,
            Status = ReservationStatus.Pending,
            ReservedDate = DateTime.Now,
            QueuePosition = position
        });

        _context.Notifications.Add(new Notification
        {
            UserId = userId,
            Type = Notification_Type.Reservation,
            Message = $"You joined the waitlist for \"{book.Title}\". You are number {position} in line",
            CreatedDate = DateTime.Now
        });

        await _context.SaveChangesAsync();

        TempData["Success"] = $"You joined the waitlist. You are number {position} in line.";
        return RedirectToAction("Details", "Catalog", new { id = bookId });
    }

    private async Task<string?> CheckEligibilityAsync(string userId, int bookId)
    {
        if (User.IsInRole(AppRoles.Admin) || User.IsInRole(AppRoles.Librarian))
        {
            return "Administrators and librarians cannot reserve books.";
        }

        var active = new[] { ReservationStatus.Pending, ReservationStatus.Approved, ReservationStatus.OnHold };

        if (await _context.Reservations.AnyAsync(r => r.UserId == userId && r.BookId == bookId && active.Contains(r.Status)))
        {
            return "You already have an active reservation for this book."; // eligibility check if the user reserve the same book
        }

        if (await _context.Borrowings.AnyAsync(b => b.UserId == userId && b.ReturnDate == null && b.Copy!.BookId == bookId))
        {
            return "You are currently borrowing this book"; //check if the user already have the book and tried to reserve the same book
        }


        if (await _context.Borrowings.AnyAsync(b => b.UserId == userId && b.ReturnDate == null && b.DueDate < DateTime.Now))
        {
            return "You have an overdue book. Please return it before reserving"; // check overdue book of user
        }

        if (await _context.Reservations.CountAsync(r => r.UserId == userId && active.Contains(r.Status)) >= MaxActiveReservation)
        {
            return $"You can only have {MaxActiveReservation} active reservations.";
        }

        return null;
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int reservationId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var r = await _context.Reservations
            .Include(x => x.Book).Include(x => x.Copy)
            .FirstOrDefaultAsync(x => x.ReservationId == reservationId && x.UserId == userId);
        if (r == null) return NotFound();

        if (r.Status is not (ReservationStatus.Pending or ReservationStatus.Approved or ReservationStatus.OnHold))
            return Fail(r.BookId, "This reservation can no longer be cancelled.");

        bool wasWaiting = r.Status == ReservationStatus.Pending;
        r.Status = ReservationStatus.Cancelled;

        if (wasWaiting)
        {
            var behind = await _context.Reservations
                .Where(x => x.BookId == r.BookId && x.Status == ReservationStatus.Pending && x.ReservedDate > r.ReservedDate)
                .ToListAsync();
            foreach (var x in behind) x.QueuePosition--;
        }
        else if (r.Copy != null)
        {
            await _queue.PassCopyOnAsync(r.Copy);
        }

        _context.Notifications.Add(new Notification
        {
            UserId = userId,
            Type = Notification_Type.Reservation,
            Message = $"You cancelled your reservation for \"{r.Book!.Title}\".",
            CreatedDate = DateTime.Now
        });

        await _context.SaveChangesAsync();
        TempData["Success"] = "Reservation cancelled.";
        return RedirectToAction("Details", "Catalog", new { id = r.BookId });
    }

}