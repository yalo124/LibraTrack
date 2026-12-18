using LibraTrack.Data;
using LibraTrack.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LibraTrack.Controllers;

[Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Librarian}, {AppRoles.Student}, {AppRoles.StaffFaculty}")]
public class RemindersController : Controller
{
    private readonly ApplicationDbContext _db;
    public RemindersController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var items = await _db.Notifications
            .Where(n => n.UserId == userId && (n.Borrowing == null || n.Borrowing.ReturnDate == null))
            .OrderByDescending(n => n.CreatedDate)
            .ToListAsync();

        ViewBag.NewIds = items.Where(n => !n.IsRead).Select(n => n.NotificationId).ToHashSet();
        foreach(var i in items)
        {
            i.IsRead = true;
        }
        await _db.SaveChangesAsync();

        return View(items);
    }
}

