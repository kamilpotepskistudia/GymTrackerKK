using GymTracker.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Data
{
    /// <summary>
    /// Aktualizuje bazę danych migracjami oraz tworzy role, konta i dane startowe.
    /// </summary>
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var provider = scope.ServiceProvider;

            var db = provider.GetRequiredService<ApplicationDbContext>();
            // Tworzy plik bazy (jeśli go nie ma) i stosuje wszystkie migracje
            // z folderu Data/Migrations, których jeszcze nie wykonano.
            await db.Database.MigrateAsync();

            var roleManager = provider.GetRequiredService<RoleManager<IdentityRole>>();
            if (!await roleManager.RoleExistsAsync(Roles.Admin))
            {
                await roleManager.CreateAsync(new IdentityRole(Roles.Admin));
            }

            var userManager = provider.GetRequiredService<UserManager<AppUser>>();
            await EnsureUserAsync(userManager, "Admin", "Admin", "Administrator", null, isAdmin: true);
            var kamil = await EnsureUserAsync(userManager, "Kamil", "Kamil", "Kamil", null, isAdmin: false);
            var kasia = await EnsureUserAsync(userManager, "Kasia", "Kasia", "Kasia", null, isAdmin: false);

            // Przykładowe treningi - tylko gdy w bazie nie ma jeszcze żadnego treningu.
            if (!db.Workouts.Any())
            {
                db.Workouts.AddRange(SampleData.Workouts(kamil.Id, 1.0, withNotes: true));
                db.Workouts.AddRange(SampleData.Workouts(kasia.Id, SampleData.KasiaFactor, withNotes: false));
                await db.SaveChangesAsync();
            }

            if (!db.Quotes.Any())
            {
                db.Quotes.AddRange(QuoteSeed.All());
                await db.SaveChangesAsync();
            }
        }

        private static async Task<AppUser> EnsureUserAsync(
            UserManager<AppUser> userManager,
            string userName, string password,
            string? firstName, string? lastName, bool isAdmin)
        {
            var user = await userManager.FindByNameAsync(userName);
            if (user == null)
            {
                user = new AppUser
                {
                    UserName = userName,
                    FirstName = firstName,
                    LastName = lastName
                };
                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Nie udało się utworzyć konta {userName}: " +
                        string.Join("; ", result.Errors.Select(e => e.Description)));
                }
            }

            if (isAdmin && !await userManager.IsInRoleAsync(user, Roles.Admin))
            {
                await userManager.AddToRoleAsync(user, Roles.Admin);
            }

            return user;
        }
    }
}
