using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Final_ASP_NET.Data;
using Final_ASP_NET.Models;


namespace Final_ASP_NET.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReviewsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rate(int bookId, int rating, int readerId = 2)
        {
            var existingReview = await _context.Reviews.FirstOrDefaultAsync(r => r.BookId == bookId && r.ReaderId == readerId);

            if (existingReview != null)
            {
                existingReview.Rating = rating;
            }
            else
            {
                var review = new Review
                {
                    BookId = bookId,
                    ReaderId = readerId,
                    Rating = rating
                };
                _context.Reviews.Add(review);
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
