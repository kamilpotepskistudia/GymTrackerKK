using System.ComponentModel.DataAnnotations;

namespace GymTracker.Models
{
    /// <summary>Dane formularza dodawania i edycji treningu.</summary>
    public class WorkoutFormViewModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Podaj datę treningu.")]
        [DataType(DataType.Date)]
        [Display(Name = "Data")]
        public DateTime Date { get; set; } = DateTime.Today;

        [Display(Name = "Ćwiczenie")]
        public Exercise Exercise { get; set; } = Exercise.Squat;

        [Required(ErrorMessage = "Podaj ciężar.")]
        [Range(0.5, 1000, ErrorMessage = "Ciężar musi być w zakresie 0,5-1000 kg.")]
        [Display(Name = "Ciężar (kg)")]
        public double? Weight { get; set; }

        [Required(ErrorMessage = "Podaj liczbę powtórzeń.")]
        [Range(1, 100, ErrorMessage = "Liczba powtórzeń musi być w zakresie 1-100.")]
        [Display(Name = "Powtórzenia")]
        public int? Reps { get; set; }

        [MaxLength(500, ErrorMessage = "Notatka może mieć maksymalnie 500 znaków.")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Notatka (opcjonalnie)")]
        public string? Notes { get; set; }

        [Display(Name = "Zdjęcie (opcjonalnie)")]
        public IFormFile? Photo { get; set; }

        /// <summary>Obecne zdjęcie (przy edycji).</summary>
        public string? ExistingPhoto { get; set; }

        [Display(Name = "Usuń zdjęcie")]
        public bool RemovePhoto { get; set; }
    }
}
