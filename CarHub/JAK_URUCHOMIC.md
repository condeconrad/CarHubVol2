# 🚀 JAK URUCHOMIĆ CarHub w VS CODE

## ⚠️ WAŻNE - LOKALIZACJA PROJEKTU
Twój projekt znajduje się w:
```
/Users/konrad/Projects/CarHub/CarHub/
```

## 📂 KROK 1: Otwórz właściwy folder w VS Code

### Jeśli eksplorator jest pusty:
1. W VS Code kliknij: **File → Open Folder...**
2. Przejdź do: `/Users/konrad/Projects/CarHub/CarHub`
3. Kliknij: **Open**

### Lub użyj skrótu w Finderze:
1. Otwórz Finder
2. Naciśnij: **Cmd + Shift + G**
3. Wklej: `/Users/konrad/Projects/CarHub/CarHub`
4. Naciśnij Enter
5. Przeciągnij folder na ikonę VS Code

---

## 🎮 KROK 2: Uruchom aplikację w VS Code

### METODA 1: Przycisk F5 (NAJSZYBSZA)
1. Naciśnij klawisz **F5**
2. Jeśli pojawi się wybór, wybierz: **C# (.NET Core)**
3. Aplikacja się zbuduje i uruchomi
4. Przeglądarka otworzy się automatycznie!

### METODA 2: Przez menu Debug
1. Kliknij w lewy panel: **Run and Debug** (ikona trójkąta z robaczkiem)
2. Kliknij zielony przycisk: **▶ Uruchom CarHub**
3. Aplikacja się uruchomi

### METODA 3: Terminal w VS Code
1. W VS Code naciśnij: **Ctrl + `** (otworzy terminal)
2. Wpisz:
   ```bash
   dotnet run
   ```
3. Poczekaj na komunikat z adresem
4. Otwórz przeglądarkę na podanym adresie

---

## 🔐 DANE LOGOWANIA

### Administrator (pełne uprawnienia + statystyki):
- **Email:** `admin@carhub.com`
- **Hasło:** `Admin123!`

### Zwykły użytkownik:
- **Email:** `user@carhub.com`
- **Hasło:** `User123!`

---

## ✅ CO MOŻESZ ZOBACZYĆ?

Po uruchomieniu aplikacja zawiera:
- ✅ 2 użytkowników testowych (admin i user)
- ✅ 6 przykładowych ogłoszeń pojazdów:
  - Ferrari F40
  - Ford Mustang
  - BMW M3
  - Tesla Model S
  - Porsche 911
  - Mercedes AMG GT

---

## 🎯 FUNKCJE DO PRZETESTOWANIA

### Dla wszystkich:
- 📋 Przeglądanie wszystkich ogłoszeń
- 🔍 Wyszukiwanie po marce i modelu
- 👁️ Szczegóły ogłoszenia

### Po zalogowaniu:
- ➕ Dodawanie własnych ogłoszeń
- ✏️ Edycja swoich ogłoszeń
- 🗑️ Usuwanie swoich ogłoszeń

### Tylko Admin:
- 📊 Panel ze statystykami (liczba użytkowników, ogłoszeń, średnia cena, top marki)
- 🔧 Zarządzanie wszystkimi ogłoszeniami
- 🗑️ Usuwanie dowolnych ogłoszeń

---

## 🛑 JAK ZATRZYMAĆ?

### W VS Code:
- Naciśnij czerwony kwadrat **■** w górnym pasku (Stop)
- Lub naciśnij **Shift + F5**

### W Terminalu:
- Naciśnij **Ctrl + C**

---

## 🆘 PROBLEMY?

### Port zajęty?
W terminalu VS Code wpisz:
```bash
dotnet run --urls="http://localhost:5500"
```

### Chcesz zacząć od nowa (nowa baza)?
```bash
rm carhub.db
dotnet run
```

### Eksplorator dalej pusty?
Sprawdź czy w dolnym lewym rogu VS Code widzisz: "CarHub"
- Jeśli NIE - zamknij folder i otwórz ponownie (Krok 1)
- Jeśli TAK - kliknij na trójkąt obok folderów aby je rozwinąć

---

## 📖 WIĘCEJ INFORMACJI

Zobacz pliki w głównym folderze projektu:
- `README.md` - Pełna dokumentacja
- `QUICK_START.md` - Szybki start

---

**Gotowe! Aplikacja CarHub jest w pełni funkcjonalna! 🚗**
