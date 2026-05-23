namespace Final_ASP_NET.Models
{
    public class Loan
    {
        public int Id { get; set; }
        public int ReaderId {  get; set; }
        public Reader? Reader { get; set; }
        public int BookId { get; set; }
        public Book? Book { get; set; }
        public DateTime IssueDate { get; set; } = DateTime.Now;
        public DateTime PlannedReturnDate { get; set; }
        public DateTime? ActualReturnDate {  get; set; } 

    }
}
