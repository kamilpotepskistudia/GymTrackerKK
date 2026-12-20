using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymTracker.Models
{
    public class AppUser : IdentityUser
    {
        [Display(Name = "Imię")]
        [MaxLength(30, ErrorMessage = "Imię nie może być dłuższe niż 30 znaków.")]
        public string? FirstName { get; set; }

        [Display(Name = "Nazwisko")]
        [MaxLength(50, ErrorMessage = "Nazwisko nie może być dłuższe niż 50 znaków.")]
        public string? LastName { get; set; }

        #region dodatkowe pole nieodwzorowywane w bazie
        [NotMapped]
        [Display(Name = "Imię i nazwisko")]
        public string FullName
        {
            get
            {
                var full = $"{FirstName} {LastName}".Trim();
                return string.IsNullOrWhiteSpace(full) ? "Nie podano" : full;
            }
        }
        #endregion

        // Treningi użytkownika
        public ICollection<Workout> Workouts { get; set; } = new List<Workout>();

        // Ustawienia wyglądu (brak wiersza = ustawienia domyślne)
        public UserSettings? Settings { get; set; }
    }
}
