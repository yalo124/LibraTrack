using LibraTrack.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraTrack.Data;
public static class Summary
{
    public static Task<int> CountBorrowedTodayAsync(this ApplicationDbContext db)
    {
        var start = DateTime.Today; // starts today at 00:00
        var end = start.AddDays(1);

        //Comparing the column against a range lets SQL Server use the BorrowDate index
        return db.Borrowings.CountAsync(b => b.BorrowDate >= start && b.BorrowDate < end);
    }

    public static Task<int> CountOverDueAsync(this ApplicationDbContext db) => db.Borrowings.CountAsync(b => b.ReturnDate == null && b.DueDate < DateTime.Now);

    public static Task<int> CountPendingPickupAsync(this ApplicationDbContext db) => db.Reservations.CountAsync(r => r.Status == ReservationStatus.Approved || r.Status == ReservationStatus.OnHold);

}

