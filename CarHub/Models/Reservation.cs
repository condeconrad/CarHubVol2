using System.ComponentModel.DataAnnotations;

namespace CarHub.Models
{
    /// <summary>
    /// Status rezerwacji pojazdu
    /// </summary>
    public enum ReservationStatus
    {
        [Display(Name = "Oczekujaca")]
        Pending = 0,

        [Display(Name = "Potwierdzona")]
        Confirmed = 1,

        [Display(Name = "Odrzucona")]
        Rejected = 2,

        [Display(Name = "Anulowana")]
        Cancelled = 3
    }

    /// <summary>
    /// Model reprezentujacy rezerwacje/kupno pojazdu
    /// Relacja: Kupujacy (Buyer) rezerwuje pojazd (Listing) od Sprzedajacego (Owner)
    /// </summary>
    public class Reservation
    {
        public int Id { get; set; }

        [Display(Name = "Data rezerwacji")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Data aktualizacji")]
        public DateTime? UpdatedAt { get; set; }

        [Display(Name = "Status")]
        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

        [Display(Name = "Wiadomosc od kupujacego")]
        [StringLength(500, ErrorMessage = "Wiadomosc nie moze byc dluzsza niz 500 znakow")]
        public string? BuyerMessage { get; set; }

        [Display(Name = "Odpowiedz sprzedajacego")]
        [StringLength(500, ErrorMessage = "Odpowiedz nie moze byc dluzsza niz 500 znakow")]
        public string? SellerResponse { get; set; }

        // Klucz obcy: Kupujacy (uzytkownik skladajacy rezerwacje)
        [Required]
        public string BuyerId { get; set; } = string.Empty;
        public ApplicationUser? Buyer { get; set; }

        // Klucz obcy: Ogloszenie ktore jest rezerwowane
        [Required]
        public int ListingId { get; set; }
        public VehicleListing? Listing { get; set; }
    }
}
