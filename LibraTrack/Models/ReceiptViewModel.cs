namespace LibraTrack.Models;
public class ReceiptViewModel
{
    public int BorrowingId { get; set; }
    public string BorrowerName { get; set; } = "";
    public string? SchoolId { get; set; }
    public string BookTitle { get; set; } = "";
    public string Barcode { get; set; } = "";
    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public bool IsReturned => ReturnDate != null;
    public int DaysOverdue { get; set; }
}
