using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace CarHub.Models
{
    /// <summary>
    /// Klasa reprezentująca użytkownika aplikacji CarHub
    /// Rozszerza standardowy IdentityUser o dodatkowe pola
    /// Każdy użytkownik może mieć wiele ogłoszeń pojazdów (relacja 1-do-wielu)
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        /// <summary>
        /// Imię użytkownika - pole opcjonalne
        /// Oznaczone jako PersonalData dla zgodności z RODO
        /// </summary>
        [PersonalData]
        [Display(Name = "Imię")]
        public string? FirstName { get; set; }

        /// <summary>
        /// Nazwisko użytkownika - pole opcjonalne
        /// Oznaczone jako PersonalData dla zgodności z RODO
        /// </summary>
        [PersonalData]
        [Display(Name = "Nazwisko")]
        public string? LastName { get; set; }

        /// <summary>
        /// Adres użytkownika - pole opcjonalne
        /// Może być używane do wyświetlania lokalizacji sprzedającego
        /// Oznaczone jako PersonalData dla zgodności z RODO
        /// </summary>
        [PersonalData]
        [Display(Name = "Adres")]
        public string? Address { get; set; }

        /// <summary>
        /// Kolekcja ogłoszeń użytkownika (relacja 1-do-wielu)
        /// Jeden użytkownik może mieć wiele ogłoszeń
        /// Entity Framework automatycznie zarządza tą relacją
        /// </summary>
        public ICollection<VehicleListing> Listings { get; set; } = new List<VehicleListing>();

        /// <summary>
        /// Kolekcja komentarzy napisanych przez użytkownika (relacja 1:N)
        /// </summary>
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();

        /// <summary>
        /// Kolekcja ulubionych ogłoszeń użytkownika (relacja 1:N)
        /// </summary>
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

        /// <summary>
        /// Kolekcja rezerwacji zrobionych przez użytkownika (jako kupujący)
        /// </summary>
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
