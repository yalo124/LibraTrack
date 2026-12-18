using System.Security.Claims;
using LibraTrack.Data;
using LibraTrack.Models;
using LibraTrack.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraTrack.Controllers;

[Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Librarian}")]
public class BorrowReturnController : Controller
{
    // Borrowing rules per borrower type
    private const int StudentLoanDays = 7;
    private const int FacultyLoanDays = 14;
    private const int StudentMaxBorrowings = 3;
    private const int FacultyMaxBorrowings = 5;


    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _users;   // already registered by AddDefaultIdentity
    private readonly ReservationQueue _queue;

    public BorrowReturnController(ApplicationDbContext db, UserManager<ApplicationUser> users,
                                  ReservationQueue queue)
    { _db = db; _users = users; _queue = queue; }

    private IActionResult Fail(string message)
    {
        TempData["Error"] = message;
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Index() => View();

    // ---------------- 6.2 BORROW ----------------
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Borrow(string? schoolId, string? barcode)
    {
        schoolId = (schoolId ?? "").Trim();
        barcode = (barcode ?? "").Trim();
        if (schoolId.Length == 0 || barcode.Length == 0)
            return Fail("Enter the borrower's ID and the copy barcode.");

        // 1) Who is borrowing? (staff find the SchoolId with Quick Search)
        var borrower = await _db.Users.FirstOrDefaultAsync(u => u.SchoolId == schoolId);
        if (borrower == null) return Fail($"No user with ID \"{schoolId}\".");

        // Student, Staff/Faculty, Librarian, and   System Admin accounts may borrow
        bool isFaculty = await _users.IsInRoleAsync(borrower, AppRoles.StaffFaculty);
        bool isStudent = await _users.IsInRoleAsync(borrower, AppRoles.Student);
        bool isLibrarian = await _users.IsInRoleAsync(borrower, AppRoles.Librarian);
        bool isAdmin = await _users.IsInRoleAsync(borrower, AppRoles.Admin);

        if (isAdmin || isLibrarian || (!isFaculty && !isStudent))
            return Fail("This account is not allowed to borrow books.");

        // If an account somehow has both roles, the more generous faculty rules apply
        int loanDays = isFaculty ? FacultyLoanDays : StudentLoanDays;
        int maxBorrowings = isFaculty ? FacultyMaxBorrowings : StudentMaxBorrowings;

        // 2) Which physical copy? (barcode is unique, see ManageCopiesController.Add)
        var copy = await _db.BookCopies.Include(c => c.Book)
            .FirstOrDefaultAsync(c => c.Barcode == barcode && !c.IsDeleted);
        if (copy == null) return Fail($"No copy with barcode \"{barcode}\".");

        bool reservedDifferentCopy = await _db.Reservations.AnyAsync(r =>
            r.UserId == borrower.Id && r.BookId == copy.BookId && r.CopyId != copy.CopyId &&
            (r.Status == ReservationStatus.Approved || r.Status == ReservationStatus.OnHold));
        if (reservedDifferentCopy)
        {
            TempData["Warning"] = "The borrower already reserved a different copy of this book.";
            return RedirectToAction(nameof(Index));
        }

        // 3) Borrow limit and overdue check
        var active = _db.Borrowings.Where(b => b.UserId == borrower.Id && b.ReturnDate == null);
        if (await active.CountAsync() >= maxBorrowings)
            return Fail($"{borrower.FullName} already has {maxBorrowings} books borrowed (the limit).");
        if (await active.AnyAsync(b => b.DueDate < DateTime.Now))
            return Fail($"{borrower.FullName} has an overdue book. Return it first.");

        // 4) Is the copy free? A Reserved copy may only go to the user it is held for (pickup)
        Reservation? pickup = null;
        if (copy.Status == CopyStatus.Borrowed)
            return Fail("This copy is already borrowed.");
        if (copy.Status == CopyStatus.Reserved)
        {
            pickup = await _db.Reservations.FirstOrDefaultAsync(r => r.CopyId == copy.CopyId &&
                (r.Status == ReservationStatus.Approved || r.Status == ReservationStatus.OnHold));
            if (pickup == null || pickup.UserId != borrower.Id)
                return Fail("This copy is reserved for another user.");
        }

        // 5) Approve: create the Borrowing, mark the copy Borrowed, close the reservation
        var now = DateTime.Now;
        var borrowing = new Borrowing
        {
            CopyId = copy.CopyId,
            UserId = borrower.Id,
            BorrowDate = now,
            DueDate = now.AddDays(loanDays),
            ProcessedById = User.FindFirstValue(ClaimTypes.NameIdentifier)  // the staff member
        };
        _db.Borrowings.Add(borrowing);
        copy.Status = CopyStatus.Borrowed;
        if (pickup != null) pickup.Status = ReservationStatus.Completed;

        try
        {
            await _db.SaveChangesAsync();   // one transaction: all changes succeed or none
        }
        catch (DbUpdateConcurrencyException)  // RowVersion changed: another staff member got there first
        {
            return Fail("This copy was just changed by someone else. Please try again.");
        }

        return RedirectToAction(nameof(Receipt), new { id = borrowing.BorrowingId });
    }

    // ---------------- 6.3 RETURN ----------------
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(string? barcode)
    {
        barcode = (barcode ?? "").Trim();
        if (barcode.Length == 0) return Fail("Enter the copy barcode.");

        // 1) Verify there is an active borrow for this copy (ReturnDate is still null)
        var borrowing = await _db.Borrowings
            .Include(b => b.Copy).ThenInclude(c => c!.Book)
            .FirstOrDefaultAsync(b => b.Copy!.Barcode == barcode && b.ReturnDate == null);
        if (borrowing == null) return Fail("This copy is not currently borrowed.");


        borrowing.ReturnDate = DateTime.Now;
        await _queue.PassCopyOnAsync(borrowing.Copy!);   // Available, or OnHold + notification for the next user

        if (borrowing.Copy!.Status == CopyStatus.Reserved)
            TempData["Info"] = "A reservation was waiting. The copy is now on hold for the next user.";


        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Fail("This copy was just changed by someone else. Please try again.");
        }

        return RedirectToAction(nameof(Receipt), new { id = borrowing.BorrowingId });
    }

    // ---------------- Receipt (used by both) ----------------
    public async Task<IActionResult> Receipt(int id)
    {
        var b = await _db.Borrowings.AsNoTracking()
            .Include(x => x.User).Include(x => x.Copy).ThenInclude(c => c!.Book)
            .FirstOrDefaultAsync(x => x.BorrowingId == id);
        if (b == null) return NotFound();

        var end = b.ReturnDate ?? DateTime.Now;   // overdue is measured up to the return date, or today if still out
        return View(new ReceiptViewModel
        {
            BorrowingId = b.BorrowingId,
            BorrowerName = b.User!.FullName,
            SchoolId = b.User.SchoolId,
            BookTitle = b.Copy!.Book!.Title,
            Barcode = b.Copy.Barcode,
            BorrowDate = b.BorrowDate,
            DueDate = b.DueDate,
            ReturnDate = b.ReturnDate,
            DaysOverdue = Math.Max(0, (end.Date - b.DueDate.Date).Days)
        });
    }
}