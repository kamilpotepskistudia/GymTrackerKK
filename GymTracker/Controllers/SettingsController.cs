using GymTracker.Helpers;
using GymTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymTracker.Controllers
{
    /// <summary>
    /// Ustawienia wyglądu (motyw, kolory ćwiczeń, liczba serii na wykresach pulpitu).
    /// Zapisywane w bazie, w tabeli UserSettings - działają na każdym urządzeniu.
    /// Strona ustawień należy do dziennika (bez roli Admin); przełącznik motywu
    /// w menu działa dla każdego zalogowanego konta.
    /// </summary>
    [Authorize]
    public class SettingsController : Controller
    {
        private readonly UserSettingsService _settings;

        public SettingsController(UserSettingsService settings)
        {
            _settings = settings;
        }

        // GET: Settings
        [Authorize(Policy = Policies.Trainee)]
        public async Task<IActionResult> Index()
        {
            var settings = await _settings.GetAsync(User);
            return View(SettingsViewModel.From(settings));
        }

        // POST: Settings
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.Trainee)]
        public async Task<IActionResult> Index(SettingsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var settings = await _settings.GetAsync(User);
            model.ApplyTo(settings);
            await _settings.SaveAsync(settings);

            TempData["Message"] = "Zapisano ustawienia.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Settings/Reset
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Policies.Trainee)]
        public async Task<IActionResult> Reset()
        {
            await _settings.ResetAsync(User);
            TempData["Message"] = "Przywrócono ustawienia domyślne.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Settings/Theme - przełącznik motywu w menu (wywoływany z JavaScript)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Theme(string theme)
        {
            if (theme != "dark" && theme != "light")
            {
                return BadRequest();
            }

            var settings = await _settings.GetAsync(User);
            settings.Theme = theme;
            await _settings.SaveAsync(settings);
            return NoContent();
        }
    }
}
