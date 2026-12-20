using GymTracker.Data;
using GymTracker.Helpers;
using GymTracker.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Pola liczbowe formularzy wysyłają kropkę dziesiętną (np. 102.5),
// dlatego wiązanie danych korzysta z kultury niezmiennej.
// Daty i liczby w widokach formatuje po polsku klasa Helpers/Fmt.
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

// Baza SQLite - plik w folderze projektu, dzięki czemu cały projekt
// można przenosić w jednym folderze (bez instalowania serwera bazy).
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
var sqlite = new SqliteConnectionStringBuilder(connectionString);
if (!Path.IsPathRooted(sqlite.DataSource))
{
    sqlite.DataSource = Path.Combine(builder.Environment.ContentRootPath, sqlite.DataSource);
}
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(sqlite.ToString()));

builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
    {
        // Proste hasła (np. "Kasia") - wymagania złagodzone na potrzeby projektu.
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 4;
        options.Password.RequiredUniqueChars = 1;

        // Logowanie nazwą użytkownika - e-mail nie jest wymagany.
        options.User.RequireUniqueEmail = false;
        options.User.AllowedUserNameCharacters =
            "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+" +
            "ąćęłńóśźżĄĆĘŁŃÓŚŹŻ";
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Rozdzielenie ról: dziennik treningowy jest dostępny tylko dla kont bez roli Admin.
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(Policies.Trainee, policy => policy
        .RequireAuthenticatedUser()
        .RequireAssertion(context => !context.User.IsInRole(Roles.Admin)));
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddSingleton<PhotoStorage>();
builder.Services.AddScoped<UserSettingsService>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Przy pierwszym uruchomieniu: utworzenie bazy, ról i kont startowych.
await DbSeeder.SeedAsync(app.Services);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
