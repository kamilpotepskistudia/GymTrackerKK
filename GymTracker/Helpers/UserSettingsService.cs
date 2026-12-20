using GymTracker.Data;
using GymTracker.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GymTracker.Helpers
{
    /// <summary>Odczyt i zapis ustawień wyglądu zalogowanego użytkownika.</summary>
    public class UserSettingsService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public UserSettingsService(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        /// <summary>
        /// Ustawienia użytkownika. Gdy nikt nie jest zalogowany albo użytkownik
        /// niczego jeszcze nie zapisał, zwraca nowy obiekt z wartościami domyślnymi.
        /// </summary>
        public async Task<UserSettings> GetAsync(ClaimsPrincipal principal)
        {
            var userId = _userManager.GetUserId(principal);
            if (userId == null)
            {
                return new UserSettings();
            }

            return await _context.UserSettings.FirstOrDefaultAsync(s => s.UserId == userId)
                   ?? new UserSettings { UserId = userId };
        }

        /// <summary>Zapisuje ustawienia (dodaje wiersz, jeśli go jeszcze nie ma).</summary>
        public async Task SaveAsync(UserSettings settings)
        {
            settings.UpdatedAt = DateTime.UtcNow;
            if (_context.Entry(settings).State == EntityState.Detached)
            {
                _context.UserSettings.Add(settings);
            }
            await _context.SaveChangesAsync();
        }

        /// <summary>Usuwa własne ustawienia - od tej chwili obowiązują domyślne.</summary>
        public async Task ResetAsync(ClaimsPrincipal principal)
        {
            var userId = _userManager.GetUserId(principal);
            var existing = await _context.UserSettings.FirstOrDefaultAsync(s => s.UserId == userId);
            if (existing != null)
            {
                _context.UserSettings.Remove(existing);
                await _context.SaveChangesAsync();
            }
        }
    }
}
