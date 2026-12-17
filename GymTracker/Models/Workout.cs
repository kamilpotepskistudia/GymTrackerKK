using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymTracker.Models
{
    public class Workout
    {
        [Key]
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public AppUser? User { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Data")]
        public DateTime Date { get; set; } = DateTime.Today;

        [Display(Name = "Ćwiczenie")]
        public Exercise Exercise { get; set; } = Exercise.Squat;

        [Range(0.5, 1000)]
        [Display(Name = "Ciężar (kg)")]
        public double Weight { get; set; }

        [Range(1, 100)]
        [Display(Name = "Powtórzenia")]
        public int Reps { get; set; }

        [MaxLength(500)]
        [Display(Name = "Notatka")]
        public string? Notes { get; set; }

        /// <summary>Adres zdjęcia w wwwroot/uploads (opcjonalnie).</summary>
        [MaxLength(200)]
        [Display(Name = "Zdjęcie")]
        public string? PhotoPath { get; set; }

        [Display(Name = "Dodano")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        #region pola wyliczane (nieodwzorowywane w bazie)
        /// <summary>Szacowany ciężar maksymalny (wzór Epleya).</summary>
        [NotMapped]
        [Display(Name = "Szac. 1RM")]
        public double Estimated1RM => OneRepMax.Estimate(Weight, Reps);

        /// <summary>Objętość serii: ciężar × powtórzenia.</summary>
        [NotMapped]
        [Display(Name = "Objętość")]
        public double Volume => Weight * Reps;
        #endregion
    }
}
