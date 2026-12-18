using LibraTrack.Models;

namespace LibraTrack.Data;
public static class BorrowingQueries
{
    public static IQueryable<Borrowing> ForUser(this IQueryable<Borrowing> query, string userId) => 
        query.Where(b => b.UserId == userId)
        .OrderByDescending(b => b.BorrowDate);
}
