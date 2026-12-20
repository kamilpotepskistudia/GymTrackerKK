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
    public class WorkoutsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly PhotoStorage _photos;

        public WorkoutsController(ApplicationDbContext context, UserManager<AppUser> userManager,
            PhotoStorage photos)
        {
            _context = context;
            _userManager = userManager;
            _photos = photos;
        }

        /// <summary>Sprawdza przesłane zdjęcie i dopisuje ewentualny błąd do ModelState.</summary>
        private void ValidatePhoto(WorkoutFormViewModel model)
        {
            if (model.Photo == null)
            {
                return;
            }

            var error = _photos.Validate(model.Photo);
            if (error != null)
            {
                ModelState.AddModelError(nameof(model.Photo), error);
            }
        }

        private string CurrentUserId => _userManager.GetUserId(User)!;

        /// <summary>Trening zalogowanego użytkownika (null, jeśli nie istnieje lub należy do kogoś innego).</summary>
        private Task<Workout?> FindOwnAsync(int id)
        {
            var userId = CurrentUserId;
            return _context.Workouts.FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);
        }

        // GET: Workouts
        public async Task<IActionResult> Index()
        {
            var userId = CurrentUserId;
            var workouts = await _context.Workouts
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.Date)
                .ThenByDescending(w => w.CreatedAt)
                .ToListAsync();

            return View(workouts);
        }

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
            ValidatePhoto(model);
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

            if (model.Photo != null)
            {
                workout.PhotoPath = await _photos.SaveAsync(model.Photo, CurrentUserId);
            }

            _context.Workouts.Add(workout);
            await _context.SaveChangesAsync();

            TempData["Message"] =
                $"Zapisano trening: {workout.Exercise.Label()} {Fmt.Num(workout.Weight)} kg × {workout.Reps}.";
            return RedirectToAction(nameof(Create));
        }

        // GET: Workouts/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var workout = await FindOwnAsync(id);
            if (workout == null)
            {
                return NotFound();
            }

            return View(new WorkoutFormViewModel
            {
                Id = workout.Id,
                Date = workout.Date,
                Exercise = workout.Exercise,
                Weight = workout.Weight,
                Reps = workout.Reps,
                Notes = workout.Notes,
                ExistingPhoto = workout.PhotoPath
            });
        }

        // POST: Workouts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, WorkoutFormViewModel model)
        {
            var workout = await FindOwnAsync(id);
            if (workout == null)
            {
                return NotFound();
            }

            ValidatePhoto(model);
            if (!ModelState.IsValid)
            {
                model.Id = id;
                model.ExistingPhoto = workout.PhotoPath;
                return View(model);
            }

            workout.Date = model.Date.Date;
            workout.Exercise = model.Exercise;
            workout.Weight = model.Weight!.Value;
            workout.Reps = model.Reps!.Value;
            workout.Notes = string.IsNullOrWhiteSpace(model.Notes) ? null : model.Notes.Trim();

            if (model.Photo != null)
            {
                var newPath = await _photos.SaveAsync(model.Photo, CurrentUserId);
                _photos.Delete(workout.PhotoPath);
                workout.PhotoPath = newPath;
            }
            else if (model.RemovePhoto)
            {
                _photos.Delete(workout.PhotoPath);
                workout.PhotoPath = null;
            }

            await _context.SaveChangesAsync();

            TempData["Message"] = "Zapisano zmiany w treningu.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Workouts/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var workout = await FindOwnAsync(id);
            if (workout == null)
            {
                return NotFound();
            }

            return View(workout);
        }

        // POST: Workouts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var workout = await FindOwnAsync(id);
            if (workout != null)
            {
                _context.Workouts.Remove(workout);
                await _context.SaveChangesAsync();
                _photos.Delete(workout.PhotoPath);
                TempData["Message"] = "Usunięto trening.";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Workouts/DeleteSelected
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSelected(int[] ids)
        {
            if (ids == null || ids.Length == 0)
            {
                TempData["Error"] = "Nie zaznaczono żadnego treningu.";
                return RedirectToAction(nameof(Index));
            }

            var userId = CurrentUserId;
            var selected = await _context.Workouts
                .Where(w => w.UserId == userId && ids.Contains(w.Id))
                .ToListAsync();

            _context.Workouts.RemoveRange(selected);
            await _context.SaveChangesAsync();
            foreach (var w in selected)
            {
                _photos.Delete(w.PhotoPath);
            }

            TempData["Message"] = $"Usunięto zaznaczone treningi: {selected.Count}.";
            return RedirectToAction(nameof(Index));
        }
    }
}
