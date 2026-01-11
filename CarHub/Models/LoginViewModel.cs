using System.ComponentModel.DataAnnotations;

namespace CarHub.Models
{
    /// <summary>
    /// Model (ViewModel) używany do logowania użytkownika
    /// Zawiera tylko pola niezbędne do autoryzacji: email i hasło
    /// </summary>
    public class LoginViewModel
    {
        /// <summary>
        /// Adres email użytkownika
        /// Pole wymagane, musi być w poprawnym formacie email
        /// </summary>
        [Required(ErrorMessage = "Email jest wymagany")]
        [EmailAddress(ErrorMessage = "Niepoprawny format adresu email")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        /// <summary>
        /// Hasło użytkownika
        /// Pole wymagane, typ Password ukrywa znaki podczas wpisywania
        /// </summary>
        [Required(ErrorMessage = "Hasło jest wymagane")]
        [DataType(DataType.Password)]
        [Display(Name = "Hasło")]
        public string Password { get; set; }
    }
}

