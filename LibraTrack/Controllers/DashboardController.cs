using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using LibraTrack.Data;
using LibraTrack.Models;
using LibraTrack.ViewModels;

namespace LibraTrack.Controllers;

[Authorize(Roles = $"{AppRoles.Admin}, {AppRoles.Librarian}")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _db;
    public DashboardController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var DateNow = DateTime.Now;
        var vm = new DashboardViewModel
        {
            //3 counts from dashboardviewmodel and summaryQueries
            BorrowedToday = await _db.CountBorrowedTodayAsync(),
            OverdueCount = await _db.CountOverDueAsync(),
            PendingPickups = await _db.CountPendingPickupAsync(),

            //borrowed list
            Borrowed = await _db.Borrowings.AsNoTracking().Where(b=>b.ReturnDate==null).OrderByDescending(b=>b.BorrowDate)
            .Select(b=> new BorrowRow {
                BorrowerName = b.User!.FullName,
                SchoolId = b.User.SchoolId,
                BookTitle = b.Copy!.Book!.Title,
                Barcode = b.Copy.Barcode,
                Branch = b.Copy.Branch,
                BorrowDate = b.BorrowDate,
                DueDate = b.DueDate
            })
            .ToListAsync(),


            //pickup list
            PickUps = await _db.Reservations.AsNoTracking().Where(r => r.Status == ReservationStatus.Approved || r.Status == ReservationStatus.OnHold).OrderBy(r=> r.ExpiryDate)
            .Select(r => new PickupRow
            {
                BorrowerName = r.User!.FullName,
                SchoolId = r.User.SchoolId,
                BookTitle = r.Book!.Title,
                Barcode = r.Copy.Barcode,
                Branch = r.Copy != null ? r.Copy.Branch: null,
                ExpiryDate = r.ExpiryDate
            })
            .ToListAsync(),

            //overdue list
            Overdue = await _db.Borrowings.AsNoTracking().Where(o => o.ReturnDate == null && o.DueDate < DateNow).OrderBy(o => o.DueDate)
            .Select(o => new OverdueRow
            {
                BorrowerName = o.User!.FullName,
                SchoolId = o.User.SchoolId,
                BookTitle = o.Copy!.Book!.Title,
                Barcode = o.Copy.Barcode,
                DueDate = o.DueDate
            })
            .ToListAsync() 
        };
        return View(vm);
    }
}
