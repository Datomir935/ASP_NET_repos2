using System.Diagnostics;
using Final_ASP_NET.Models;
using Final_ASP_NET.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Final_ASP_NET.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        

        public async Task<IActionResult> Index()
        {
            var allLoans = await _context.Loans
                .Include(l => l.Reader)
                .Include(l => l.Book)
                //.Include(l => l.ActualReturnDate == null && l.PlannedReturnDate < DateTime.Now)
                .ToListAsync();

            var now = DateTime.Now;
            var debtors = allLoans
                .Where(l => l.ActualReturnDate == null && l.PlannedReturnDate < now)
                .ToList();



            var model = new DashboardViewModel
            {
                TotalBooks = await _context.Books.CountAsync(),
                TotalAuthors = await _context.Authors.CountAsync(),
                TotalReaders = await _context.Readers.CountAsync(),
                ActiveLoans = await _context.Loans.CountAsync(l => l.ActualReturnDate == null),
                Debtors = debtors.Select(d => new DebtorInfo
                {
                    ReaderName = d.Reader?.Name ?? "Неизвестно",
                    BookTitle = d.Book?.Title ?? "Неизвестно",
                    DaysOverdue = (DateTime.Now - d.PlannedReturnDate).Days,
                    ReaderId = d.ReaderId
                }).ToList()
            };

            var genreStats = await _context.Books
                .GroupBy(b => b.Genre ?? "Без жанра")
                .Select(g => new {Label = g.Key, Count = g.Count() })
                .ToListAsync();

            var authorStats = await _context.Books
                .Include(b => b.Author)
                .GroupBy(b => b.Author.FullName ?? "Без автора")
                .Select(g => new { Label = g.Key, Count = g.Count() })
                .ToListAsync();

            ViewBag.GenreLabels = genreStats.Select(g => g.Label).ToList();
            ViewBag.GenreData = genreStats.Select(g => g.Count).ToList();
            ViewBag.AuthorLabels = authorStats.Select (g => g.Label).ToList();
            ViewBag.AuthorData = authorStats.Select(g => g.Count).ToList();


            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
