using LibraTrack.Data;
using LibraTrack.Models;
using LibraTrack.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace LibraTrack.Areas.Identity.Pages.Account.Manage;

[Authorize]
public class BorrowHistoryModel : PageModel
{
    private const int PageSize = 10;
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public BorrowHistoryModel(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    { _db = db; _userManager = userManager; }

    [BindProperty(SupportsGet = true)] public HistoryStatus Status { get; set; } = HistoryStatus.All;
    [BindProperty(SupportsGet = true)] public DateTime? From { get; set; }
    [BindProperty(SupportsGet = true)] public DateTime? To { get; set; }
    [BindProperty(SupportsGet = true)] public int PageNumber { get; set; } = 1;

    public PagedResult<BorrowHistoryRow> History { get; set; } = new() { Page = 1, PageSize = PageSize };

    public async Task<IActionResult> OnGetAsync()
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null) return NotFound();

        if (From.HasValue && To.HasValue && From > To)
        {
            ModelState.AddModelError(string.Empty, "The 'From' date must be on or before the 'To' date.");
            return Page();
        }

        var now = DateTime.Now;
        var query = _db.Borrowings.AsNoTracking().ForUser(userId);

        switch (Status)
        {
            case HistoryStatus.Active: query = query.Where(b => b.ReturnDate == null && b.DueDate >= now); break;
            case HistoryStatus.Overdue: query = query.Where(b => b.ReturnDate == null && b.DueDate < now); break;
            case HistoryStatus.Returned: query = query.Where(b => b.ReturnDate != null); break;
        }
        if (From.HasValue) { var from = From.Value.Date; query = query.Where(b => b.BorrowDate >= from); }
        if (To.HasValue) { var toExclusive = To.Value.Date.AddDays(1); query = query.Where(b => b.BorrowDate < toExclusive); }

        int total = await query.CountAsync();
        int totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
        int page = Math.Clamp(PageNumber, 1, totalPages);

        var rows = await query
            .Skip((page - 1) * PageSize).Take(PageSize)
            .Select(b => new BorrowHistoryRow
            {
                BorrowingId = b.BorrowingId,
                BookTitle = b.Copy!.Book!.Title,
                Barcode = b.Copy.Barcode,
                BorrowDate = b.BorrowDate,
                DueDate = b.DueDate,
                ReturnDate = b.ReturnDate
            })
            .ToListAsync();

        foreach (var r in rows)
        {
            if (r.ReturnDate != null) r.Status = "Returned";
            else if (r.DueDate < now) { r.Status = "Overdue"; r.DaysOverdue = (now.Date - r.DueDate.Date).Days; }
            else r.Status = "Active";
        }

        History = new PagedResult<BorrowHistoryRow> { Items = rows, Page = page, PageSize = PageSize, TotalItems = total };
        return Page();
    }
}
