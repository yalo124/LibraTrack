namespace LibraTrack.ViewModels;

public enum HistoryStatus { All, Active, Overdue, Returned }

public class BorrowHistoryRow
{
    public int BorrowingId { get; set; }
    public string BookTitle { get; set; } = "";
    public string Barcode { get; set; } = "";
    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public string Status { get; set; } = "";
    public int DaysOverdue { get; set; }
}
