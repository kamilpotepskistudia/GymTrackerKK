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

            model.Recent = workouts
                .OrderByDescending(w => w.Date)
                .ThenByDescending(w => w.CreatedAt)
                .Take(6)
                .ToList();

            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
