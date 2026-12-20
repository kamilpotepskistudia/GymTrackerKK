using System.ComponentModel.DataAnnotations;

namespace GymTracker.Models
{
    /// <summary>Formularz strony Ustawienia.</summary>
    public class SettingsViewModel
    {
        [Required(ErrorMessage = "Wybierz motyw.")]
        [RegularExpression(UserSettings.ThemePattern, ErrorMessage = "Wybierz motyw jasny albo ciemny.")]
        [Display(Name = "Motyw")]
        public string Theme { get; set; } = UserSettings.DefaultTheme;

        [Required(ErrorMessage = "Wybierz kolor.")]
        [RegularExpression(UserSettings.HexColorPattern, ErrorMessage = "Kolor musi mieć format #RRGGBB.")]
        [Display(Name = "Przysiad")]
        public string ColorSquat { get; set; } = UserSettings.DefaultSquat;

        [Required(ErrorMessage = "Wybierz kolor.")]
        [RegularExpression(UserSettings.HexColorPattern, ErrorMessage = "Kolor musi mieć format #RRGGBB.")]
        [Display(Name = "Wyciskanie")]
        public string ColorBench { get; set; } = UserSettings.DefaultBench;

        [Required(ErrorMessage = "Wybierz kolor.")]
        [RegularExpression(UserSettings.HexColorPattern, ErrorMessage = "Kolor musi mieć format #RRGGBB.")]
        [Display(Name = "Martwy ciąg")]
        public string ColorDeadlift { get; set; } = UserSettings.DefaultDeadlift;

        [Required(ErrorMessage = "Wybierz kolor.")]
        [RegularExpression(UserSettings.HexColorPattern, ErrorMessage = "Kolor musi mieć format #RRGGBB.")]
        [Display(Name = "OHP")]
        public string ColorOhp { get; set; } = UserSettings.DefaultOhp;

        [Range(3, 60, ErrorMessage = "Liczba serii musi być w zakresie 3-60.")]
        [Display(Name = "Serie na wykresach pulpitu")]
        public int DashPoints { get; set; } = UserSettings.DefaultDashPoints;

        public static SettingsViewModel From(UserSettings s) => new()
        {
            Theme = s.Theme,
            ColorSquat = s.ColorSquat,
            ColorBench = s.ColorBench,
            ColorDeadlift = s.ColorDeadlift,
            ColorOhp = s.ColorOhp,
            DashPoints = s.DashPoints
        };

        public void ApplyTo(UserSettings s)
        {
            s.Theme = Theme;
            s.ColorSquat = ColorSquat.ToLowerInvariant();
            s.ColorBench = ColorBench.ToLowerInvariant();
            s.ColorDeadlift = ColorDeadlift.ToLowerInvariant();
            s.ColorOhp = ColorOhp.ToLowerInvariant();
            s.DashPoints = DashPoints;
        }
    }
}
