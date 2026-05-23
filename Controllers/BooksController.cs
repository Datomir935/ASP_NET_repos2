using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Final_ASP_NET.Data;
using Final_ASP_NET.Models;

namespace Final_ASP_NET.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var books = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Reviews)
                .ToListAsync();
            ViewBag.Authors = await _context.Authors.ToListAsync();
            return View(books);
        }
        [HttpGet]
        public async Task<IActionResult> Search(string term)
        {
            var books = string.IsNullOrWhiteSpace(term)
             ? await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Reviews)
                .ToListAsync()
             : await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Reviews)
                .Where(b => b.Title.Contains(term) || b.Author.FullName.Contains(term))
                .ToListAsync();
            return PartialView("_BooksTable", books);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAjax([Bind("Title,ISBN,Year,Genre,TotalCopies")] Book book, int AuthorId)
        {
            book.AuthorId = AuthorId;   // ← гарантированно устанавливаем
            ModelState.Remove("Reviews");
            ModelState.Remove("Loans");

            if (ModelState.IsValid)
            {
                _context.Add(book);
                await _context.SaveChangesAsync();
                return Json(new { success = true, savedAuthorId = book.AuthorId });
            }

            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return Json(new { success = false, errors });
        
    }
    
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            
            var book = await _context.Books
                .Include(b => b.Author)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (book == null) return NotFound();

            return View(book);
        }
    }
}
