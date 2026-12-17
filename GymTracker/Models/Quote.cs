using System.ComponentModel.DataAnnotations;

namespace GymTracker.Models
{
    public class Quote
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Podaj treść cytatu.")]
        [MaxLength(500, ErrorMessage = "Cytat może mieć maksymalnie 500 znaków.")]
        [Display(Name = "Treść")]
        public string Text { get; set; } = string.Empty;

        [MaxLength(100)]
        [Display(Name = "Autor")]
        public string? Author { get; set; }

        /// <summary>Jak często cytat ma się pojawiać (1 = zwykle, 8 = osiem razy częściej).</summary>
        [Range(1, 100)]
        [Display(Name = "Waga")]
        public int Weight { get; set; } = 1;

        [Display(Name = "Aktywny")]
        public bool Active { get; set; } = true;
    }
}
