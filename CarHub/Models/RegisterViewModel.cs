using System.ComponentModel.DataAnnotations;

namespace CarHub.Models
{
    /// <summary>
    /// Model (ViewModel) używany do rejestracji nowego użytkownika
    /// Zawiera wszystkie pola wymagane podczas tworzenia konta
    /// </summary>
    public class RegisterViewModel
    {
        /// <summary>
        /// Adres email - służy jako login użytkownika
        /// Pole wymagane, musi być w poprawnym formacie email
        /// </summary>
        [Required(ErrorMessage = "Adres e-mail jest wymagany")]
        [EmailAddress(ErrorMessage = "Niepoprawny format adresu e-mail")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        /// <summary>
        /// Hasło użytkownika
        /// Pole wymagane, typ Password ukrywa znaki podczas wpisywania
        /// </summary>
        [Required(ErrorMessage = "Hasło jest wymagane")]
        [DataType(DataType.Password)]
        [Display(Name = "Hasło")]
        [StringLength(100, ErrorMessage = "Hasło musi mieć minimum {2} znaków", MinimumLength = 6)]
        public string Password { get; set; }

        /// <summary>
        /// Potwierdzenie hasła - musi być identyczne z polem Password
        /// Atrybut [Compare] automatycznie sprawdza czy wartości są takie same
        /// </summary>
        [DataType(DataType.Password)]
        [Display(Name = "Potwierdź hasło")]
        [Compare("Password", ErrorMessage = "Hasła nie są zgodne")]
        public string ConfirmPassword { get; set; }

        /// <summary>
        /// Imię użytkownika - pole wymagane
        /// </summary>
        [Required(ErrorMessage = "Imię jest wymagane")]
        [Display(Name = "Imię")]
        [StringLength(50)]
        public string FirstName { get; set; }

        /// <summary>
        /// Nazwisko użytkownika - pole wymagane
        /// </summary>
        [Required(ErrorMessage = "Nazwisko jest wymagane")]
        [Display(Name = "Nazwisko")]
        [StringLength(50)]
        public string LastName { get; set; }

        /// <summary>
        /// Adres zamieszkania użytkownika - pole wymagane
        /// Może być wyświetlany w ogłoszeniach jako lokalizacja sprzedającego
        /// </summary>
        [Required(ErrorMessage = "Adres jest wymagany")]
        [Display(Name = "Adres")]
        [StringLength(200)]
        public string Address { get; set; }
    }
}
