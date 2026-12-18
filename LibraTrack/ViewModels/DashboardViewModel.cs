namespace LibraTrack.ViewModels;

public class BorrowRow
{
    public string BorrowerName { get; set; } = "";
    public string SchoolId { get; set; } = "";
    public string BookTitle { get; set; } = "";
    public string Barcode { get; set; } = "";
    public string? Branch { get; set; } = "";
    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }
}

public class OverdueRow
{
    public string BorrowerName { get; set; } = "";
    public string SchoolId { get; set; } = "";
    public string BookTitle { get; set; } = "";
    public string Barcode { get; set; } = "";
    public DateTime DueDate { get; set; }

    public int DaysOverdue => Math.Max(0, (DateTime.Now.Date - DueDate.Date).Days); //same day counting sa reminder service
}

public class PickupRow
{
    public string BorrowerName { get; set; } = "";
    public string SchoolId { get; set; } = "";
    public string BookTitle { get; set; } = "";
    public string Barcode { get; set; } = "";
    public string? Branch { get; set; } = "";
    public DateTime? ExpiryDate { get; set; }
}
public class DashboardViewModel
{
    public int BorrowedToday { get; set; }
    public int OverdueCount { get; set; }
    public int PendingPickups { get; set; }

    public List<BorrowRow> Borrowed { get; set; } = new();
    public List<OverdueRow> Overdue { get; set; } = new();
    public List<PickupRow> PickUps { get; set; } = new();

}

