namespace Final_ASP_NET.Models
{
    public class DashboardViewModel
    {
        public int TotalBooks { get; set; }
        public int TotalReaders { get; set; }
        public int TotalAuthors { get; set; }
        public int ActiveLoans { get; set; }

        public List<DebtorInfo> Debtors { get; set; } = new();
    }

    public class DebtorInfo
    {
        public string ReaderName { get; set; } 
        public string BookTitle { get; set; }
        public int DaysOverdue { get; set; }
        public int ReaderId { get; set; }
    }
}
