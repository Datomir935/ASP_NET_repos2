//  using System.ComponentModel.DataAnnotations;

namespace Final_ASP_NET.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ISBN { get; set; }
        public int Year { get; set; }
        public string Genre { get; set; }
        public int TotalCopies { get; set; }
        public int AuthorId { get; set; }
        public Author? Author { get; set; }

        public ICollection<Loan>? Loans { get; set; }
        public ICollection<Review> Reviews {get; set;}
    }
}
