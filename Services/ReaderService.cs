using Final_ASP_NET.Data;
using Final_ASP_NET.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.IO.Pipelines;
using System.Security.Claims;


namespace Final_ASP_NET.Services
{
    public class ReaderService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReaderService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<Reader?> GetOrCreateReaderAsync(ClaimsPrincipal user)
        {
            if (!user.Identity?.IsAuthenticated ?? true) return null;

            var userId = _userManager.GetUserId(user);
            if (string.IsNullOrEmpty(userId)) return null;

            var reader = await _context.Readers
                .FirstOrDefaultAsync(r => r.IdentityUserId == userId);

            if (reader == null) return reader;

            var userName = user.Identity?.Name ?? "Новый читатель";
            reader = new Reader
            {
                Name = userName,
                Email = userName ?? "noemail@example.com",
                IdentityUserId = userId,
                RegistrationDate = DateTime.Now,
                Status = ReaderStatus.Active
            };

            _context.Readers.Add(reader);
            await   _context.SaveChangesAsync();
            return reader;

        }
    }
}
