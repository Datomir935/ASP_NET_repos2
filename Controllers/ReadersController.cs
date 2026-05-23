using Final_ASP_NET.Data;
using Final_ASP_NET.Models;
using Microsoft.AspNetCore.Mvc;

namespace Final_ASP_NET.Controllers
{
    public class ReadersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReadersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Block(int id)
        {
            var reader = await _context.Readers.FindAsync(id);
            if (reader == null)
            {
                return Json(new { success = false, reader = "Читатель не найден" });
            }

            reader.Status = ReaderStatus.Blocked;
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
    }
}
