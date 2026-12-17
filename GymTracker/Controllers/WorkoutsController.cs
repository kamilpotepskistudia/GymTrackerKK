using GymTracker.Data;
using GymTracker.Helpers;
using GymTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymTracker.Controllers
{
    [Authorize]
    public class WorkoutsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public WorkoutsController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private string CurrentUserId => _userManager.GetUserId(User)!;

        // GET: Workouts/Create
        public IActionResult Create()
        {
            return View(new WorkoutFormViewModel());
        }

        // POST: Workouts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkoutFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var workout = new Workout
            {
                UserId = CurrentUserId,
                Date = model.Date.Date,
                Exercise = model.Exercise,
                Weight = model.Weight!.Value,
                Reps = model.Reps!.Value,
                Notes = string.IsNullOrWhiteSpace(model.Notes) ? null : model.Notes.Trim()
            };

            _context.Workouts.Add(workout);
            await _context.SaveChangesAsync();

            TempData["Message"] =
                $"Zapisano trening: {workout.Exercise.Label()} {Fmt.Num(workout.Weight)} kg × {workout.Reps}.";
            return RedirectToAction(nameof(Create));
        }
    }
}
