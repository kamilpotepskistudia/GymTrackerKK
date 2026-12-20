using GymTracker.Data;
using GymTracker.Helpers;
using GymTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Controllers
{
    [Authorize(Policy = Policies.Trainee)]
    public class AnalyticsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public AnalyticsController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var workouts = await _context.Workouts
                .Where(w => w.UserId == userId)
                .ToListAsync();

            var model = new AnalyticsViewModel
            {
                Lifts = ExerciseExtensions.All
                    .Select(e => new ChartSeries { Key = e.Key(), Label = e.Label() })
                    .ToList(),
                OneRm = ByDay(workouts, w => w.Estimated1RM),
                Weight = ByDay(workouts, w => w.Weight),
                Volume = ByWeek(workouts)
            };

            return View(model);
        }

        /// <summary>Dla każdego dnia: najlepsza wartość danego ćwiczenia.</summary>
        private static List<ChartPoint> ByDay(List<Workout> workouts, Func<Workout, double> value)
        {
            return workouts
                .GroupBy(w => w.Date.Date)
                .OrderBy(g => g.Key)
                .Select(g => new ChartPoint
                {
                    Date = g.Key.ToString("yyyy-MM-dd"),
                    Label = Fmt.DayMonth(g.Key),
                    Values = g.GroupBy(w => w.Exercise)
                              .ToDictionary(e => e.Key.Key(), e => e.Max(value))
                })
                .ToList();
        }

        /// <summary>Dla każdego tygodnia: suma objętości danego ćwiczenia.</summary>
        private static List<ChartPoint> ByWeek(List<Workout> workouts)
        {
            return workouts
                .GroupBy(w => Dates.WeekStart(w.Date))
                .OrderBy(g => g.Key)
                .Select(g => new ChartPoint
                {
                    Date = g.Key.ToString("yyyy-MM-dd"),
                    Label = Fmt.DayMonth(g.Key),
                    Values = g.GroupBy(w => w.Exercise)
                              .ToDictionary(e => e.Key.Key(), e => e.Sum(w => w.Volume))
                })
                .ToList();
        }
    }
}
