using LibraTrack.Data;
using LibraTrack.Models;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;

namespace LibraTrack.Services;
public class ReservationQueue
{
    private const int PickupDays = 3;
    private readonly ApplicationDbContext _context;
    public ReservationQueue(ApplicationDbContext context) => _context = context;

    //a copy just became free then give it to the first person in waiting or mark it available if no waitlist
    public async Task PassCopyOnAsync(BookCopy copy)
    {
        var next = await _context.Reservations
            .Include(r => r.Book)
            .Where(r => r.BookId == copy.BookId && r.Status == ReservationStatus.Pending)
            .OrderBy(r => r.ReservedDate)
            .FirstOrDefaultAsync();

        if (next == null)
        {
            copy.Status = CopyStatus.Available;
            return;
        }

        copy.Status = CopyStatus.Reserved;
        next.Status = ReservationStatus.OnHold;
        next.CopyId = copy.CopyId;
        next.ExpiryDate = DateTime.Now.AddDays(PickupDays);

        // NEW: fix the queue numbers
        next.QueuePosition = null;   // this person is no longer waiting
        var behind = await _context.Reservations
            .Where(r => r.BookId == copy.BookId && r.Status == ReservationStatus.Pending
                     && r.ReservationId != next.ReservationId)
            .ToListAsync();
        foreach (var p in behind) p.QueuePosition--;   // everyone behind moves up one

        _context.Notifications.Add(new Notification
        {
            UserId = next.UserId,
            Type = Notification_Type.Reservation,
            Message = $"\"{next.Book!.Title}\" is ready for you. Pick it up at {copy.Branch ?? "library"} by {next.ExpiryDate:MMM d}.",
            CreatedDate = DateTime.Now
        });
    }


    //expire every approved or onhold reservation that is past its expiration date
    public async Task<int> ReleaseExpiredAsync()
    {
        var now = DateTime.Now;
        var expired = await _context.Reservations
            .Include(r => r.Book)
            .Include(r => r.Copy)
            .Where(r => (r.Status == ReservationStatus.Approved || r.Status == ReservationStatus.OnHold) && r.ExpiryDate != null && r.ExpiryDate < now)
            .ToListAsync();


        foreach (var r in expired)
        {
            r.Status = ReservationStatus.Expired;
            _context.Notifications.Add(new Notification
            {
                UserId = r.UserId,
                Type = Notification_Type.Reservation,
                Message = $"Your reservation for \" {r.Book!.Title}\" expired because it was not picked up.",
                CreatedDate = now
            });

            if(r.Copy != null)
            {
                await PassCopyOnAsync(r.Copy);
            }

            await _context.SaveChangesAsync();
        }

        return expired.Count;
    }

}
