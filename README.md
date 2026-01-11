# 🚗 CarHub - Portal Ogłoszeń Motoryzacyjnych

## 📝 Opis projektu

CarHub to aplikacja webowa do zarządzania ogłoszeniami motoryzacyjnymi, zbudowana w ASP.NET Core MVC z Entity Framework Core i SQLite.

Pełnofunkcjonalny portal z systemem użytkowników, uploadem zdjęć i panelem administracyjnym.

---

## ✨ Funkcjonalności

### Dla zwykłego użytkownika:
- ✅ Rejestracja i logowanie
- ✅ Przeglądanie publicznych ogłoszeń ze zdjęciami
- ✅ Wyszukiwanie ogłoszeń po marce i modelu
- ✅ Dodawanie własnych ogłoszeń z możliwością dodania zdjęcia (URL)
- ✅ Edycja własnych ogłoszeń
- ✅ Usuwanie własnych ogłoszeń
- ✅ Podgląd szczegółów ogłoszenia z dużym zdjęciem

### Dla administratora:
- ✅ Wszystkie funkcje użytkownika
- ✅ Przeglądanie wszystkich ogłoszeń (w tym zarchiwizowanych)
- ✅ Usuwanie dowolnych ogłoszeń
- ✅ Zmiana statusu ogłoszeń
- ✅ Panel administracyjny ze statystykami:
  - Liczba użytkowników
  - Liczba ogłoszeń (wszystkie i aktywne)
  - Statystyki według statusu
  - Najpopularniejsze marki (Top 10)
  - Średnia cena ogłoszeń
  - Mediana cen
  - Zakres cen (min-max)

---

## 🛠 Technologie

- **ASP.NET Core 8.0** - Framework webowy
- **Entity Framework Core** - ORM (Object-Relational Mapping)
- **SQLite** - Lekka, plikowa baza danych
- **ASP.NET Core Identity** - System autoryzacji i uwierzytelniania
- **Bootstrap 5** - Framework CSS
- **Razor Pages** - Silnik widoków

---

## 📂 Struktura projektu

```
CarHub/
├── Controllers/          # Kontrolery MVC
│   ├── AccountController.cs      # Logowanie, rejestracja
│   ├── HomeController.cs          # Strona główna
│   └── ListingsController.cs     # CRUD ogłoszeń, statystyki
├── Models/              # Modele danych
│   ├── VehicleListing.cs         # Model ogłoszenia pojazdu
│   ├── ApplicationUser.cs        # Rozszerzony model użytkownika
│   ├── LoginViewModel.cs         # Model formularza logowania
│   └── RegisterViewModel.cs      # Model formularza rejestracji
├── Views/               # Widoki Razor
│   ├── Home/            # Strona główna
│   ├── Account/         # Logowanie, rejestracja
│   ├── Listings/        # Widoki ogłoszeń
│   └── Shared/          # Wspólne elementy (layout, partial views)
├── Data/                # Kontekst bazy danych
│   └── ApplicationDbContext.cs
├── wwwroot/             # Pliki statyczne (CSS, JS, obrazy)
└── Program.cs           # Punkt wejścia aplikacji
```

---

## 🚀 Jak uruchomić aplikację?

### Wymagania:
- .NET 8.0 SDK lub nowszy
- Terminal/PowerShell

### Krok po kroku:

1. **Przejdź do folderu projektu:**
   ```bash
   cd /Users/konrad/Projects/CarHub/CarHub
   ```

2. **Zbuduj projekt:**
   ```bash
   dotnet build
   ```

3. **Uruchom aplikację:**
   ```bash
   dotnet run
   ```

4. **Otwórz przeglądarkę:**
   - Domyślnie: `https://localhost:5001` lub `http://localhost:5000`
   - Lub adres wyświetlony w terminalu

---

## 👤 Konta testowe

Aplikacja automatycznie tworzy konta testowe przy pierwszym uruchomieniu:

### Administrator:
- **Email:** `admin@carhub.com`
- **Hasło:** `Admin123!`
- **Uprawnienia:** Pełny dostęp do systemu + panel administracyjny

### Zwykły użytkownik:
- **Email:** `user@carhub.com`
- **Hasło:** `User123!`
- **Uprawnienia:** Zarządzanie własnymi ogłoszeniami

Konto użytkownika zawiera również 6 przykładowych ogłoszeń pojazdów ze zdjęciami (Ferrari F40, Ford Mustang, BMW M3, Tesla Model S, Porsche 911, Mercedes AMG GT) - zdjęcia pobierane z Pixabay.

---

## 📊 Model danych

### VehicleListing (Ogłoszenie pojazdu)
```csharp
- Id                 - Unikalny identyfikator
- Brand              - Marka (np. BMW, Ford)
- Model              - Model (np. M3, Mustang)
- Price              - Cena w PLN
- Year               - Rok produkcji
- BodyType           - Typ nadwozia (Sedan, SUV, Coupe, etc.)
- EngineCapacity     - Pojemność silnika (opcjonalnie)
- FuelType           - Rodzaj paliwa (Benzyna, Diesel, Elektryczny, etc.)
- Description        - Opis (opcjonalnie)
- ImageUrl           - URL zdjęcia pojazdu (opcjonalnie)
- Status             - Status (Active, Sold, Archived)
- CreatedAt          - Data utworzenia
- OwnerId            - ID właściciela (klucz obcy)
- Owner              - Nawigacja do ApplicationUser
```

### ApplicationUser (Użytkownik)
```csharp
- Id                 - Unikalny identyfikator (dziedziczone z Identity)
- Email              - Adres email (login)
- FirstName          - Imię
- LastName           - Nazwisko
- Address            - Adres
- Listings           - Kolekcja ogłoszeń użytkownika
```

---

## 🔐 Autoryzacja i role

System wykorzystuje **ASP.NET Core Identity** z dwiema rolami:

1. **User** - Zwykły użytkownik
   - Może dodawać, edytować i usuwać swoje ogłoszenia
   - Może przeglądać publiczne ogłoszenia innych użytkowników
   - Nie ma dostępu do panelu administracyjnego

2. **Admin** - Administrator
   - Wszystkie uprawnienia użytkownika
   - Może usuwać dowolne ogłoszenia
   - Może zmieniać status ogłoszeń
   - Dostęp do panelu administracyjnego ze statystykami

---

## 🗄 Baza danych

Aplikacja używa **SQLite** - lekka, plikowa baza danych idealna do projektów studenckich.

- Plik bazy: `carhub.db` (tworzy się automatycznie przy pierwszym uruchomieniu)
- Schema tworzona automatycznie przez Entity Framework (metoda `EnsureCreated()`)
- Seed data (dane początkowe) dodawane w `Program.cs`

---

## 📖 Komentarze edukacyjne

Cały kod zawiera szczegółowe komentarze edukacyjne wyjaśniające:
- **Co robi dany fragment kodu**
- **Jak działa logika**
- **Dlaczego zastosowano dane rozwiązanie**
- **Jak działa Entity Framework i relacje**
- **Jak działa ASP.NET Core Identity**

Komentarze napisane są w sposób zrozumiały dla początkujących programistów C#/.NET.

---

## 🎯 Wzorce i koncepcje

### Wzorzec MVC (Model-View-Controller)
- **Model** - Klasy reprezentujące dane (VehicleListing, ApplicationUser)
- **View** - Widoki Razor (.cshtml) - warstwa prezentacji
- **Controller** - Logika biznesowa i obsługa żądań HTTP

### Dependency Injection (DI)
Wszystkie serwisy (DbContext, UserManager, SignInManager) są wstrzykiwane przez konstruktor.

### Repository Pattern
Entity Framework DbContext działa jako repository dla modeli.

### Code-First Approach
Modele w C# → Entity Framework → Schema bazy danych

---

## 📝 Przykładowe scenariusze użycia

### 1. Dodanie nowego ogłoszenia
1. Zaloguj się jako użytkownik
2. Kliknij "➕ Dodaj ogłoszenie"
3. Wypełnij formularz (marka, model, rok, cena, etc.)
4. Kliknij "Dodaj ogłoszenie"
5. Ogłoszenie pojawi się na liście "🚙 Moje ogłoszenia"

### 2. Wyszukiwanie ogłoszeń
1. Przejdź do "📋 Wszystkie ogłoszenia"
2. Wpisz markę lub model w pole wyszukiwania
3. Kliknij "🔍 Szukaj"
4. Wyświetlą się tylko ogłoszenia spełniające kryteria

### 3. Przeglądanie statystyk (Admin)
1. Zaloguj się jako admin
2. Kliknij "📊 Panel Admina"
3. Zobacz statystyki:
   - Liczba użytkowników i ogłoszeń
   - Statystyki według statusu
   - Najpopularniejsze marki
   - Statystyki cenowe

---

## 🐛 Rozwiązywanie problemów

### Problem: Aplikacja nie startuje (port zajęty)
```bash
# Rozwiązanie: Uruchom na innym porcie
dotnet run --urls="http://localhost:5500"
```

### Problem: Błąd bazy danych
```bash
# Rozwiązanie: Usuń bazę i uruchom ponownie
rm carhub.db
dotnet run
```

### Problem: Nie mogę się zalogować
- Upewnij się, że używasz poprawnego email i hasła
- Admin: `admin@carhub.com` / `Admin123!`
- User: `user@carhub.com` / `User123!`

---

## 🖼️ Zdjęcia w ogłoszeniach

Aplikacja obsługuje zdjęcia pojazdów w **dwóch formatach**:

### 1. Upload lokalny (Zalecane)
- **Formaty:** JPG, JPEG, PNG, GIF, WEBP
- **Lokalizacja:** Zdjęcia zapisywane w `wwwroot/images/vehicles/`
- **Unikalne nazwy:** Automatyczne generowanie nazw z GUID
- **Bezpieczeństwo:** Walidacja rozszerzeń plików
- **Zarządzanie:** Automatyczne usuwanie starego zdjęcia przy edycji

### 2. URL zewnętrzny
- **Elastyczność:** Możliwość podania linku do zdjęcia z internetu
- **Kompatybilność:** Działa z dowolnym publicznym URLem obrazu

### Wyświetlanie
- Miniatury (200px) na liście ogłoszeń w widoku kafelkowym
- Małe miniatury (60x60px) w tabeli "Moje ogłoszenia"
- Duże zdjęcie (400px) w widoku szczegółów ogłoszenia
- Podgląd obecnego zdjęcia podczas edycji
- Ikona zastępcza 🚗 gdy brak zdjęcia

### Przykładowe dane
Wszystkie 6 przykładowych ogłoszeń zawiera zdjęcia z Pixabay (darmowe, wysokiej jakości)

## 📚 Dalszy rozwój

Pomysły na rozszerzenie aplikacji:
- Upload zdjęć pojazdów (lokalnie do wwwroot lub do cloud storage)
- Galeria wielu zdjęć dla jednego ogłoszenia
- System komentarzy/pytań do ogłoszeń
- Filtrowanie po cenie, roku, typie paliwa
- Oznaczanie ogłoszeń jako "ulubione"
- System powiadomień email
- Eksport statystyk do PDF/Excel
- API REST dla aplikacji mobilnej

---

## 👨‍🎓 Dla studentów - Kluczowe koncepty do zrozumienia

1. **MVC Pattern** - Separation of Concerns
2. **Entity Framework** - ORM i relacje między tabelami
3. **CRUD Operations** - Create, Read, Update, Delete
4. **ASP.NET Identity** - Autoryzacja i uwierzytelnianie
5. **Dependency Injection** - Zarządzanie zależnościami
6. **Razor Views** - Dynamiczne generowanie HTML
7. **Data Annotations** - Walidacja danych
8. **LINQ** - Zapytania do bazy danych

---

## 📄 Licencja

Projekt studencki - bez licencji komercyjnej.

---

## 📄 Autor

Projekt CarHub - Portal Ogłoszeń Motoryzacyjnych 2025

---

**Miłego korzystania z CarHub! 🚀**
