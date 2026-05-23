using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

using Final_ASP_NET.Data;
using Final_ASP_NET.Models;
using Final_ASP_NET.Services;


namespace Final_ASP_NET.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ReaderService _readerService;

        public ReviewsController(ApplicationDbContext context, ReaderService readerService)
        {
            _context = context;
            _readerService = readerService;
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rate(int bookId, int rating)
        {
            var reader = await _readerService.GetOrCreateReaderAsync(User);
            if (reader == null) return Json(new { success = false, errors = new[] { "Необходим войти" } });

            var existingReview = await _context.Reviews
                .FirstOrDefaultAsync(r => r.BookId == bookId && r.ReaderId == reader.Id);

            if (existingReview != null)
            {
                existingReview.Rating = rating;
            }
            else
            {
                _context.Reviews.Add(new Review
                {
                    BookId = bookId,
                    ReaderId = reader.Id,
                    Rating = rating
                });
            }

            await _context.SaveChangesAsync();

            var avgRating = await _context.Reviews
               .Where(r => r.BookId == bookId)
               .AverageAsync(r => (double?)r.Rating) ?? 0;
            var count = await _context.Reviews.CountAsync(r => r.BookId == bookId);

            return Json(new { success = true, avgRating = avgRating.ToString("0.0"), count});
        }
    }
}
