using CarHub.Data;
using CarHub.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CarHub.Controllers
{
    /// <summary>
    /// Kontroler obsługujący operacje CRUD dla ogłoszeń pojazdów
    /// Authorize - wymaga zalogowania dla wszystkich akcji w tym kontrolerze
    /// </summary>
    [Authorize]
    public class ListingsController : Controller
    {
        // Kontekst bazy danych - dostęp do tabel
        private readonly ApplicationDbContext _context;

        // UserManager - do pobierania informacji o zalogowanym użytkowniku
        private readonly UserManager<ApplicationUser> _userManager;
        
        /// <summary>
        /// Konstruktor - dependency injection automatycznie dostarcza potrzebne serwisy
        /// </summary>
        public ListingsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        /// <summary>
        /// Akcja wyświetlająca listę ogłoszeń (publiczną dla zalogowanych)
        /// Obsługuje wyszukiwanie po marce i modelu
        /// Admin widzi wszystkie ogłoszenia, zwykły użytkownik tylko aktywne
        /// </summary>
        public async Task<IActionResult> Index(string searchBrand, string searchModel)
        {
            // Pobierz zalogowanego użytkownika
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge(); // Jeśli brak użytkownika - przekieruj do logowania

            // Sprawdź czy użytkownik jest adminem
            bool isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            // Zapytanie do bazy - pobierz ogłoszenia wraz z właścicielami i kategorią (Include)
            var query = _context.VehicleListings
                .Include(v => v.Owner)
                .Include(v => v.Category); // Join z tabelami użytkowników i kategorii

            // Filtrowanie: Admin widzi wszystkie, User tylko aktywne
            IQueryable<VehicleListing> filteredQuery;
            if (isAdmin)
            {
                // Admin widzi wszystkie ogłoszenia (także zarchiwizowane)
                filteredQuery = query;
            }
            else
            {
                // Zwykły użytkownik widzi tylko aktywne ogłoszenia
                filteredQuery = query.Where(v => v.Status == ListingStatus.Active);
            }

            // Wyszukiwanie po marce (jeśli podano)
            if (!string.IsNullOrEmpty(searchBrand))
            {
                filteredQuery = filteredQuery.Where(v => v.Brand.Contains(searchBrand));
                ViewData["SearchBrand"] = searchBrand; // Zachowaj wartość w formularzu
            }

            // Wyszukiwanie po modelu (jeśli podano)
            if (!string.IsNullOrEmpty(searchModel))
            {
                filteredQuery = filteredQuery.Where(v => v.Model.Contains(searchModel));
                ViewData["SearchModel"] = searchModel; // Zachowaj wartość w formularzu
            }

            // Sortowanie: najnowsze ogłoszenia na górze
            var listings = await filteredQuery
                .OrderByDescending(v => v.CreatedAt)
                .ToListAsync();

            return View(listings);
        }

        /// <summary>
        /// Akcja wyświetlająca listę własnych ogłoszeń użytkownika
        /// Każdy zalogowany użytkownik widzi tylko swoje ogłoszenia
        /// </summary>
        public async Task<IActionResult> MyListings()
        {
            // Pobierz zalogowanego użytkownika
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            // Pobierz tylko ogłoszenia należące do zalogowanego użytkownika
            var myListings = await _context.VehicleListings
                .Where(v => v.OwnerId == user.Id)
                .OrderByDescending(v => v.CreatedAt)
                .ToListAsync();

            return View(myListings);
        }

        /// <summary>
        /// Akcja GET wyświetlająca szczegóły ogłoszenia
        /// Każdy zalogowany użytkownik może zobaczyć szczegóły
        /// </summary>
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            // Pobierz ogłoszenie wraz z danymi właściciela, kategorią i komentarzami
            var listing = await _context.VehicleListings
                .Include(v => v.Owner)
                .Include(v => v.Category)
                .Include(v => v.Comments)
                    .ThenInclude(c => c.Author)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (listing == null) return NotFound();

            // Sprawdź czy użytkownik dodał to ogłoszenie do ulubionych
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                ViewBag.IsFavorite = await _context.Favorites
                    .AnyAsync(f => f.UserId == user.Id && f.ListingId == id);
            }

            return View(listing);
        }

        /// <summary>
        /// Akcja GET wyświetlająca formularz tworzenia nowego ogłoszenia
        /// </summary>
        public async Task<IActionResult> Create()
        {
            // Pobierz kategorie do dropdown
            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
            return View(new VehicleListing());
        }

        /// <summary>
        /// Akcja POST zapisująca nowe ogłoszenie do bazy danych
        /// Obsługuje upload zdjęcia lub URL
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VehicleListing listing, IFormFile? imageFile)
        {
            // Usuń z walidacji pola które wypełniamy automatycznie
            ModelState.Remove("Owner");
            ModelState.Remove("OwnerId");

            if (ModelState.IsValid)
            {
                // Pobierz zalogowanego użytkownika
                var user = await _userManager.GetUserAsync(User);

                // Obsługa uploadu zdjęcia
                if (imageFile != null && imageFile.Length > 0)
                {
                    // Sprawdź czy to obraz
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                    var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

                    if (allowedExtensions.Contains(extension))
                    {
                        // Wygeneruj unikalną nazwę pliku
                        var fileName = $"{Guid.NewGuid()}{extension}";
                        var filePath = Path.Combine("wwwroot/images/vehicles", fileName);

                        // Zapisz plik
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }

                        // Ustaw URL do zdjęcia (względna ścieżka)
                        listing.ImageUrl = $"/images/vehicles/{fileName}";
                    }
                }

                // Ustaw właściciela i domyślny status
                listing.OwnerId = user.Id;
                listing.Status = ListingStatus.Active;
                listing.CreatedAt = DateTime.UtcNow;

                // Dodaj ogłoszenie do bazy
                _context.VehicleListings.Add(listing);
                await _context.SaveChangesAsync();

                // Przekieruj do listy ogłoszeń
                return RedirectToAction(nameof(MyListings));
            }

            // Jeśli walidacja nie przeszła - pokaż formularz ponownie z błędami
            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
            return View(listing);
        }

        /// <summary>
        /// Akcja GET wyświetlająca formularz edycji ogłoszenia
        /// Użytkownik może edytować tylko własne ogłoszenia
        /// Admin może edytować wszystkie
        /// </summary>
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var listing = await _context.VehicleListings.FindAsync(id);
            if (listing == null) return NotFound();

            // Pobierz zalogowanego użytkownika
            var user = await _userManager.GetUserAsync(User);
            bool isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            // Sprawdź czy użytkownik ma prawo edytować to ogłoszenie
            if (!isAdmin && listing.OwnerId != user.Id)
            {
                return Forbid(); // 403 - brak uprawnień
            }

            // Pobierz kategorie do dropdown
            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", listing.CategoryId);
            return View(listing);
        }

        /// <summary>
        /// Akcja POST zapisująca zmodyfikowane ogłoszenie
        /// Obsługuje upload nowego zdjęcia
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VehicleListing listing, IFormFile? imageFile)
        {
            if (id != listing.Id) return NotFound();

            // Pobierz oryginalne ogłoszenie z bazy
            var original = await _context.VehicleListings.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id);
            if (original == null) return NotFound();

            // Pobierz zalogowanego użytkownika
            var user = await _userManager.GetUserAsync(User);
            bool isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            // Sprawdź uprawnienia
            if (!isAdmin && original.OwnerId != user.Id)
            {
                return Forbid();
            }

            // Obsługa uploadu nowego zdjęcia
            if (imageFile != null && imageFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

                if (allowedExtensions.Contains(extension))
                {
                    // Usuń stare zdjęcie jeśli istnieje i jest lokalne
                    if (!string.IsNullOrEmpty(original.ImageUrl) && original.ImageUrl.StartsWith("/images/"))
                    {
                        var oldFilePath = Path.Combine("wwwroot", original.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldFilePath))
                        {
                            System.IO.File.Delete(oldFilePath);
                        }
                    }

                    // Zapisz nowe zdjęcie
                    var fileName = $"{Guid.NewGuid()}{extension}";
                    var filePath = Path.Combine("wwwroot/images/vehicles", fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    listing.ImageUrl = $"/images/vehicles/{fileName}";
                }
            }
            else
            {
                // Zachowaj stare zdjęcie jeśli nie uploadowano nowego
                listing.ImageUrl = original.ImageUrl;
            }

            // Zachowaj niezmienne pola
            listing.OwnerId = original.OwnerId;
            listing.CreatedAt = original.CreatedAt;

            // Tylko admin może zmieniać status
            if (!isAdmin)
            {
                listing.Status = original.Status;
            }

            ModelState.Remove("Owner");
            ModelState.Remove("OwnerId");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(listing);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.VehicleListings.Any(e => e.Id == listing.Id))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(MyListings));
            }

            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", listing.CategoryId);
            return View(listing);
        }

        /// <summary>
        /// Akcja usuwania ogłoszenia
        /// Użytkownik może usuwać tylko własne ogłoszenia
        /// Admin może usuwać wszystkie
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var listing = await _context.VehicleListings.FindAsync(id);
            if (listing == null) return NotFound();

            // Pobierz zalogowanego użytkownika
            var user = await _userManager.GetUserAsync(User);
            bool isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            // Sprawdź uprawnienia
            if (!isAdmin && listing.OwnerId != user.Id)
            {
                return Forbid();
            }

            // Usuń ogłoszenie z bazy
            _context.VehicleListings.Remove(listing);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyListings));
        }

        /// <summary>
        /// Panel administracyjny ze statystykami
        /// Dostępny TYLKO dla administratora
        /// </summary>
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Dashboard()
        {
            // STATYSTYKA 1: Liczba wszystkich użytkowników
            var totalUsers = await _context.Users.CountAsync();

            // STATYSTYKA 2: Liczba wszystkich ogłoszeń
            var totalListings = await _context.VehicleListings.CountAsync();

            // STATYSTYKA 3: Liczba aktywnych ogłoszeń
            var activeListings = await _context.VehicleListings
                .CountAsync(v => v.Status == ListingStatus.Active);

            // STATYSTYKA 4: Statystyki według statusu
            var statusStats = await _context.VehicleListings
                .GroupBy(v => v.Status)
                .Select(g => new { Name = g.Key.ToString(), Count = g.Count() })
                .ToListAsync();

            // STATYSTYKA 5: Najpopularniejsze marki (top 10)
            var brandStats = await _context.VehicleListings
                .GroupBy(v => v.Brand)
                .Select(g => new { Brand = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(10)
                .ToListAsync();

            // STATYSTYKA 6: Średnia cena wszystkich ogłoszeń
            var averagePrice = await _context.VehicleListings
                .Where(v => v.Status == ListingStatus.Active)
                .AverageAsync(v => (double?)v.Price) ?? 0;

            // STATYSTYKA 7: Mediana cen (w uproszczeniu - posortuj i weź środkowy element)
            // SQLite nie obsługuje ORDER BY dla decimal - najpierw pobierz dane, potem sortuj w pamięci
            var prices = await _context.VehicleListings
                .Where(v => v.Status == ListingStatus.Active)
                .Select(v => v.Price)
                .ToListAsync();

            // Sortowanie w pamięci (LINQ to Objects)
            prices = prices.OrderBy(p => p).ToList();

            decimal medianPrice = 0;
            if (prices.Count > 0)
            {
                int middle = prices.Count / 2;
                if (prices.Count % 2 == 0)
                    medianPrice = (prices[middle - 1] + prices[middle]) / 2;
                else
                    medianPrice = prices[middle];
            }

            // STATYSTYKA 8: Najdroższa i najtańsza oferta
            var maxPrice = prices.Count > 0 ? prices.Max() : 0;
            var minPrice = prices.Count > 0 ? prices.Min() : 0;

            // Przekazanie statystyk do widoku przez ViewBag
            ViewBag.TotalUsers = totalUsers;
            ViewBag.TotalListings = totalListings;
            ViewBag.ActiveListings = activeListings;
            ViewBag.StatusStats = statusStats;
            ViewBag.BrandStats = brandStats;
            ViewBag.AveragePrice = averagePrice;
            ViewBag.MedianPrice = medianPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.MinPrice = minPrice;

            return View();
        }

        // ==================== KOMENTARZE ====================

        /// <summary>
        /// Akcja POST dodająca komentarz do ogłoszenia
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int listingId, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return RedirectToAction(nameof(Details), new { id = listingId });
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var comment = new Comment
            {
                Content = content,
                ListingId = listingId,
                AuthorId = user.Id,
                CreatedAt = DateTime.UtcNow
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = listingId });
        }

        /// <summary>
        /// Akcja POST usuwająca komentarz
        /// Użytkownik może usunąć tylko swój komentarz, Admin może usunąć każdy
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteComment(int commentId, int listingId)
        {
            var comment = await _context.Comments.FindAsync(commentId);
            if (comment == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            bool isAdmin = await _userManager.IsInRoleAsync(user!, "Admin");

            // Sprawdź uprawnienia - tylko autor lub admin
            if (!isAdmin && comment.AuthorId != user!.Id)
            {
                return Forbid();
            }

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = listingId });
        }

        // ==================== ULUBIONE ====================

        /// <summary>
        /// Akcja POST dodająca/usuwająca ogłoszenie z ulubionych (toggle)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFavorite(int listingId, string? returnUrl)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            // Sprawdź czy już jest w ulubionych
            var existing = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == user.Id && f.ListingId == listingId);

            if (existing != null)
            {
                // Usuń z ulubionych
                _context.Favorites.Remove(existing);
            }
            else
            {
                // Dodaj do ulubionych
                var favorite = new Favorite
                {
                    UserId = user.Id,
                    ListingId = listingId,
                    AddedAt = DateTime.UtcNow
                };
                _context.Favorites.Add(favorite);
            }

            await _context.SaveChangesAsync();

            // Przekieruj z powrotem
            if (!string.IsNullOrEmpty(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction(nameof(Details), new { id = listingId });
        }

        /// <summary>
        /// Akcja wyświetlająca listę ulubionych ogłoszeń użytkownika
        /// </summary>
        public async Task<IActionResult> Favorites()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            // Pobierz ulubione ogłoszenia użytkownika wraz z danymi
            var favorites = await _context.Favorites
                .Where(f => f.UserId == user.Id)
                .Include(f => f.Listing)
                    .ThenInclude(l => l!.Owner)
                .Include(f => f.Listing)
                    .ThenInclude(l => l!.Category)
                .OrderByDescending(f => f.AddedAt)
                .Select(f => f.Listing)
                .ToListAsync();

            return View(favorites);
        }

        // ==================== REZERWACJE ====================

        /// <summary>
        /// Akcja POST tworząca rezerwację na pojazd
        /// Użytkownik nie może rezerwować własnego ogłoszenia ani już zarezerwowanego/sprzedanego
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reserve(int listingId, string? message)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            // Pobierz ogłoszenie
            var listing = await _context.VehicleListings.FindAsync(listingId);
            if (listing == null) return NotFound();

            // Walidacja: nie można rezerwować własnego ogłoszenia
            if (listing.OwnerId == user.Id)
            {
                TempData["Error"] = "Nie możesz zarezerwować własnego ogłoszenia.";
                return RedirectToAction(nameof(Details), new { id = listingId });
            }

            // Walidacja: ogłoszenie musi być aktywne
            if (listing.Status != ListingStatus.Active)
            {
                TempData["Error"] = "To ogłoszenie nie jest już dostępne do rezerwacji.";
                return RedirectToAction(nameof(Details), new { id = listingId });
            }

            // Walidacja: sprawdź czy użytkownik nie ma już aktywnej rezerwacji
            var existingReservation = await _context.Reservations
                .FirstOrDefaultAsync(r => r.BuyerId == user.Id
                    && r.ListingId == listingId
                    && r.Status == ReservationStatus.Pending);

            if (existingReservation != null)
            {
                TempData["Error"] = "Masz już aktywną rezerwację na to ogłoszenie.";
                return RedirectToAction(nameof(Details), new { id = listingId });
            }

            // Utwórz rezerwację
            var reservation = new Reservation
            {
                BuyerId = user.Id,
                ListingId = listingId,
                BuyerMessage = message,
                Status = ReservationStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Rezerwacja została wysłana. Oczekuj na potwierdzenie sprzedającego.";
            return RedirectToAction(nameof(MyReservations));
        }

        /// <summary>
        /// Akcja wyświetlająca rezerwacje użytkownika (jako kupujący)
        /// </summary>
        public async Task<IActionResult> MyReservations()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var reservations = await _context.Reservations
                .Where(r => r.BuyerId == user.Id)
                .Include(r => r.Listing)
                    .ThenInclude(l => l!.Owner)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(reservations);
        }

        /// <summary>
        /// Akcja wyświetlająca przychodzące rezerwacje na ogłoszenia użytkownika
        /// Dostępna dla właściciela ogłoszeń i admina
        /// </summary>
        public async Task<IActionResult> IncomingReservations()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            bool isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            IQueryable<Reservation> query = _context.Reservations
                .Include(r => r.Listing)
                .Include(r => r.Buyer);

            if (isAdmin)
            {
                // Admin widzi wszystkie rezerwacje
                query = query.OrderByDescending(r => r.CreatedAt);
            }
            else
            {
                // Użytkownik widzi tylko rezerwacje na swoje ogłoszenia
                query = query
                    .Where(r => r.Listing!.OwnerId == user.Id)
                    .OrderByDescending(r => r.CreatedAt);
            }

            var reservations = await query.ToListAsync();
            return View(reservations);
        }

        /// <summary>
        /// Akcja POST potwierdzająca rezerwację
        /// Tylko właściciel ogłoszenia lub admin może potwierdzić
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmReservation(int reservationId, string? response)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var reservation = await _context.Reservations
                .Include(r => r.Listing)
                .FirstOrDefaultAsync(r => r.Id == reservationId);

            if (reservation == null) return NotFound();

            bool isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            // Sprawdź uprawnienia
            if (!isAdmin && reservation.Listing?.OwnerId != user.Id)
            {
                return Forbid();
            }

            // Sprawdź czy rezerwacja jest w stanie Pending
            if (reservation.Status != ReservationStatus.Pending)
            {
                TempData["Error"] = "Ta rezerwacja nie może być już potwierdzona.";
                return RedirectToAction(nameof(IncomingReservations));
            }

            // Potwierdź rezerwację
            reservation.Status = ReservationStatus.Confirmed;
            reservation.SellerResponse = response;
            reservation.UpdatedAt = DateTime.UtcNow;

            // Zmień status ogłoszenia na Sold
            if (reservation.Listing != null)
            {
                reservation.Listing.Status = ListingStatus.Sold;
            }

            // Odrzuć inne oczekujące rezerwacje na to ogłoszenie
            var otherReservations = await _context.Reservations
                .Where(r => r.ListingId == reservation.ListingId
                    && r.Id != reservationId
                    && r.Status == ReservationStatus.Pending)
                .ToListAsync();

            foreach (var other in otherReservations)
            {
                other.Status = ReservationStatus.Rejected;
                other.SellerResponse = "Ogłoszenie zostało sprzedane innemu kupującemu.";
                other.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Rezerwacja została potwierdzona. Ogłoszenie oznaczone jako sprzedane.";
            return RedirectToAction(nameof(IncomingReservations));
        }

        /// <summary>
        /// Akcja POST odrzucająca rezerwację
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectReservation(int reservationId, string? response)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var reservation = await _context.Reservations
                .Include(r => r.Listing)
                .FirstOrDefaultAsync(r => r.Id == reservationId);

            if (reservation == null) return NotFound();

            bool isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            if (!isAdmin && reservation.Listing?.OwnerId != user.Id)
            {
                return Forbid();
            }

            if (reservation.Status != ReservationStatus.Pending)
            {
                TempData["Error"] = "Ta rezerwacja nie może być już odrzucona.";
                return RedirectToAction(nameof(IncomingReservations));
            }

            reservation.Status = ReservationStatus.Rejected;
            reservation.SellerResponse = response;
            reservation.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Rezerwacja została odrzucona.";
            return RedirectToAction(nameof(IncomingReservations));
        }

        /// <summary>
        /// Akcja POST anulująca rezerwację (przez kupującego)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelReservation(int reservationId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var reservation = await _context.Reservations
                .FirstOrDefaultAsync(r => r.Id == reservationId);

            if (reservation == null) return NotFound();

            // Tylko kupujący może anulować swoją rezerwację
            if (reservation.BuyerId != user.Id)
            {
                return Forbid();
            }

            if (reservation.Status != ReservationStatus.Pending)
            {
                TempData["Error"] = "Ta rezerwacja nie może być już anulowana.";
                return RedirectToAction(nameof(MyReservations));
            }

            reservation.Status = ReservationStatus.Cancelled;
            reservation.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Rezerwacja została anulowana.";
            return RedirectToAction(nameof(MyReservations));
        }
    }
}
