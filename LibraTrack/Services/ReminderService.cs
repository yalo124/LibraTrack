using LibraTrack.Data;
using LibraTrack.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraTrack.Services;
public class ReminderService
{
    private const int DueSoonDays = 2;
    private readonly ApplicationDbContext _context;
    public ReminderService(ApplicationDbContext context) => _context = context;

    public async Task RunAsync()
    {
        var DateNow = DateTime.Now;

        //borrowed-items that are overdue or due within the next 2 days
        var items = await _context.Borrowings
            .Include(b => b.Copy).ThenInclude(c => c!.Book)
            .Where(b => b.ReturnDate == null && b.DueDate < DateTime.Now.AddDays(DueSoonDays))
            .ToListAsync();
        if(items.Count == 0)
        {
            return;
        }

        var ids = items.Select(b => b.BorrowingId).ToList();
        var existing = await _context.Notifications
            .Where(n => n.BorrowingId != null && ids.Contains(n.BorrowingId.Value) && (n.Type == Notification_Type.Reminder || n.Type == Notification_Type.Overdue))
            .ToListAsync();

        foreach(var i in items)
        {
            string title = i.Copy!.Book!.Title;
            if(i.DueDate < DateNow)
            {   
                int days = (DateNow.Date - i.DueDate.Date).Days;
                string message = days <= 0 ? $"The book: \"{title}\", was due today and is now overdue. Please return it to the library." : $"The book: \"{title}\", is {days} day(s) overdue. Please return it to the library.";

                var note = existing.FirstOrDefault(n => n.BorrowingId == i.BorrowingId && n.Type == Notification_Type.Overdue);
                if(note == null)
                {
                    _context.Notifications.Add(new Notification
                    {
                        UserId = i.UserId,
                        BorrowingId = i.BorrowingId,
                        Type = Notification_Type.Overdue,
                        Message = message,
                        CreatedDate = DateNow
                    });
                } else if (note.Message != message){
                    note.Message = message;
                    note.CreatedDate = DateNow;
                    note.IsRead = false;
                } 
            } else if (!existing.Any(n => n.BorrowingId == i.BorrowingId && n.Type == Notification_Type.Reminder)){
                int left = (i.DueDate.Date - DateNow.Date).Days;
                string when = left <= 0 ? "today" : left == 1 ? "tomorrow" : $"in {left} days";
                _context.Notifications.Add(new Notification
                {
                    UserId = i.UserId,
                    BorrowingId = i.BorrowingId,
                    Type = Notification_Type.Reminder,
                    Message = $"The book: \"{title}\", is due {when} ({i.DueDate:MMM d}).",
                    CreatedDate = DateNow
                });
            }
        }
        await _context.SaveChangesAsync();
    }
}
