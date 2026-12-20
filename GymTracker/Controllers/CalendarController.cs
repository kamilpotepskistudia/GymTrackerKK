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
    public class CalendarController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public CalendarController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Calendar?year=2026&month=11&day=2026-11-02
        public async Task<IActionResult> Index(int? year, int? month, DateTime? day)
        {
            var today = DateTime.Today;
            var y = year ?? day?.Year ?? today.Year;
            var m = month ?? day?.Month ?? today.Month;
            if (y < 2000 || y > 2100) y = today.Year;
            if (m < 1 || m > 12) m = today.Month;

            var first = new DateTime(y, m, 1);
            var next = first.AddMonths(1);
            var userId = _userManager.GetUserId(User);

            var monthWorkouts = await _context.Workouts
                .Where(w => w.UserId == userId && w.Date >= first && w.Date < next)
                .ToListAsync();

            var title = first.ToString("MMMM yyyy", Fmt.Pl);

            var model = new CalendarViewModel
            {
                Year = y,
                Month = m,
                Title = char.ToUpper(title[0]) + title.Substring(1),
                LeadingBlanks = ((int)first.DayOfWeek + 6) % 7,
                DaysInMonth = DateTime.DaysInMonth(y, m),
                LiftsByDay = monthWorkouts
                    .GroupBy(w => w.Date.Day)
                    .ToDictionary(g => g.Key, g => g.Select(w => w.Exercise).Distinct().OrderBy(e => e).ToList()),
                PreviousMonth = first.AddMonths(-1),
                NextMonth = next
            };

            if (day.HasValue)
            {
                var selected = day.Value.Date;
                model.SelectedDay = selected;
                model.SelectedWorkouts = await _context.Workouts
                    .Where(w => w.UserId == userId && w.Date == selected)
                    .OrderBy(w => w.CreatedAt)
                    .ToListAsync();
            }

            return View(model);
        }
    }
}
