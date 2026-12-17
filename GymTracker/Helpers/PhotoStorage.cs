namespace GymTracker.Helpers
{
    /// <summary>
    /// Zapis zdjęć treningów w folderze wwwroot/uploads/{id użytkownika}.
    /// Zdjęcia leżą w folderze projektu, więc przenoszą się razem z nim.
    /// </summary>
    public class PhotoStorage
    {
        public const long MaxBytes = 3 * 1024 * 1024;

        private static readonly Dictionary<string, string> Allowed = new(StringComparer.OrdinalIgnoreCase)
        {
            ["image/jpeg"] = ".jpg",
            ["image/png"] = ".png",
            ["image/webp"] = ".webp"
        };

        private readonly string _webRoot;

        public PhotoStorage(IWebHostEnvironment environment)
        {
            _webRoot = environment.WebRootPath;
        }

        /// <summary>Zwraca komunikat błędu albo null, gdy plik jest poprawny.</summary>
        public string? Validate(IFormFile file)
        {
            if (file.Length == 0)
            {
                return "Plik zdjęcia jest pusty.";
            }
            if (file.Length > MaxBytes)
            {
                return "Zdjęcie może mieć maksymalnie 3 MB.";
            }
            if (!Allowed.ContainsKey(file.ContentType))
            {
                return "Dozwolone formaty zdjęć to JPG, PNG i WEBP.";
            }
            return null;
        }

        /// <summary>Zapisuje zdjęcie i zwraca jego adres względny, np. /uploads/abc/123.jpg.</summary>
        public async Task<string> SaveAsync(IFormFile file, string userId)
        {
            var extension = Allowed[file.ContentType];
            var folder = Path.Combine(_webRoot, "uploads", userId);
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid().ToString("N") + extension;
            await using (var stream = File.Create(Path.Combine(folder, fileName)))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/{userId}/{fileName}";
        }

        /// <summary>Usuwa zdjęcie (tylko z folderu uploads).</summary>
        public void Delete(string? relativePath)
        {
            if (string.IsNullOrEmpty(relativePath) || !relativePath.StartsWith("/uploads/"))
            {
                return;
            }

            var uploadsRoot = Path.GetFullPath(Path.Combine(_webRoot, "uploads"));
            var fullPath = Path.GetFullPath(Path.Combine(_webRoot,
                relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)));

            if (fullPath.StartsWith(uploadsRoot, StringComparison.OrdinalIgnoreCase) && File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
    }
}
