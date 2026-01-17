using CarHub.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CarHub.Data
{
    /// <summary>
    /// Klasa kontekstu bazy danych aplikacji CarHub
    /// Dziedziczy po IdentityDbContext, co daje nam gotową obsługę użytkowników, ról i autoryzacji
    /// ApplicationDbContext zarządza wszystkimi tabelami w bazie danych
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        /// <summary>
        /// Konstruktor przyjmujący opcje konfiguracji bazy danych
        /// Options zawiera informacje o typie bazy (SQLite, SQL Server, etc.) i connection string
        /// </summary>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// DbSet reprezentujący tabelę ogłoszeń pojazdów w bazie danych
        /// Entity Framework automatycznie tworzy tabelę "VehicleListings" na podstawie tej właściwości
        /// Możemy używać tego DbSet do wykonywania operacji CRUD (Create, Read, Update, Delete)
        /// </summary>
        public DbSet<VehicleListing> VehicleListings { get; set; }

        /// <summary>
        /// DbSet reprezentujący tabelę kategorii pojazdów
        /// </summary>
        public DbSet<Category> Categories { get; set; }

        /// <summary>
        /// DbSet reprezentujący tabelę komentarzy do ogłoszeń
        /// </summary>
        public DbSet<Comment> Comments { get; set; }

        /// <summary>
        /// DbSet reprezentujący tabelę ulubionych ogłoszeń użytkowników
        /// </summary>
        public DbSet<Favorite> Favorites { get; set; }

        /// <summary>
        /// DbSet reprezentujący tabelę rezerwacji pojazdów
        /// </summary>
        public DbSet<Reservation> Reservations { get; set; }

        /// <summary>
        /// Metoda wywoływana podczas tworzenia modelu bazy danych
        /// Tutaj możemy dodać dodatkową konfigurację relacji, indeksów, ograniczeń, etc.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Wywołanie metody bazowej - konieczne dla poprawnego działania Identity
            base.OnModelCreating(builder);

            // Konfiguracja relacji między VehicleListing a ApplicationUser (1-do-wielu)
            // Jeden użytkownik może mieć wiele ogłoszeń, każde ogłoszenie należy do jednego użytkownika
            builder.Entity<VehicleListing>()
                .HasOne(v => v.Owner)  // Każde ogłoszenie ma jednego właściciela
                .WithMany(u => u.Listings)  // Każdy użytkownik ma wiele ogłoszeń
                .HasForeignKey(v => v.OwnerId)  // Klucz obcy to OwnerId
                .OnDelete(DeleteBehavior.Cascade);  // Gdy usuniemy użytkownika, usuń też jego ogłoszenia

            // Konfiguracja relacji między VehicleListing a Category (wiele-do-jednego)
            builder.Entity<VehicleListing>()
                .HasOne(v => v.Category)
                .WithMany(c => c.Listings)
                .HasForeignKey(v => v.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);  // Gdy usuniemy kategorię, ogłoszenie zostaje bez kategorii

            // Konfiguracja relacji dla Comment
            builder.Entity<Comment>()
                .HasOne(c => c.Listing)
                .WithMany(v => v.Comments)
                .HasForeignKey(c => c.ListingId)
                .OnDelete(DeleteBehavior.Cascade);  // Usuń komentarze gdy usuniesz ogłoszenie

            builder.Entity<Comment>()
                .HasOne(c => c.Author)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);  // Usuń komentarze gdy usuniesz użytkownika

            // Konfiguracja relacji dla Favorite (tabela łącząca)
            builder.Entity<Favorite>()
                .HasOne(f => f.Listing)
                .WithMany(v => v.Favorites)
                .HasForeignKey(f => f.ListingId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Favorite>()
                .HasOne(f => f.User)
                .WithMany(u => u.Favorites)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unikalny indeks - użytkownik może dodać ogłoszenie do ulubionych tylko raz
            builder.Entity<Favorite>()
                .HasIndex(f => new { f.UserId, f.ListingId })
                .IsUnique();

            // Konfiguracja relacji dla Reservation
            builder.Entity<Reservation>()
                .HasOne(r => r.Listing)
                .WithMany(v => v.Reservations)
                .HasForeignKey(r => r.ListingId)
                .OnDelete(DeleteBehavior.Cascade);  // Usuń rezerwacje gdy usuniesz ogłoszenie

            builder.Entity<Reservation>()
                .HasOne(r => r.Buyer)
                .WithMany(u => u.Reservations)
                .HasForeignKey(r => r.BuyerId)
                .OnDelete(DeleteBehavior.Cascade);  // Usuń rezerwacje gdy usuniesz użytkownika
        }
    }
}
