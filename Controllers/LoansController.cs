using Final_ASP_NET.Data;
using Final_ASP_NET.Models;
using Final_ASP_NET.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Final_ASP_NET.Controllers
{
    public class LoansController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ReaderService _readerService;

        public LoansController (ApplicationDbContext context, ReaderService readerService)
        {
            _context = context;
            _readerService = readerService;
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Readers = await _context.Readers.ToListAsync();
            ViewBag.Books = await _context.Books.ToListAsync();
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Loan loan)
        {
            var reader = await _readerService.GetOrCreateReaderAsync(User);
            if (reader == null)
            {
                ModelState.AddModelError(" ", "Необходим войти в систему");

                ViewBag.Readers = await _context.Readers.ToListAsync();
                ViewBag.Books = await _context.Books.ToListAsync();
                return View(loan);
            }

            loan.ReaderId = reader.Id;

            if(reader.Status == ReaderStatus.Blocked)
            {
                ModelState.AddModelError("ReaderId", "Читатель заблокирован и не может брать книги");
            }


            var activeLoans = await _context.Loans
                .CountAsync(l => l.BookId == loan.BookId && l.ActualReturnDate == null);
            var book = await _context.Books.FindAsync(loan.BookId);

            if (book != null && activeLoans >= book.TotalCopies)
            {
                ModelState.AddModelError("BookId", "Все экземпляры книги уже выданы");
            }

            if (ModelState.IsValid)
            {
                loan.IssueDate = DateTime.Now;
                _context.Add(loan);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Readers = await _context.Readers.ToListAsync();
            ViewBag.Books = await _context.Books.ToListAsync();

            return View(loan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            var loan = await _context.Loans.FindAsync(id);
            if (loan != null && loan.ActualReturnDate == null)
            {
                loan.ActualReturnDate = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index", "Home");
        }
    }
}
