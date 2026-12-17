using System.ComponentModel.DataAnnotations;

namespace GymTracker.Models
{
    /// <summary>Wiersz listy użytkowników w panelu administratora.</summary>
    public class UserListItem
    {
        public string Id { get; set; } = string.Empty;

        [Display(Name = "Login")]
        public string UserName { get; set; } = string.Empty;

        [Display(Name = "Imię i nazwisko")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Administrator")]
        public bool IsAdmin { get; set; }

        [Display(Name = "Treningi")]
        public int WorkoutCount { get; set; }
    }

    public class UserCreateViewModel
    {
        [Required(ErrorMessage = "Podaj login.")]
        [MaxLength(50, ErrorMessage = "Login może mieć maksymalnie 50 znaków.")]
        [Display(Name = "Login")]
        public string UserName { get; set; } = string.Empty;

        [MaxLength(30, ErrorMessage = "Imię nie może być dłuższe niż 30 znaków.")]
        [Display(Name = "Imię")]
        public string? FirstName { get; set; }

        [MaxLength(50, ErrorMessage = "Nazwisko nie może być dłuższe niż 50 znaków.")]
        [Display(Name = "Nazwisko")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "Podaj hasło.")]
        [MinLength(4, ErrorMessage = "Hasło musi mieć co najmniej 4 znaki.")]
        [DataType(DataType.Password)]
        [Display(Name = "Hasło")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Powtórz hasło.")]
        [Compare(nameof(Password), ErrorMessage = "Hasła nie są takie same.")]
        [DataType(DataType.Password)]
        [Display(Name = "Powtórz hasło")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Display(Name = "Administrator")]
        public bool IsAdmin { get; set; }
    }

    public class UserEditViewModel
    {
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj login.")]
        [MaxLength(50, ErrorMessage = "Login może mieć maksymalnie 50 znaków.")]
        [Display(Name = "Login")]
        public string UserName { get; set; } = string.Empty;

        [MaxLength(30, ErrorMessage = "Imię nie może być dłuższe niż 30 znaków.")]
        [Display(Name = "Imię")]
        public string? FirstName { get; set; }

        [MaxLength(50, ErrorMessage = "Nazwisko nie może być dłuższe niż 50 znaków.")]
        [Display(Name = "Nazwisko")]
        public string? LastName { get; set; }

        [Display(Name = "Administrator")]
        public bool IsAdmin { get; set; }

        /// <summary>Czy edytowane konto należy do zalogowanego administratora.</summary>
        public bool IsCurrentUser { get; set; }
    }

    public class ResetPasswordViewModel
    {
        public string Id { get; set; } = string.Empty;

        /// <summary>Login wyświetlany w nagłówku (nie jest wysyłany w formularzu).</summary>
        public string? UserName { get; set; }

        [Required(ErrorMessage = "Podaj nowe hasło.")]
        [MinLength(4, ErrorMessage = "Hasło musi mieć co najmniej 4 znaki.")]
        [DataType(DataType.Password)]
        [Display(Name = "Nowe hasło")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Powtórz hasło.")]
        [Compare(nameof(NewPassword), ErrorMessage = "Hasła nie są takie same.")]
        [DataType(DataType.Password)]
        [Display(Name = "Powtórz hasło")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
