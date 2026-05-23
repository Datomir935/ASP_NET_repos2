using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;
using Final_ASP_NET.Models;

namespace Final_ASP_NET.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options){ }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book>   Books   { get; set; }
        public DbSet<Loan>   Loans   { get; set; }
        public DbSet<Reader> Readers { get; set; }
        public DbSet<Review> Reviews { get; set; }


    }
}
