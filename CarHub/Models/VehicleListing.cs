using System.ComponentModel.DataAnnotations;

namespace CarHub.Models
{
    /// <summary>
    /// Enum reprezentujący status ogłoszenia pojazdu
    /// - Active: Ogłoszenie jest aktywne i widoczne dla wszystkich
    /// - Sold: Pojazd został sprzedany
    /// - Archived: Ogłoszenie zostało zarchiwizowane przez admina
    /// </summary>
    public enum ListingStatus
    {
        [Display(Name = "Aktywne")]
        Active = 0,

        [Display(Name = "Sprzedane")]
        Sold = 1,

        [Display(Name = "Zarchiwizowane")]
        Archived = 2
    }

    /// <summary>
    /// Enum reprezentujący typ nadwozia pojazdu
    /// Zawiera najpopularniejsze typy nadwozi samochodowych
    /// </summary>
    public enum BodyType
    {
        [Display(Name = "Sedan")]
        Sedan,

        [Display(Name = "Hatchback")]
        Hatchback,

        [Display(Name = "Kombi")]
        Kombi,

        [Display(Name = "SUV")]
        SUV,

        [Display(Name = "Coupe")]
        Coupe,

        [Display(Name = "Kabriolet")]
        Cabrio,

        [Display(Name = "Van")]
        Van,

        [Display(Name = "Pickup")]
        Pickup,

        [Display(Name = "Motocykl")]
        Motorcycle
    }

    /// <summary>
    /// Enum reprezentujący rodzaj paliwa
    /// </summary>
    public enum FuelType
    {
        [Display(Name = "Benzyna")]
        Petrol,

        [Display(Name = "Diesel")]
        Diesel,

        [Display(Name = "Elektryczny")]
        Electric,

        [Display(Name = "Hybryda")]
        Hybrid,

        [Display(Name = "LPG")]
        LPG,

        [Display(Name = "CNG")]
        CNG
    }

    /// <summary>
    /// Model reprezentujący ogłoszenie pojazdu w systemie CarHub
    /// Zawiera wszystkie podstawowe informacje o pojeździe wystawionym na sprzedaż
    /// Relacja: Jeden użytkownik (ApplicationUser) może mieć wiele ogłoszeń (VehicleListing)
    /// </summary>
    public class VehicleListing
    {
        /// <summary>
        /// Unikalny identyfikator ogłoszenia (klucz główny w bazie danych)
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Marka pojazdu (np. BMW, Mercedes, Ford)
        /// Pole wymagane - użytkownik musi podać markę
        /// </summary>
        [Required(ErrorMessage = "Marka jest wymagana")]
        [Display(Name = "Marka")]
        [StringLength(50, ErrorMessage = "Marka nie może być dłuższa niż 50 znaków")]
        public string Brand { get; set; }

        /// <summary>
        /// Model pojazdu (np. M3, C-Class, Mustang)
        /// Pole wymagane
        /// </summary>
        [Required(ErrorMessage = "Model jest wymagany")]
        [Display(Name = "Model")]
        [StringLength(50, ErrorMessage = "Model nie może być dłuższy niż 50 znaków")]
        public string Model { get; set; }

        /// <summary>
        /// Cena pojazdu w PLN
        /// Pole wymagane, musi być większe niż 0
        /// </summary>
        [Required(ErrorMessage = "Cena jest wymagana")]
        [Display(Name = "Cena (PLN)")]
        [Range(1, 100000000, ErrorMessage = "Cena musi być większa niż 0")]
        public decimal Price { get; set; }

        /// <summary>
        /// Rok produkcji pojazdu
        /// Musi być w zakresie 1900 - bieżący rok + 1 (dla nowych modeli)
        /// </summary>
        [Required(ErrorMessage = "Rok produkcji jest wymagany")]
        [Display(Name = "Rok produkcji")]
        [Range(1900, 2026, ErrorMessage = "Podaj prawidłowy rok produkcji")]
        public int Year { get; set; }

        /// <summary>
        /// Typ nadwozia (Sedan, SUV, Hatchback, etc.)
        /// Używamy enum BodyType
        /// </summary>
        [Required(ErrorMessage = "Typ nadwozia jest wymagany")]
        [Display(Name = "Typ nadwozia")]
        public BodyType BodyType { get; set; }

        /// <summary>
        /// Pojemność silnika w litrach (np. 2.0, 3.5)
        /// Wartość opcjonalna
        /// </summary>
        [Display(Name = "Pojemność silnika (L)")]
        [Range(0.5, 10.0, ErrorMessage = "Pojemność silnika musi być w zakresie 0.5 - 10.0 L")]
        public decimal? EngineCapacity { get; set; }

        /// <summary>
        /// Rodzaj paliwa (Benzyna, Diesel, Elektryczny, etc.)
        /// Używamy enum FuelType
        /// </summary>
        [Required(ErrorMessage = "Rodzaj paliwa jest wymagany")]
        [Display(Name = "Rodzaj paliwa")]
        public FuelType FuelType { get; set; }

        /// <summary>
        /// Krótki opis pojazdu - opcjonalny
        /// Użytkownik może dodać dodatkowe informacje, historię, stan techniczny itp.
        /// </summary>
        [Display(Name = "Opis")]
        [StringLength(1000, ErrorMessage = "Opis nie może być dłuższy niż 1000 znaków")]
        public string? Description { get; set; }

        /// <summary>
        /// URL do zdjęcia pojazdu
        /// Może być link do zewnętrznego obrazu lub ścieżka do pliku w wwwroot
        /// </summary>
        [Display(Name = "Zdjęcie (URL)")]
        [StringLength(500, ErrorMessage = "URL zdjęcia nie może być dłuższy niż 500 znaków")]
        public string? ImageUrl { get; set; }

        /// <summary>
        /// Status ogłoszenia (Aktywne, Sprzedane, Zarchiwizowane)
        /// Domyślnie każde nowe ogłoszenie jest "Aktywne"
        /// </summary>
        [Display(Name = "Status")]
        public ListingStatus Status { get; set; } = ListingStatus.Active;

        /// <summary>
        /// Data utworzenia ogłoszenia
        /// Automatycznie ustawiana przy tworzeniu nowego ogłoszenia
        /// </summary>
        [Display(Name = "Data dodania")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// ID właściciela ogłoszenia (klucz obcy do tabeli AspNetUsers)
        /// Każde ogłoszenie musi mieć właściciela
        /// </summary>
        public string? OwnerId { get; set; }

        /// <summary>
        /// Nawigacyjna właściwość do użytkownika (właściciela ogłoszenia)
        /// Entity Framework wykorzystuje to do budowania relacji między tabelami
        /// </summary>
        public ApplicationUser? Owner { get; set; }

        /// <summary>
        /// ID kategorii pojazdu (klucz obcy do tabeli Categories)
        /// </summary>
        public int? CategoryId { get; set; }

        /// <summary>
        /// Nawigacyjna właściwość do kategorii (relacja N:1)
        /// </summary>
        public Category? Category { get; set; }

        /// <summary>
        /// Kolekcja komentarzy do tego ogłoszenia (relacja 1:N)
        /// </summary>
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();

        /// <summary>
        /// Kolekcja ulubionych - użytkownicy którzy dodali to ogłoszenie do ulubionych
        /// </summary>
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

        /// <summary>
        /// Kolekcja rezerwacji na to ogłoszenie
        /// </summary>
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
