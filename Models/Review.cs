namespace Final_ASP_NET.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string Comment {  get; set; }
        //public string Comment2 { get; set; }
        public DateTime CreatedAt {  get; set; } = DateTime.Now;
        public int ReaderId { get; set; }
        public Reader? Reader {  get; set; }
        public int BookId { get; set; }
        public Book? Book { get; set; }

    }
}
