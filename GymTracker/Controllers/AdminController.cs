using GymTracker.Data;
using GymTracker.Helpers;
using GymTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Controllers
{
    /// <summary>Zarządzanie kontami użytkowników - tylko dla roli Admin.</summary>
    [Authorize(Roles = Roles.Admin)]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly PhotoStorage _photos;

        public AdminController(ApplicationDbContext context, UserManager<AppUser> userManager,
            PhotoStorage photos)
        {
            _context = context;
            _userManager = userManager;
            _photos = photos;
        }

        private bool IsCurrentUser(AppUser user) => user.Id == _userManager.GetUserId(User);

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        // GET: Admin
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.OrderBy(u => u.UserName).ToListAsync();
            var admins = await _userManager.GetUsersInRoleAsync(Roles.Admin);
            var adminIds = admins.Select(a => a.Id).ToHashSet();
            var counts = await _context.Workouts
                .GroupBy(w => w.UserId)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.UserId, x => x.Count);

            var model = users.Select(u => new UserListItem
            {
                Id = u.Id,
                UserName = u.UserName ?? string.Empty,
                FullName = u.FullName,
                IsAdmin = adminIds.Contains(u.Id),
                WorkoutCount = counts.TryGetValue(u.Id, out var c) ? c : 0
            }).ToList();

            return View(model);
        }

        // GET: Admin/Create
        public IActionResult Create()
        {
            return View(new UserCreateViewModel());
        }

        // POST: Admin/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new AppUser
            {
                UserName = model.UserName.Trim(),
                FirstName = string.IsNullOrWhiteSpace(model.FirstName) ? null : model.FirstName.Trim(),
                LastName = string.IsNullOrWhiteSpace(model.LastName) ? null : model.LastName.Trim()
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                AddErrors(result);
                return View(model);
            }

            if (model.IsAdmin)
            {
                await _userManager.AddToRoleAsync(user, Roles.Admin);
            }

            TempData["Message"] = $"Utworzono konto {user.UserName}.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Edit/{id}
        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            return View(new UserEditViewModel
            {
                Id = user.Id,
                UserName = user.UserName ?? string.Empty,
                FirstName = user.FirstName,
                LastName = user.LastName,
                IsAdmin = await _userManager.IsInRoleAsync(user, Roles.Admin),
                IsCurrentUser = IsCurrentUser(user)
            });
        }

        // POST: Admin/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, UserEditViewModel model)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            model.Id = user.Id;
            model.IsCurrentUser = IsCurrentUser(user);
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var newName = model.UserName.Trim();
            if (newName != user.UserName)
            {
                var nameResult = await _userManager.SetUserNameAsync(user, newName);
                if (!nameResult.Succeeded)
                {
                    AddErrors(nameResult);
                    return View(model);
                }
            }

            user.FirstName = string.IsNullOrWhiteSpace(model.FirstName) ? null : model.FirstName.Trim();
            user.LastName = string.IsNullOrWhiteSpace(model.LastName) ? null : model.LastName.Trim();
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                AddErrors(result);
                return View(model);
            }

            // Rola administratora (nie można odebrać jej samemu sobie).
            var isAdmin = await _userManager.IsInRoleAsync(user, Roles.Admin);
            if (model.IsAdmin && !isAdmin)
            {
                await _userManager.AddToRoleAsync(user, Roles.Admin);
            }
            else if (!model.IsAdmin && isAdmin)
            {
                if (model.IsCurrentUser)
                {
                    TempData["Error"] = "Nie możesz odebrać uprawnień administratora samemu sobie.";
                    return RedirectToAction(nameof(Index));
                }
                await _userManager.RemoveFromRoleAsync(user, Roles.Admin);
            }

            TempData["Message"] = $"Zapisano zmiany konta {user.UserName}.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/ResetPassword/{id}
        public async Task<IActionResult> ResetPassword(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            return View(new ResetPasswordViewModel { Id = user.Id, UserName = user.UserName ?? string.Empty });
        }

        // POST: Admin/ResetPassword/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(string id, ResetPasswordViewModel model)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            model.Id = user.Id;
            model.UserName = user.UserName ?? string.Empty;
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (await _userManager.HasPasswordAsync(user))
            {
                var removed = await _userManager.RemovePasswordAsync(user);
                if (!removed.Succeeded)
                {
                    AddErrors(removed);
                    return View(model);
                }
            }

            var result = await _userManager.AddPasswordAsync(user, model.NewPassword);
            if (!result.Succeeded)
            {
                AddErrors(result);
                return View(model);
            }

            TempData["Message"] = $"Ustawiono nowe hasło dla konta {user.UserName}.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Delete/{id}
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            if (IsCurrentUser(user))
            {
                TempData["Error"] = "Nie możesz usunąć własnego konta.";
                return RedirectToAction(nameof(Index));
            }

            ViewData["WorkoutCount"] = await _context.Workouts.CountAsync(w => w.UserId == user.Id);
            return View(user);
        }

        // POST: Admin/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return RedirectToAction(nameof(Index));
            }

            if (IsCurrentUser(user))
            {
                TempData["Error"] = "Nie możesz usunąć własnego konta.";
                return RedirectToAction(nameof(Index));
            }

            // Treningi i zdjęcia użytkownika.
            var workouts = await _context.Workouts.Where(w => w.UserId == user.Id).ToListAsync();
            _context.Workouts.RemoveRange(workouts);
            await _context.SaveChangesAsync();
            foreach (var w in workouts)
            {
                _photos.Delete(w.PhotoPath);
            }

            var result = await _userManager.DeleteAsync(user);
            TempData[result.Succeeded ? "Message" : "Error"] = result.Succeeded
                ? $"Usunięto konto {user.UserName}."
                : "Nie udało się usunąć konta.";

            return RedirectToAction(nameof(Index));
        }
    }
}
