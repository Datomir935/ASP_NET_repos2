using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Final_ASP_NET.Data;

namespace Final_ASP_NET.ViewComponents
{
    public class SimilarBooksViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public SimilarBooksViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(int currentBookId, string? genre, int? authorId)
        {
            var books = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Reviews)
                .Where(b => b.Id != currentBookId)
                .Where(b => (genre != null && b.Genre == genre) || (authorId != null && b.AuthorId == authorId))
                .Take(5)
                .ToListAsync();

            return View(books);
        }
    }
}
