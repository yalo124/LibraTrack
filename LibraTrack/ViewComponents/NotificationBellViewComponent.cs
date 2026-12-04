using System.Security.Claims;
using LibraTrack.Data;
using LibraTrack.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraTrack.ViewComponents;

public record BellInfo(int Unread, bool HasOverDue);

public class NotificationBellViewComponent : ViewComponent
{
    private readonly ApplicationDbContext _db;
    public NotificationBellViewComponent(ApplicationDbContext db) => _db = db;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        if(userId == null)
        {
            return Content("");
        }

        var unread = _db.Notifications.Where(n => n.UserId == userId && !n.IsRead && (n.Borrowing == null || n.Borrowing.ReturnDate == null));

        return View(new BellInfo(
            await unread.CountAsync(),
            await unread.AnyAsync(n => n.Type == Notification_Type.Overdue)
            ));
    }
}