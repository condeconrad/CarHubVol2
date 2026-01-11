using CarHub.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CarHub.Controllers
{
    /// <summary>
    /// Kontroler obsługujący operacje związane z kontem użytkownika
    /// Zawiera akcje: logowanie, rejestracja, wylogowanie
    /// </summary>
    public class AccountController : Controller
    {
        // UserManager - klasa pomocnicza do zarządzania użytkownikami (tworzenie, usuwanie, modyfikacja)
        private readonly UserManager<ApplicationUser> _userManager;

        // SignInManager - klasa pomocnicza do zarządzania sesjami użytkowników (logowanie, wylogowanie)
        private readonly SignInManager<ApplicationUser> _signInManager;

        /// <summary>
        /// Konstruktor kontrolera - ASP.NET Core automatycznie wstrzykuje (Dependency Injection) potrzebne serwisy
        /// </summary>
        public AccountController(UserManager<ApplicationUser> userManager,
                                 SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        /// <summary>
        /// Akcja GET wyświetlająca formularz rejestracji
        /// Metoda HTTP GET służy do pobierania/wyświetlania danych (nie modyfikuje niczego)
        /// </summary>
        [HttpGet]
        public IActionResult Register()
        {
            return View(); // Zwraca widok Register.cshtml
        }

        /// <summary>
        /// Akcja GET wyświetlająca formularz logowania
        /// </summary>
        [HttpGet]
        public IActionResult Login()
        {
            return View(); // Zwraca widok Login.cshtml
        }

        /// <summary>
        /// Akcja POST obsługująca logowanie użytkownika
        /// Metoda HTTP POST służy do wysyłania/zapisywania danych
        /// ValidateAntiForgeryToken - zabezpieczenie przed atakami CSRF
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            // Sprawdzenie czy dane z formularza są poprawne (zgodne z walidacją w modelu)
            if (!ModelState.IsValid)
                return View(model); // Jeśli nie - wróć do formularza z błędami

            // Próba zalogowania użytkownika
            var result = await _signInManager.PasswordSignInAsync(
                model.Email,              // Login (w naszym przypadku email)
                model.Password,           // Hasło
                isPersistent: false,      // Czy sesja ma być trwała (false = tylko do zamknięcia przeglądarki)
                lockoutOnFailure: false); // Czy blokować konto po wielu nieudanych próbach

            // Jeśli logowanie się powiodło
            if (result.Succeeded)
                return RedirectToAction("Index", "Listings"); // Przekieruj do listy ogłoszeń

            // Jeśli logowanie się nie powiodło - dodaj błąd i pokaż formularz ponownie
            ModelState.AddModelError("", "Nieprawidłowy email lub hasło");
            return View(model);
        }

        /// <summary>
        /// Akcja wylogowania użytkownika
        /// Może być wywołana zarówno GET jak i POST
        /// </summary>
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync(); // Wyloguj użytkownika (usuń sesję)
            return RedirectToAction("Index", "Home"); // Przekieruj na stronę główną
        }

        /// <summary>
        /// Akcja POST obsługująca rejestrację nowego użytkownika
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            // Sprawdzenie poprawności danych z formularza
            if (ModelState.IsValid)
            {
                // Tworzenie nowego użytkownika na podstawie danych z formularza
                var user = new ApplicationUser
                {
                    UserName = model.Email,     // UserName jest wymagany przez Identity, używamy email
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Address = model.Address
                };

                // Próba utworzenia użytkownika w bazie danych
                // UserManager automatycznie hashuje hasło (bezpieczne przechowywanie)
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // Przypisanie roli "User" do nowo utworzonego użytkownika
                    // Admin jest tworzony automatycznie w Program.cs
                    await _userManager.AddToRoleAsync(user, "User");

                    // Automatyczne zalogowanie po rejestracji
                    await _signInManager.SignInAsync(user, isPersistent: false);

                    // Przekierowanie do listy ogłoszeń
                    return RedirectToAction("Index", "Listings");
                }

                // Jeśli wystąpiły błędy podczas rejestracji (np. hasło za słabe)
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            // Jeśli walidacja nie przeszła lub wystąpiły błędy - pokaż formularz ponownie
            return View(model);
        }
    }
}