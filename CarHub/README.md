# CarHub - Portal Ogłoszeń Samochodowych

Aplikacja webowa do zarządzania ogłoszeniami sprzedaży samochodów, stworzona w ASP.NET Core 8.0 z wykorzystaniem Entity Framework Core i SQLite.

## Funkcjonalności

- **Rejestracja i logowanie użytkowników** z wykorzystaniem ASP.NET Identity
- **Zarządzanie ogłoszeniami** - dodawanie, edycja, usuwanie i przeglądanie ogłoszeń
- **Wyszukiwanie** po marce i modelu pojazdu
- **Panel administratora** ze szczegółowymi statystykami
- **Wsparcie dla zdjęć** - każde ogłoszenie może zawierać zdjęcie pojazdu
- **System ról** - Admin i User z różnymi uprawnieniami
- **Responsywny interfejs** z wykorzystaniem Bootstrap 5

## Wymagania systemowe

- **.NET 8.0 SDK** lub nowszy
- Dowolny edytor kodu (Visual Studio Code, Visual Studio 2022, Rider)
- Przeglądarka internetowa

## Instalacja i uruchomienie

### 1. Sklonuj repozytorium

```bash
git clone <URL_TWOJEGO_REPOZYTORIUM>
cd CarHub
```

### 2. Zainstaluj zależności

Zależności zostaną automatycznie pobrane podczas pierwszej kompilacji, ale możesz je przywrócić ręcznie:

```bash
dotnet restore
```

### 3. Uruchom aplikację

```bash
dotnet run
```

Aplikacja będzie dostępna pod adresem:
- **HTTP:** http://localhost:5000
- **HTTPS:** https://localhost:5001

### 4. Pierwsze uruchomienie

Przy pierwszym uruchomieniu aplikacja automatycznie:
- Utworzy bazę danych SQLite (`carhub.db`)
- Utworzy role: Admin i User
- Utworzy domyślne konta testowe
- Doda przykładowe ogłoszenia ze zdjęciami

## Konta testowe

Po pierwszym uruchomieniu dostępne są następujące konta:

### Administrator
- **Email:** `admin@carhub.com`
- **Hasło:** `Admin123!`
- **Uprawnienia:** Pełny dostęp, panel administratora, zarządzanie wszystkimi ogłoszeniami

### Zwykły użytkownik
- **Email:** `user@carhub.com`
- **Hasło:** `User123!`
- **Uprawnienia:** Dodawanie i zarządzanie własnymi ogłoszeniami

## Struktura projektu

```
CarHub/
├── Controllers/          # Kontrolery MVC
│   ├── AccountController.cs
│   ├── HomeController.cs
│   └── ListingsController.cs
├── Models/              # Modele danych
│   ├── ApplicationUser.cs
│   ├── VehicleListing.cs
│   └── ViewModels/
├── Views/               # Widoki Razor
│   ├── Account/
│   ├── Home/
│   ├── Listings/
│   └── Shared/
├── Data/                # Kontekst bazy danych
│   └── ApplicationDbContext.cs
├── wwwroot/             # Pliki statyczne (CSS, JS, obrazy)
├── Program.cs           # Punkt wejścia aplikacji
└── appsettings.json     # Konfiguracja
```

## Technologie

- **Framework:** ASP.NET Core 8.0 MVC
- **ORM:** Entity Framework Core 8.0
- **Baza danych:** SQLite
- **Uwierzytelnianie:** ASP.NET Core Identity
- **Frontend:** Bootstrap 5, Razor Pages
- **Walidacja:** Data Annotations, jQuery Validation

## Główne funkcje aplikacji

### Dla wszystkich użytkowników
- Przeglądanie aktywnych ogłoszeń
- Wyszukiwanie po marce i modelu
- Wyświetlanie szczegółów ogłoszenia
- Rejestracja nowego konta

### Dla zalogowanych użytkowników
- Dodawanie własnych ogłoszeń
- Edycja i usuwanie własnych ogłoszeń
- Zarządzanie swoim profilem
- Podgląd listy własnych ogłoszeń

### Dla administratora
- Wszystkie funkcje użytkownika
- Panel administracyjny ze statystykami:
  - Liczba użytkowników i ogłoszeń
  - Statystyki według statusu ogłoszeń
  - Najpopularniejsze marki
  - Analiza cen (średnia, mediana, min, max)
- Zarządzanie wszystkimi ogłoszeniami
- Zmiana statusu ogłoszeń (Aktywne/Sprzedane/Zarchiwizowane)

## Model danych - VehicleListing

Każde ogłoszenie zawiera:
- **Podstawowe:** Marka, Model, Rok produkcji, Cena
- **Specyfikacja:** Typ nadwozia, Rodzaj paliwa, Pojemność silnika
- **Dodatkowe:** Opis, Zdjęcie (URL), Status
- **Systemowe:** Data utworzenia, Właściciel

## Zdjęcia w ogłoszeniach

Aplikacja obsługuje zdjęcia poprzez URLe:
- Użytkownik może dodać URL do zewnętrznego zdjęcia
- Przykładowe ogłoszenia używają zdjęć z Unsplash
- Jeśli zdjęcie nie jest dostępne, wyświetla się domyślna ikona
- Miniatury na liście, duże zdjęcie w szczegółach

## Rozwój projektu

### Dodawanie migracji (jeśli zmienisz model)

```bash
dotnet ef migrations add NazwaMigracji
dotnet ef database update
```

### Restart bazy danych

Jeśli chcesz zresetować bazę do stanu początkowego:

```bash
# Usuń bazę danych
rm carhub.db carhub.db-shm carhub.db-wal

# Uruchom aplikację ponownie
dotnet run
```

## Rozwiązywanie problemów

### Błąd: "Unable to find package Microsoft.AspNetCore..."
```bash
dotnet restore
dotnet clean
dotnet build
```

### Błąd: "Database is locked"
Zamknij wszystkie instancje aplikacji i usuń pliki `*.db-shm` i `*.db-wal`.

### Błąd przy sortowaniu w panelu admina
Problem został naprawiony - SQLite nie obsługiwał sortowania po typu `decimal`. Kod teraz pobiera dane do pamięci przed sortowaniem.

## Licencja

Projekt edukacyjny.

## Autor

Konrad - Projekt CarHub 2025

---

## Szybki start

```bash
# 1. Sklonuj repo
git clone <URL>

# 2. Przejdź do katalogu
cd CarHub

# 3. Uruchom aplikację
dotnet run

# 4. Otwórz przeglądarkę
# http://localhost:5000

# 5. Zaloguj się
# admin@carhub.com / Admin123!
```

Gotowe! Aplikacja działa z przykładowymi danymi i zdjęciami samochodów.
