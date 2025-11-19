namespace LMS.ViewModel
{
    public class SummaryBorrow
    {
        public int TotalBorrow { get; set; }
        public int TotalReturn { get; set; }
        public int TotalActiveBorrow { get; set; }
        public string MostBorrowedBook { get; set; } = string.Empty;
        public int MostBorrowedCount { get; set; } 
    }
}
