using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymTracker.Models
{
    /// <summary>
    /// Ustawienia wyglądu przypisane do konta (relacja 1 : 0..1 z AppUser).
    /// Brak wiersza oznacza ustawienia domyślne.
    /// </summary>
    public class UserSettings
    {
        public const string HexColorPattern = "^#[0-9a-fA-F]{6}$";
        public const string ThemePattern = "^(dark|light)$";

        public const string DefaultTheme = "dark";
        public const string DefaultSquat = "#3b82f6";
        public const string DefaultBench = "#22c55e";
        public const string DefaultDeadlift = "#ef4444";
        public const string DefaultOhp = "#f59e0b";
        public const int DefaultDashPoints = 15;

        /// <summary>Klucz główny i jednocześnie klucz obcy do AspNetUsers.</summary>
        [Key]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public AppUser? User { get; set; }

        [Required]
        [MaxLength(5)]
        [RegularExpression(ThemePattern)]
        [Display(Name = "Motyw")]
        public string Theme { get; set; } = DefaultTheme;

        [Required]
        [MaxLength(7)]
        [RegularExpression(HexColorPattern)]
        [Display(Name = "Kolor: przysiad")]
        public string ColorSquat { get; set; } = DefaultSquat;

        [Required]
        [MaxLength(7)]
        [RegularExpression(HexColorPattern)]
        [Display(Name = "Kolor: wyciskanie")]
        public string ColorBench { get; set; } = DefaultBench;

        [Required]
        [MaxLength(7)]
        [RegularExpression(HexColorPattern)]
        [Display(Name = "Kolor: martwy ciąg")]
        public string ColorDeadlift { get; set; } = DefaultDeadlift;

        [Required]
        [MaxLength(7)]
        [RegularExpression(HexColorPattern)]
        [Display(Name = "Kolor: OHP")]
        public string ColorOhp { get; set; } = DefaultOhp;

        /// <summary>Ile ostatnich serii widać naraz na mini-wykresach pulpitu.</summary>
        [Range(3, 60)]
        [Display(Name = "Serie na wykresach pulpitu")]
        public int DashPoints { get; set; } = DefaultDashPoints;

        [Display(Name = "Zmieniono")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>Kolor ćwiczenia (np. do zmiennych CSS --c-squat).</summary>
        public string ColorFor(Exercise exercise) => exercise switch
        {
            Exercise.Squat => ColorSquat,
            Exercise.Bench => ColorBench,
            Exercise.Deadlift => ColorDeadlift,
            _ => ColorOhp
        };
    }
}
