# 🚀 CarHub - Szybki Start

## Uruchomienie aplikacji (3 kroki):

### 1. Przejdź do folderu projektu
```bash
cd /Users/konrad/Projects/CarHub/CarHub
```

### 2. Uruchom aplikację
```bash
dotnet run
```

### 3. Otwórz przeglądarkę
Adres wyświetli się w terminalu, np.:
- `https://localhost:5001` lub
- `http://localhost:5000`

---

## 🔐 Dane logowania

### Admin (pełne uprawnienia + statystyki):
- **Email:** `admin@carhub.com`
- **Hasło:** `Admin123!`

### User (podstawowe uprawnienia):
- **Email:** `user@carhub.com`
- **Hasło:** `User123!`

---

## ✨ Co możesz zrobić?

✅ Przeglądać ogłoszenia samochodów ze zdjęciami
✅ Dodawać własne ogłoszenia z możliwością dodania zdjęcia (URL)
✅ Wyszukiwać po marce i modelu
✅ Edytować swoje ogłoszenia
✅ Jako admin: Zarządzać wszystkim + statystyki

---

## 📋 Główne funkcje aplikacji:

| Funkcja | Ścieżka URL | Kto ma dostęp |
|---------|-------------|---------------|
| Strona główna | `/` | Wszyscy |
| Logowanie | `/Account/Login` | Niezalogowani |
| Rejestracja | `/Account/Register` | Niezalogowani |
| Lista ogłoszeń | `/Listings/Index` | Zalogowani |
| Moje ogłoszenia | `/Listings/MyListings` | Zalogowani |
| Dodaj ogłoszenie | `/Listings/Create` | Zalogowani |
| Panel admina | `/Listings/Dashboard` | Tylko Admin |

---

## 🎯 Przykładowe scenariusze testowe:

### Scenariusz 1: Dodaj nowe ogłoszenie
1. Zaloguj się jako `user@carhub.com`
2. Kliknij "➕ Dodaj ogłoszenie"
3. Wypełnij: Marka: Audi, Model: A4, Cena: 150000, Rok: 2022
4. Zapisz - ogłoszenie pojawi się na Twojej liście

### Scenariusz 2: Wyszukaj pojazdy marki "BMW"
1. Przejdź do "📋 Wszystkie ogłoszenia"
2. W polu "Wyszukaj markę" wpisz: BMW
3. Kliknij "🔍 Szukaj"
4. Zobaczysz tylko BMW M3

### Scenariusz 3: Zobacz statystyki (Admin)
1. Zaloguj się jako `admin@carhub.com`
2. Kliknij "📊 Panel Admina"
3. Zobacz:
   - Liczba użytkowników: 2
   - Liczba ogłoszeń: 6 (lub więcej jeśli dodałeś)
   - Najpopularniejsze marki
   - Średnia i mediana cen

---

## 🛠 Rozwiązywanie problemów:

### Port zajęty?
```bash
dotnet run --urls="http://localhost:5500"
```

### Chcesz zacząć od nowa?
```bash
rm carhub.db
dotnet run
```
(Baza i dane testowe zostaną utworzone ponownie)

---

## 📖 Więcej informacji?

Zobacz pełny **README.md** w głównym folderze projektu.

---

**Gotowe! Miłego testowania CarHub! 🚗**
