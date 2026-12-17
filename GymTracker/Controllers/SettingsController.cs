using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymTracker.Controllers
{
    /// <summary>
    /// Ustawienia wyglądu (kolory ćwiczeń, liczba serii na wykresach pulpitu).
    /// Zapisywane w przeglądarce, osobno na każdym urządzeniu - tak jak motyw.
    /// </summary>
    [Authorize]
    public class SettingsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
