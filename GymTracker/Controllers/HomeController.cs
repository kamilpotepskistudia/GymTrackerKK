using GymTracker.Data;
using GymTracker.Helpers;
using GymTracker.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace GymTracker.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public HomeController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                // Strona powitalna dla niezalogowanych.
                return View(model: null);
            }

            // Konto administratora nie prowadzi dziennika - od razu panel administracji.
            if (User.IsInRole(Roles.Admin))
            {
                return RedirectToAction("Index", "Admin");
            }

            var userId = _userManager.GetUserId(User);
            var workouts = await _context.Workouts
                .Where(w => w.UserId == userId)
                .OrderBy(w => w.Date)
                .ThenBy(w => w.CreatedAt)
                .ToListAsync();

            var model = new DashboardViewModel();

            foreach (var exercise in ExerciseExtensions.All)
            {
                var sets = workouts.Where(w => w.Exercise == exercise).ToList();
                model.Lifts.Add(new LiftSummary
                {
                    Exercise = exercise,
                    Best1RM = sets.Count == 0 ? 0 : sets.Max(w => w.Estimated1RM),
                    Heaviest = sets.Count == 0 ? 0 : sets.Max(w => w.Weight),
                    Series = sets.Select(w => w.Estimated1RM).ToList()
                });
            }

            var thisWeek = workouts.Where(w => w.Date >= Dates.WeekStart(DateTime.Today)).ToList();
            model.WeekVolume = thisWeek.Sum(w => w.Volume);
            model.TotalVolume = workouts.Sum(w => w.Volume);
            model.WeekVolumeByLift = ExerciseExtensions.All
                .ToDictionary(e => e, e => thisWeek.Where(w => w.Exercise == e).Sum(w => w.Volume));

            model.Quote = await PickQuoteAsync();

            model.Recent = workouts
                .OrderByDescending(w => w.Date)
                .ThenByDescending(w => w.CreatedAt)
                .Take(6)
                .ToList();

            return View(model);
        }

        /// <summary>Losuje aktywny cytat z uwzględnieniem wagi.</summary>
        private async Task<Quote?> PickQuoteAsync()
        {
            var quotes = await _context.Quotes.Where(q => q.Active).ToListAsync();
            var total = quotes.Sum(q => Math.Max(1, q.Weight));
            if (total == 0)
            {
                return null;
            }

            var roll = Random.Shared.Next(total);
            foreach (var quote in quotes)
            {
                roll -= Math.Max(1, quote.Weight);
                if (roll < 0)
                {
                    return quote;
                }
            }
            return quotes.Last();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
