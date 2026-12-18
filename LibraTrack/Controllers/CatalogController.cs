using LibraTrack.Data;
using LibraTrack.Models;
using LibraTrack.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LibraTrack.Controllers;

[AllowAnonymous]   // Guests allowed: no login or role needed for browsing
public class CatalogController : Controller
{
    private readonly ApplicationDbContext _db;
    private const int PageSize = 10;   // books per page

    public CatalogController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(int? categoryId, int page = 1)
    {
        if (page < 1) page = 1;

        var books = _db.Books.AsNoTracking().Where(b => !b.IsDeleted);

        if (categoryId != null)
            books = books.Where(b => b.CategoryId == categoryId);

        var total = await books.CountAsync();   // now counts only the chosen category

        var items = await books
            .Include(b => b.Category)
            .Include(b => b.Copies.Where(c => !c.IsDeleted))
            .OrderBy(b => b.Title)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var categories = await _db.Categories.AsNoTracking()
            .OrderBy(c => c.Name).ToListAsync();

        return View(new PagedResult<Book>
        {
            Items = items,
            Page = page,
            PageSize = PageSize,
            TotalItems = total,
            CategoryId = categoryId,
            Categories = categories
        });
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var book = await _db.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .Include(b => b.Copies.Where(c => !c.IsDeleted))
            .FirstOrDefaultAsync(b => b.BookId == id && !b.IsDeleted);

        if (book == null) return NotFound();

        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var active = new[] { ReservationStatus.Pending, ReservationStatus.Approved, ReservationStatus.OnHold };

            // The logged-in user's own live reservation or waitlist spot for this book (or null)
            var mine = await _db.Reservations.AsNoTracking()
                .FirstOrDefaultAsync(r => r.UserId == userId && r.BookId == book.BookId && active.Contains(r.Status));
            ViewBag.MyReservation = mine;

            // Waiting people who joined earlier, plus one = this user's place in line
            if (mine?.Status == ReservationStatus.Pending)
            {
                var joinedAt = mine.ReservedDate;
                ViewBag.MyPosition = await _db.Reservations.CountAsync(r =>
                    r.BookId == book.BookId && r.Status == ReservationStatus.Pending && r.ReservedDate < joinedAt) + 1;
            }
        }

        return View(book);
    }
}