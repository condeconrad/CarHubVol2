# DOKUMENTACJA PROJEKTU CARHUB
## Programowanie Zaawansowane - Materialy do prezentacji

---

# SPIS TRESCI

1. [Czesc 1: Ogolne pytania do prezentacji projektu](#czesc-1-ogolne-pytania-do-prezentacji-projektu)
2. [Czesc 2: Omowienie tematow z zajec](#czesc-2-omowienie-tematow-z-zajec)
3. [Czesc 3: Szczegolowe wyjasnienie struktury projektu](#czesc-3-szczegolowe-wyjasnienie-struktury-projektu)

---

# CZESC 1: Ogolne pytania do prezentacji projektu

## Pytanie 1: Czym jest Twoj projekt i jakie sa jego glowne funkcjonalnosci?

**Odpowiedz:**
CarHub to aplikacja webowa do zarzadzania ogloszeniami sprzedazy samochodow. Glowne funkcjonalnosci:
- Rejestracja i logowanie uzytkownikow
- Dodawanie ogloszen pojazdow ze zdjeciami
- Przegladanie i wyszukiwanie ofert
- Edycja i usuwanie wlasnych ogloszen
- Panel administracyjny ze statystykami
- System rol (zwykly uzytkownik i administrator)

---

## Pytanie 2: Jakich technologii uzyles w projekcie?

**Odpowiedz:**
- **Backend:** ASP.NET Core 8.0 (framework do budowy aplikacji webowych)
- **Baza danych:** SQLite z Entity Framework Core (ORM)
- **Autoryzacja:** ASP.NET Core Identity (gotowy system uzytkownikow)
- **Frontend:** Razor Views + Bootstrap 5 (responsywny design)
- **Walidacja:** Data Annotations + jQuery Validation

---

## Pytanie 3: Jak dziala system uzytkownikow w Twojej aplikacji?

**Odpowiedz:**
Uzywam ASP.NET Core Identity, ktory zapewnia:
- Bezpieczne hashowanie hasel (nie przechowuje hasel w czystej postaci)
- System rol - mam dwie role: "User" i "Admin"
- Administrator moze zarzadzac wszystkimi ogloszeniami i widzi dashboard ze statystykami
- Zwykly uzytkownik widzi tylko swoje ogloszenia i tylko aktywne oferty innych
- Kazde ogloszenie jest automatycznie powiazane z kontem uzytkownika ktory je utworzyl

---

## Pytanie 4: W jaki sposob zabezpieczyles aplikacje?

**Odpowiedz:**
- **Atrybut [Authorize]** - wymusza zalogowanie przed dostepem do kontrolera
- **[Authorize(Roles = "Admin")]** - ogranicza dostep tylko dla administratorow
- **[ValidateAntiForgeryToken]** - chroni przed atakami CSRF
- **Sprawdzanie wlasciciela** - przed edycja/usunieciem sprawdzam czy uzytkownik jest wlascicielem ogloszenia lub adminem
- **Hashowanie hasel** - Identity automatycznie hashuje hasla

---

## Pytanie 5: Jak zrealizowales relacje miedzy uzytkownikiem a ogloszeniami?

**Odpowiedz:**
To relacja jeden-do-wielu (One-to-Many):
- Jeden uzytkownik moze miec wiele ogloszen
- Kazde ogloszenie ma dokladnie jednego wlasciciela
- W modelu VehicleListing mam pole OwnerId (klucz obcy) oraz wlasciwosc nawigacyjna Owner
- W ApplicationUser mam kolekcje Listings
- Skonfigurowalem OnDelete(DeleteBehavior.Cascade) - usuniecie uzytkownika kasuje tez jego ogloszenia

---

## Pytanie 6: Jakie operacje ORM wykorzystujesz w projekcie?

**Odpowiedz:**
- **CRUD:** Add, Update, Remove, SaveChangesAsync
- **Filtrowanie:** .Where(v => v.Status == ListingStatus.Active)
- **Wyszukiwanie:** .Where(v => v.Brand.Contains(searchBrand))
- **Sortowanie:** .OrderByDescending(v => v.CreatedAt)
- **Grupowanie:** .GroupBy(v => v.Brand) - do statystyk marek
- **Agregacje:** .CountAsync(), .AverageAsync() - do dashboardu
- **Eager Loading:** .Include(v => v.Owner) - pobieranie powiazanych danych

---

## Pytanie 7: Jak obslugujesz upload zdjec?

**Odpowiedz:**
W metodzie Create przyjmuje parametr IFormFile imageFile:
1. Sprawdzam dozwolone rozszerzenia (.jpg, .png, .gif, .webp)
2. Generuje unikalna nazwe pliku uzywajac Guid.NewGuid()
3. Zapisuje plik do folderu wwwroot/images/vehicles/
4. Przechowuje w bazie tylko sciezke wzgledna (/images/vehicles/nazwa.jpg)

---

## Pytanie 8: Co znajduje sie w Twoim Dashboardzie administracyjnym?

**Odpowiedz:**
Panel dostepny tylko dla admina zawiera statystyki:
- Liczba wszystkich uzytkownikow
- Liczba wszystkich ogloszen (lacznie i aktywnych)
- Statystyki wedlug statusu (Active, Sold, Archived)
- Top 10 najpopularniejszych marek
- Statystyki cenowe: srednia, mediana, min, max

Wykorzystuje tu zaawansowane zapytania LINQ z grupowaniem i agregacjami.

---

# CZESC 2: Omowienie tematow z zajec

---

## 1. Pierwsza strona ASP.NET

**Czym jest:**
Pierwsza strona ASP.NET to punkt startowy aplikacji webowej - strona glowna wyswietlana uzytkownikowi po wejsciu na adres aplikacji.

**Jak odnosi sie do projektu:**
Moja strona glowna to Views/Home/Index.cshtml - wyswietla powitanie z opisem funkcji aplikacji i przyciskiem "Przegladaj ogloszenia". Kontroler HomeController.cs obsluguje te strone.

**Pytanie:** Jak zdefiniowales domyslna strone startowa aplikacji?

**Odpowiedz:** W Program.cs konfiguruje domyslna trase:
```csharp
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```
To oznacza, ze domyslnie uruchamia sie HomeController z akcja Index.

---

## 2. Mapowanie obiektowo-relacyjne: modele

**Czym jest:**
ORM (Object-Relational Mapping) pozwala reprezentowac tabele bazy danych jako klasy w kodzie. Modele to klasy C#, ktore odpowiadaja tabelom w bazie.

**Jak odnosi sie do projektu:**
Moj glowny model VehicleListing.cs reprezentuje tabele ogloszen. Pola klasy staja sie kolumnami tabeli. Entity Framework automatycznie tworzy baze danych na podstawie moich modeli.

**Pytanie:** Jak wygladaja walidatory w Twoim modelu?

**Odpowiedz:** Uzywam Data Annotations, np.:
```csharp
[Required(ErrorMessage = "Marka jest wymagana")]
[StringLength(50)]
public string Brand { get; set; }

[Range(1, 100000000, ErrorMessage = "Cena musi byc miedzy 1 a 100 000 000")]
public decimal Price { get; set; }

[Range(1900, 2026)]
public int Year { get; set; }
```

---

## 3. Mapowanie obiektowo-relacyjne: polecenia

**Czym jest:**
To operacje wykonywane na bazie danych poprzez ORM - CRUD (Create, Read, Update, Delete) oraz zaawansowane zapytania jak filtrowanie, sortowanie, grupowanie.

**Jak odnosi sie do projektu:**
W ListingsController.cs wykonuje operacje:
- _context.VehicleListings.Add(listing) - dodanie
- _context.Update(listing) - aktualizacja
- _context.VehicleListings.Remove(listing) - usuniecie
- await _context.SaveChangesAsync() - zapisanie zmian

**Pytanie:** Pokaz przyklad zlozonego zapytania LINQ w projekcie.

**Odpowiedz:** W Dashboard:
```csharp
var brandStats = await _context.VehicleListings
    .GroupBy(v => v.Brand)           // Grupuj po marce
    .Select(g => new { Brand = g.Key, Count = g.Count() })  // Policz
    .OrderByDescending(x => x.Count) // Sortuj malejaco
    .Take(10)                        // Wez top 10
    .ToListAsync();
```

---

## 4. Wiazanie modeli z uzytkownikami

**Czym jest:**
To mechanizm laczenia danych (np. ogloszen) z kontem uzytkownika, ktory je utworzyl. Kazdy rekord "wie", do kogo nalezy.

**Jak odnosi sie do projektu:**
Model VehicleListing ma pole OwnerId ktore przechowuje ID wlasciciela. Przy tworzeniu ogloszenia automatycznie przypisuje ID zalogowanego uzytkownika.

**Pytanie:** Jak automatycznie przypisujesz uzytkownika do nowego ogloszenia?

**Odpowiedz:** W metodzie Create:
```csharp
var user = await _userManager.GetUserAsync(User);
listing.OwnerId = user.Id;  // Przypisanie wlasciciela
listing.CreatedAt = DateTime.UtcNow;
_context.VehicleListings.Add(listing);
```

---

## 5. Ograniczanie dostepu do podstron

**Czym jest:**
Autoryzacja - kontrolowanie kto moze wejsc na jaka strone. Mozna wymagac zalogowania lub konkretnej roli.

**Jak odnosi sie do projektu:**
Uzywam atrybutow:
- [Authorize] na calym kontrolerze - wymaga zalogowania
- [Authorize(Roles = "Admin")] na akcji Dashboard - tylko administrator

**Pytanie:** Jak zabezpieczyles Dashboard przed dostepem zwyklych uzytkownikow?

**Odpowiedz:** Uzylem atrybutu roli:
```csharp
[Authorize(Roles = "Admin")]
public async Task<IActionResult> Dashboard()
{
    // Tylko admin ma dostep
}
```
Dodatkowo w widokach ukrywam linki do dashboardu dla nie-adminow.

---

## 6. Minimal API

**Czym jest:**
Uproszczony sposob tworzenia API w ASP.NET Core - bez kontrolerow, bezposrednio definiujac endpointy w Program.cs. Idealne do malych serwisow.

**Jak odnosi sie do projektu:**
Moj projekt uzywa pelnych kontrolerow MVC, nie Minimal API. Jednak moglbym dodac Minimal API np. do prostych endpointow:
```csharp
app.MapGet("/api/listings/count", async (ApplicationDbContext db) =>
    await db.VehicleListings.CountAsync());
```

**Pytanie:** Czym rozni sie Minimal API od kontrolerow?

**Odpowiedz:** Minimal API to prostsze podejscie - definiujesz endpointy bezposrednio jako lambdy w Program.cs, bez tworzenia klas kontrolerow. Dobre do mikrouslug i prostych API. Kontrolery daja wiecej struktury i sa lepsze dla wiekszych aplikacji jak moja.

---

## 7. API z kontrolerami

**Czym jest:**
Tradycyjne podejscie do tworzenia API - uzywamy klas kontrolerow dziedziczacych po ControllerBase lub Controller, z atrybutami definiujacymi trasy.

**Jak odnosi sie do projektu:**
Moje kontrolery to pelne kontrolery MVC zwracajace widoki. Gdybym chcial dodac REST API, utworzylbym kontroler z [ApiController]:
```csharp
[ApiController]
[Route("api/[controller]")]
public class ListingsApiController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<VehicleListing>>> GetListings() { }
}
```

**Pytanie:** Jaka jest roznica miedzy ControllerBase a Controller?

**Odpowiedz:** Controller dziedziczy po ControllerBase i dodaje obsluge widokow (metoda View()). Do API uzywamy ControllerBase, do MVC z widokami uzywamy Controller - tak jak w moim projekcie.

---

## 8. Autoryzacja w API

**Czym jest:**
Zabezpieczanie endpointow API przed nieautoryzowanym dostepem - przez tokeny JWT, klucze API, lub sesje.

**Jak odnosi sie do projektu:**
Uzywam autoryzacji opartej na sesjach (cookies) z ASP.NET Identity. Atrybut [Authorize] sprawdza czy uzytkownik jest zalogowany przed wykonaniem akcji.

**Pytanie:** Jak dziala autoryzacja w Twoim projekcie?

**Odpowiedz:** ASP.NET Identity tworzy cookie po zalogowaniu. Przy kazdym zadaniu middleware sprawdza cookie i ustawia User w kontrolerze. Atrybut [Authorize] weryfikuje czy User.Identity.IsAuthenticated == true.

---

## 9. HTTP

**Czym jest:**
Protokol komunikacji w sieci. Definiuje metody: GET (pobieranie), POST (tworzenie), PUT (aktualizacja), DELETE (usuwanie).

**Jak odnosi sie do projektu:**
Uzywam roznych metod HTTP:
- **GET** - wyswietlanie stron (Index, Details, formularze)
- **POST** - wysylanie formularzy (Create, Edit, Delete, Login, Register)

**Pytanie:** Dlaczego formularz usuwania uzywa POST a nie DELETE?

**Odpowiedz:** Przegladarki natywnie obsluguja tylko GET i POST w formularzach HTML. Dlatego operacje usuwania wykonuje przez POST z tokenem CSRF. REST API uzylolby prawdziwej metody DELETE, ale w MVC z formularzami stosujemy POST.

---

## 10. WebSocket

**Czym jest:**
Protokol umozliwiajacy dwukierunkowa komunikacje w czasie rzeczywistym miedzy klientem a serwerem. Uzywany do czatow, powiadomien live, gier online.

**Jak odnosi sie do projektu:**
Moj projekt nie uzywa WebSocket - uzywam tradycyjnego modelu request-response. WebSocket przydalbysie gdybym dodal np. powiadomienia o nowych ogloszeniach w czasie rzeczywistym lub czat miedzy kupujacym a sprzedajacym.

**Pytanie:** Gdzie w CarHub moglbys zastosowac WebSocket?

**Odpowiedz:** Moglbym dodac:
- Powiadomienia live o nowych ogloszeniach pasujacych do kryteriow uzytkownika
- Czat miedzy zainteresowanym kupcem a sprzedajacym
- Aktualizacja statystyk w dashboardzie admina w czasie rzeczywistym

---

## 11. Struktura repozytorium

**Czym jest:**
Sposob organizacji plikow w projekcie kontrolowanym przez system wersjonowania (np. Git). Obejmuje foldery, pliki konfiguracyjne, .gitignore.

**Jak odnosi sie do projektu:**
Moje repozytorium ma strukture:
- /CarHub/ - glowny folder projektu
- .gitignore - ignoruje bin/, obj/, pliki uzytkownika
- Oddzielne foldery dla Controllers, Models, Views, Data

**Pytanie:** Co znajduje sie w Twoim .gitignore?

**Odpowiedz:** Ignoruje:
- Foldery kompilacji (bin/, obj/)
- Pliki IDE (.vs/, *.user)
- Baze danych SQLite (*.db - lub nie, zaleznie od potrzeb)
- Pliki tymczasowe

---

## 12. Push & Pull

**Czym jest:**
Podstawowe operacje Git:
- **Push** - wysylanie lokalnych commitow do zdalnego repozytorium
- **Pull** - pobieranie zmian ze zdalnego repozytorium

**Jak odnosi sie do projektu:**
Pracujac nad CarHub uzywam:
- git add . + git commit -m "opis" - zapisanie zmian lokalnie
- git push origin main - wyslanie na GitHub/GitLab
- git pull origin main - pobranie zmian (np. od wspolpracownika)

**Pytanie:** Jaka jest roznica miedzy git pull a git fetch?

**Odpowiedz:** git fetch pobiera zmiany ale nie scala ich z lokalna galezia. git pull to polaczenie fetch + merge - pobiera i od razu scala. Pull jest wygodniejszy na co dzien.

---

## 13. Wzorzec Model-View-Controller (MVC)

**Czym jest:**
Wzorzec architektoniczny dzielacy aplikacje na trzy warstwy:
- **Model** - dane i logika biznesowa
- **View** - interfejs uzytkownika (widoki)
- **Controller** - obsluga zadan, laczy Model z View

**Jak odnosi sie do projektu:**
CarHub w pelni implementuje MVC:
- **Models/** - VehicleListing, ApplicationUser, ViewModels
- **Views/** - pliki .cshtml (Razor)
- **Controllers/** - HomeController, AccountController, ListingsController

**Pytanie:** Opisz przeplyw zadania w Twoim projekcie MVC.

**Odpowiedz:**
1. Uzytkownik wchodzi na /Listings/Details/5
2. Router kieruje do ListingsController, akcja Details, parametr id=5
3. Controller pobiera ogloszenie z bazy przez Model
4. Controller przekazuje dane do View
5. View renderuje HTML i zwraca uzytkownikowi

---

## 14. Wzorzec Model-View-ViewModel (MVVM)

**Czym jest:**
Wzorzec popularny w aplikacjach desktopowych (WPF) i mobilnych. ViewModel posredniczy miedzy View a Model, obsluguje binding danych i komendy.

**Jak odnosi sie do projektu:**
Nie uzywam pelnego MVVM, ale mam ViewModels (LoginViewModel.cs, RegisterViewModel.cs) - uproszczone modele tylko dla widokow formularzy. To czesciowe zastosowanie koncepcji ViewModel.

**Pytanie:** Czym rozni sie ViewModel w MVC od MVVM?

**Odpowiedz:** W MVC ViewModel to prosty obiekt do przekazania danych do widoku. W MVVM ViewModel jest bardziej rozbudowany - zawiera logike prezentacji, komendy, implementuje INotifyPropertyChanged dla dwukierunkowego bindingu.

---

## 15. Wzorzec Model-View-Template (MVT)

**Czym jest:**
Wzorzec uzywany w Django (Python). Podobny do MVC, ale View odpowiada za logike (jak Controller w MVC), a Template to szablon HTML.

**Jak odnosi sie do projektu:**
CarHub uzywa MVC, nie MVT. Jednak koncepcyjnie:
- Moje Views (Razor) sa jak Templates w Django
- Moje Controllers sa jak Views w Django
- Models dzialaja tak samo

**Pytanie:** Jaka jest glowna roznica miedzy MVC a MVT?

**Odpowiedz:** Glownie terminologia. W MVC Controller obsluguje logike, View wyswietla. W MVT View obsluguje logike, Template wyswietla. Model w obu wzorcach pelni te sama funkcje.

---

## 16. Wzorzec Model-View-Update (MVU)

**Czym jest:**
Wzorzec z programowania funkcyjnego (Elm, F#). Stan aplikacji jest niemutowalny, Update produkuje nowy stan na podstawie wiadomosci, View renderuje stan.

**Jak odnosi sie do projektu:**
Nie uzywam MVU - to wzorzec dla aplikacji SPA z funkcyjnym podejsciem. Moj projekt to tradycyjne MVC z pelnym odswiezaniem strony.

**Pytanie:** Gdzie MVU mialby przewage nad MVC?

**Odpowiedz:** MVU sprawdza sie w Single Page Applications gdzie stan jest centralnie zarzadzany, zmiany sa przewidywalne i latwe do debugowania. MVC lepiej pasuje do tradycyjnych aplikacji serwerowych jak CarHub.

---

## 17. Wzorzec Fabryka abstrakcyjna (Abstract Factory)

**Czym jest:**
Wzorzec kreacyjny - dostarcza interfejs do tworzenia rodzin powiazanych obiektow bez okreslania ich konkretnych klas.

**Jak odnosi sie do projektu:**
Nie implementuje bezposrednio, ale ASP.NET Core intensywnie uzywa fabryk wewnetrznie. Np. ILoggerFactory tworzy loggery. Moglbym uzyc do tworzenia roznych typow powiadomien:
```csharp
interface INotificationFactory {
    IEmailSender CreateEmailSender();
    ISmsSender CreateSmsSender();
}
```

**Pytanie:** Gdzie w ASP.NET Core widzisz zastosowanie fabryk?

**Odpowiedz:** ILoggerFactory - tworzy instancje loggerow. IServiceScopeFactory - tworzy zakresy DI. Framework uzywa fabryk do tworzenia kontrolerow, middleware i innych komponentow.

---

## 18. Wzorzec Budowniczy (Builder)

**Czym jest:**
Wzorzec kreacyjny - pozwala tworzyc zlozone obiekty krok po kroku. Oddziela konstrukcje od reprezentacji.

**Jak odnosi sie do projektu:**
ASP.NET Core uzywa Buildera w Program.cs:
```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(...);
var app = builder.Build();  // Zbuduj aplikacje
```

**Pytanie:** Wskaz uzycie wzorca Builder w swoim Program.cs.

**Odpowiedz:** WebApplication.CreateBuilder() zwraca obiekt builder, do ktorego dodaje serwisy metodami Add...(). Na koncu builder.Build() tworzy skonfigurowana aplikacje. To klasyczny Builder - krok po kroku konfiguruje, a na koncu buduje.

---

## 19. Wzorzec Dekorator (Decorator)

**Czym jest:**
Wzorzec strukturalny - pozwala dynamicznie dodawac nowe zachowania do obiektow przez "owijanie" ich w klasy dekorujace.

**Jak odnosi sie do projektu:**
Middleware w ASP.NET Core dziala jak dekorator - kazdy middleware "owija" nastepny, dodajac funkcjonalnosc:
```csharp
app.UseHttpsRedirection();  // Dekorator 1
app.UseStaticFiles();        // Dekorator 2
app.UseAuthentication();     // Dekorator 3
app.UseAuthorization();      // Dekorator 4
```

**Pytanie:** Jak middleware realizuje wzorzec Dekorator?

**Odpowiedz:** Kazdy middleware przyjmuje zadanie, moze je zmodyfikowac, wywoluje nastepny middleware (lub nie), i moze zmodyfikowac odpowiedz. To jak lancuch dekoratorow - kazdy dodaje swoja funkcjonalnosc (logowanie, autoryzacje, obsluge bledow) do podstawowego pipeline'u.

---

## 20. Wzorzec Kompozyt (Composite)

**Czym jest:**
Wzorzec strukturalny - pozwala traktowac pojedyncze obiekty i grupy obiektow jednakowo. Tworzy struktury drzewiaste.

**Jak odnosi sie do projektu:**
Razor Views uzywaja kompozytu - Layout zawiera sekcje, sekcje zawieraja partial views, partial views moga zawierac kolejne komponenty:
```
_Layout.cshtml
  -> @RenderBody()
        -> Index.cshtml
              -> _ListingCard.cshtml (partial)
```

**Pytanie:** Gdzie widzisz strukture kompozytowa w widokach Razor?

**Odpowiedz:** Uklad strony (_Layout.cshtml) to kontener zawierajacy naglowek, stopke i miejsce na tresc (@RenderBody()). Kazdy widok moze zawierac partial views (@Html.Partial()). To drzewiasta struktura gdzie pojedynczy komponent i grupa komponentow sa traktowane jednakowo.

---

## 21. Wzorzec Polecenie (Command)

**Czym jest:**
Wzorzec behawioralny - enkapsuluje zadanie jako obiekt, pozwalajac parametryzowac, kolejkowac i logowac operacje.

**Jak odnosi sie do projektu:**
Kazda akcja w kontrolerze to w pewnym sensie polecenie:
- Create - polecenie utworzenia ogloszenia
- Delete - polecenie usuniecia
- Edit - polecenie edycji

Formalnie moglbym zaimplementowac:
```csharp
public class CreateListingCommand {
    public VehicleListing Listing { get; set; }
    public string UserId { get; set; }
}
```

**Pytanie:** Jak wzorzec Command moglby ulepszyc Twoj projekt?

**Odpowiedz:** Moglbym wydzielic operacje do osobnych klas Command, co ulatwiloby:
- Logowanie wszystkich operacji
- Implementacje Undo (cofanie operacji)
- Kolejkowanie operacji do pozniejszego wykonania
- Testowanie jednostkowe logiki biznesowej oddzielnie od kontrolerow

---

# CZESC 3: Szczegolowe wyjasnienie struktury projektu

---

## 3.1 KONCEPCJA PROJEKTU - Czym jest CarHub?

### Ogolna idea

**CarHub** to internetowy serwis ogloszeniowy do sprzedazy samochodow - cos w rodzaju uproszczonego OtoMoto lub Allegro Motoryzacja. Aplikacja pozwala uzytkownikom na:

1. **Przegladanie ofert** - kazdy moze zobaczyc dostepne samochody na sprzedaz
2. **Dodawanie wlasnych ogloszen** - zalogowani uzytkownicy moga wystawic swoj samochod
3. **Zarzadzanie ogloszeniami** - edycja, zmiana statusu (sprzedane, archiwum), usuwanie
4. **Wyszukiwanie** - filtrowanie po marce i modelu
5. **Administracje** - admin widzi statystyki i zarzadza wszystkimi ogloszeniami

### Jak to dziala - przeplyw uzytkownika

```
NIEZALOGOWANY UZYTKOWNIK
         |
         v
    Strona glowna (Home/Index)
    "Witaj w CarHub!"
         |
         +--> Rejestracja --> Nowe konto z rola "User"
         |                         |
         +--> Logowanie <----------+
                  |
                  v
         ZALOGOWANY UZYTKOWNIK
                  |
    +-------------+-------------+
    v             v             v
Przegladaj    Moje          Dodaj nowe
wszystkie   ogloszenia      ogloszenie
   |             |              |
   |             v              v
   |     Edytuj/Usun      Formularz z
   |     swoje oferty     uploadem zdjec
   |
   v
Szczegoly oferty
(dane kontaktowe sprzedawcy)
```

### Kto moze co robic?

| Akcja | Gosc | User | Admin |
|-------|------|------|-------|
| Strona glowna | TAK | TAK | TAK |
| Lista ogloszen | NIE | TAK (tylko aktywne) | TAK (wszystkie) |
| Szczegoly ogloszenia | NIE | TAK | TAK |
| Dodawanie ogloszen | NIE | TAK | TAK |
| Edycja swoich ogloszen | NIE | TAK | TAK |
| Edycja cudzych ogloszen | NIE | NIE | TAK |
| Usuwanie swoich | NIE | TAK | TAK |
| Usuwanie cudzych | NIE | NIE | TAK |
| Dashboard ze statystykami | NIE | NIE | TAK |
| Zmiana statusu ogloszenia | NIE | NIE | TAK |

### Dane testowe

Aplikacja przy pierwszym uruchomieniu tworzy:
- **Konto admina:** admin@carhub.com / Admin123!
- **Konto uzytkownika:** user@carhub.com / User123!
- **6 przykladowych ogloszen** (Ferrari, Ford Mustang, BMW, Tesla, Porsche, Mercedes)

---

## 3.2 ARCHITEKTURA - Jak to wszystko ze soba wspolpracuje?

### Wzorzec MVC w praktyce

Projekt uzywa wzorca **Model-View-Controller**, ktory dzieli aplikacje na trzy niezalezne warstwy:

```
+---------------------------------------------------------------+
|                         UZYTKOWNIK                            |
|                    (przegladarka www)                         |
+---------------------------------------------------------------+
                              |
                              | HTTP Request
                              | np. GET /Listings/Details/5
                              v
+---------------------------------------------------------------+
|                      ROUTING (Program.cs)                     |
|         Analizuje URL i kieruje do odpowiedniego kontrolera   |
|         /Listings/Details/5 -> ListingsController.Details(5)  |
+---------------------------------------------------------------+
                              |
                              v
+---------------------------------------------------------------+
|                     CONTROLLER                                |
|                  (ListingsController.cs)                      |
|                                                               |
|  1. Odbiera zadanie HTTP                                      |
|  2. Sprawdza autoryzacje (czy user ma dostep?)                |
|  3. Pobiera/zapisuje dane przez DbContext                     |
|  4. Wybiera odpowiedni View i przekazuje mu dane              |
+---------------------------------------------------------------+
                    |                   |
          Pobiera dane           Przekazuje dane
                    |                   |
                    v                   v
+---------------------------+  +------------------------------------+
|         MODEL             |  |              VIEW                  |
|   (VehicleListing.cs)     |  |         (Details.cshtml)           |
|                           |  |                                    |
|  - Struktura danych       |  |  - Szablon HTML                    |
|  - Walidacja              |  |  - Wyswietla dane z Modelu         |
|  - Relacje                |  |  - Uzywa Razor (@Model.Brand)      |
+---------------------------+  +------------------------------------+
                    |                   |
                    |                   |
                    v                   v
+---------------------------+  +------------------------------------+
|    BAZA DANYCH            |  |         HTTP Response              |
|     (carhub.db)           |  |     (gotowa strona HTML)           |
|                           |  |                                    |
|  Entity Framework         |  |  Wysylana do przegladarki          |
|  tlumaczy C# na SQL       |  |  uzytkownika                       |
+---------------------------+  +------------------------------------+
```

### Przeplyw danych - konkretny przyklad

**Scenariusz:** Uzytkownik chce zobaczyc szczegoly ogloszenia o ID=5

1. **Przegladarka** wysyla zadanie: GET /Listings/Details/5

2. **Routing** w Program.cs rozpoznaje wzorzec {controller}/{action}/{id}:
   - controller = "Listings" -> ListingsController
   - action = "Details" -> metoda Details()
   - id = 5 -> parametr metody

3. **ListingsController.Details(5)** wykonuje sie:
```csharp
public async Task<IActionResult> Details(int? id)
{
    // Pobierz ogloszenie z bazy wraz z danymi wlasciciela
    var listing = await _context.VehicleListings
        .Include(v => v.Owner)  // Dolacz dane wlasciciela
        .FirstOrDefaultAsync(v => v.Id == id);

    // Przekaz do widoku
    return View(listing);
}
```

4. **Entity Framework** tlumaczy na SQL:
```sql
SELECT * FROM VehicleListings v
LEFT JOIN AspNetUsers u ON v.OwnerId = u.Id
WHERE v.Id = 5
```

5. **View (Details.cshtml)** otrzymuje obiekt VehicleListing i renderuje HTML:
```html
<h1>@Model.Brand @Model.Model</h1>
<p>Cena: @Model.Price zl</p>
<p>Sprzedajacy: @Model.Owner.FirstName @Model.Owner.LastName</p>
```

6. **Gotowy HTML** wraca do przegladarki uzytkownika

---

## 3.3 STRUKTURA FOLDEROW - Co gdzie sie znajduje?

### Kompletny diagram struktury projektu z opisami

```
CarHubFinal/
|
+-- CarHub.sln                    <-- PLIK SOLUTION (ROZWIAZANIA)
|   |
|   |   Co to jest?
|   |   Plik Solution (.sln) to kontener dla jednego lub wielu projektow.
|   |   Otwierasz ten plik w Visual Studio, aby pracowac nad projektem.
|   |   Zawiera informacje o:
|   |   - Jakie projekty naleza do solution (tu: CarHub.csproj)
|   |   - Konfiguracje budowania (Debug/Release)
|   |   - Ustawienia IDE
|   |
|   |   Zawartosc:
|   |   - Format Version 12.00 - wersja formatu pliku
|   |   - Visual Studio Version 17 - wersja VS ktora utworzyla plik
|   |   - Project(...) - referencja do projektu CarHub
|   |   - GlobalSection - globalne ustawienia (Debug|Any CPU, Release|Any CPU)
|
+-- CarHub/                       <-- GLOWNY FOLDER PROJEKTU
    |
    +-- CarHub.csproj             <-- PLIK PROJEKTU
    |   |
    |   |   Co to jest?
    |   |   Plik projektu (.csproj) definiuje jak skompilowac aplikacje.
    |   |   Zawiera:
    |   |   - TargetFramework: net8.0 (wersja .NET)
    |   |   - Nullable: enable (wlaczona obsluga nullowalnych typow)
    |   |   - ImplicitUsings: enable (automatyczne using)
    |   |   - PackageReference - pakiety NuGet (zewnetrzne biblioteki):
    |   |     * Microsoft.AspNetCore.Identity.EntityFrameworkCore - system uzytkownikow
    |   |     * Microsoft.EntityFrameworkCore.Sqlite - baza danych SQLite
    |   |     * Microsoft.EntityFrameworkCore.Tools - narzedzia EF (migracje)
    |
    +-- Program.cs                <-- PUNKT STARTOWY APLIKACJI
    |   |
    |   |   Co to jest?
    |   |   Glowny plik uruchomieniowy - tu zaczyna sie wykonywanie programu.
    |   |   Odpowiada za:
    |   |   1. Tworzenie buildera aplikacji (WebApplication.CreateBuilder)
    |   |   2. Rejestracje serwisow (DI Container):
    |   |      - AddControllersWithViews() - wlacza MVC
    |   |      - AddDbContext() - konfiguruje baze danych
    |   |      - AddDefaultIdentity() - konfiguruje system uzytkownikow
    |   |   3. Konfiguracje middleware pipeline:
    |   |      - UseHttpsRedirection, UseStaticFiles
    |   |      - UseAuthentication, UseAuthorization
    |   |   4. Konfiguracje routingu (MapControllerRoute)
    |   |   5. Inicjalizacje danych testowych (role, admin, ogloszenia)
    |   |   6. Uruchomienie serwera (app.Run())
    |
    +-- appsettings.json          <-- PLIK KONFIGURACYJNY
    |   |
    |   |   Co to jest?
    |   |   Plik JSON z ustawieniami aplikacji.
    |   |   Zawiera:
    |   |   - ConnectionStrings: "Data Source=carhub.db" - sciezka do bazy
    |   |   - Logging: poziomy logowania (Information, Warning)
    |   |   - AllowedHosts: "*" - dozwolone hosty
    |   |
    |   |   Mozna miec rozne wersje dla srodowisk:
    |   |   - appsettings.Development.json (deweloperskie)
    |   |   - appsettings.Production.json (produkcyjne)
    |
    +-- carhub.db                 <-- BAZA DANYCH SQLite
    |   |
    |   |   Co to jest?
    |   |   Plik bazy danych SQLite - przechowuje wszystkie dane aplikacji.
    |   |   SQLite to lekka baza "plikowa" - cala baza to jeden plik.
    |   |   Zawiera tabele:
    |   |   - AspNetUsers - uzytkownicy
    |   |   - AspNetRoles - role (Admin, User)
    |   |   - AspNetUserRoles - przypisania uzytkownik-rola
    |   |   - VehicleListings - ogloszenia pojazdow
    |   |
    |   |   Zalety SQLite:
    |   |   - Nie wymaga instalacji serwera
    |   |   - Latwy do przenoszenia (jeden plik)
    |   |   - Idealny do malych/srednich aplikacji
    |
    +-- Controllers/              <-- KONTROLERY (logika aplikacji)
    |   |
    |   |   Co to jest?
    |   |   Kontrolery to klasy obslugujace zadania HTTP.
    |   |   Kazdy kontroler grupuje powiazane akcje (metody).
    |   |   Nazwa konwencja: [Nazwa]Controller.cs
    |   |
    |   +-- HomeController.cs
    |   |   |   Obsluguje strone glowna i strony statyczne
    |   |   |   Akcje:
    |   |   |   - Index() - strona glowna
    |   |   |   - Privacy() - polityka prywatnosci
    |   |   |   - Error() - strona bledu
    |   |
    |   +-- AccountController.cs
    |   |   |   Obsluguje konta uzytkownikow
    |   |   |   Akcje:
    |   |   |   - Login() GET/POST - logowanie
    |   |   |   - Register() GET/POST - rejestracja
    |   |   |   - Logout() - wylogowanie
    |   |
    |   +-- ListingsController.cs
    |       |   NAJWAZNIEJSZY - obsluguje ogloszenia
    |       |   Wymaga zalogowania ([Authorize])
    |       |   Akcje:
    |       |   - Index() - lista ogloszen z wyszukiwaniem
    |       |   - MyListings() - moje ogloszenia
    |       |   - Details(id) - szczegoly ogloszenia
    |       |   - Create() GET/POST - dodawanie
    |       |   - Edit(id) GET/POST - edycja
    |       |   - Delete(id) POST - usuwanie
    |       |   - Dashboard() - panel admina [Authorize(Roles="Admin")]
    |
    +-- Models/                   <-- MODELE (struktura danych)
    |   |
    |   |   Co to jest?
    |   |   Modele to klasy reprezentujace dane.
    |   |   - Encje (Entity) - mapowane na tabele bazy danych
    |   |   - ViewModels - dane tylko dla widokow
    |   |
    |   +-- VehicleListing.cs
    |   |   |   Glowna encja - ogloszenie pojazdu
    |   |   |   Pola: Id, Brand, Model, Price, Year, BodyType,
    |   |   |         FuelType, EngineCapacity, Description,
    |   |   |         ImageUrl, Status, CreatedAt, OwnerId, Owner
    |   |   |   Zawiera walidatory: [Required], [StringLength], [Range]
    |   |   |   Zawiera enumy: ListingStatus, BodyType, FuelType
    |   |
    |   +-- ApplicationUser.cs
    |   |   |   Rozszerzony model uzytkownika Identity
    |   |   |   Dziedziczy po IdentityUser (email, haslo, itp.)
    |   |   |   Dodatkowe pola: FirstName, LastName, Address
    |   |   |   Kolekcja nawigacyjna: Listings (ogloszenia uzytkownika)
    |   |
    |   +-- LoginViewModel.cs
    |   |   |   Model formularza logowania
    |   |   |   Pola: Email, Password
    |   |   |   Tylko do przekazania danych z formularza
    |   |
    |   +-- RegisterViewModel.cs
    |   |   |   Model formularza rejestracji
    |   |   |   Pola: Email, Password, ConfirmPassword,
    |   |   |         FirstName, LastName, Address
    |   |   |   Walidacja: [Compare("Password")] dla potwierdzenia hasla
    |   |
    |   +-- ErrorViewModel.cs
    |       |   Model strony bledu
    |       |   Pola: RequestId (identyfikator zadania)
    |
    +-- Views/                    <-- WIDOKI (interfejs uzytkownika)
    |   |
    |   |   Co to jest?
    |   |   Widoki to pliki .cshtml (Razor) - szablony HTML z kodem C#.
    |   |   Razor pozwala mieszac HTML z C# uzywajac @
    |   |
    |   +-- _ViewImports.cshtml
    |   |   |   Globalne importy dla wszystkich widokow
    |   |   |   Zawartosc:
    |   |   |   @using CarHub
    |   |   |   @using CarHub.Models
    |   |   |   @addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
    |   |   |
    |   |   |   Tag Helpers to specjalne atrybuty HTML:
    |   |   |   asp-for, asp-action, asp-controller, asp-validation-for
    |   |
    |   +-- _ViewStart.cshtml
    |   |   |   Ustawienia startowe dla widokow
    |   |   |   Zawartosc: @{ Layout = "_Layout"; }
    |   |   |   Oznacza: wszystkie widoki uzywaja _Layout.cshtml
    |   |
    |   +-- Shared/               <-- WSPOLDZIELONE ELEMENTY
    |   |   |
    |   |   +-- _Layout.cshtml
    |   |   |   |   Glowny szablon strony (master page)
    |   |   |   |   Zawiera: <html>, <head>, <body>
    |   |   |   |   Menu nawigacyjne (navbar)
    |   |   |   |   @RenderBody() - miejsce na tresc strony
    |   |   |   |   Stopka (footer)
    |   |   |   |   Ladowanie CSS (Bootstrap) i JS
    |   |   |
    |   |   +-- _LoginPartial.cshtml
    |   |   |   |   Fragment menu z przyciskami logowania
    |   |   |   |   Wyswietla: Login/Register lub nazwe usera + Logout
    |   |   |   |   Sprawdza: @if (User.Identity.IsAuthenticated)
    |   |   |
    |   |   +-- _ValidationScriptsPartial.cshtml
    |   |   |   |   Skrypty walidacji po stronie klienta
    |   |   |   |   Laduje: jquery.validate.js
    |   |   |   |   Dolaczany do formularzy przez @section Scripts
    |   |   |
    |   |   +-- Error.cshtml
    |   |       |   Strona bledu (500, wyjatek)
    |   |       |   Wyswietla RequestId dla debugowania
    |   |
    |   +-- Home/                 <-- WIDOKI DLA HomeController
    |   |   +-- Index.cshtml      -> Strona glowna z hero section
    |   |   +-- Privacy.cshtml    -> Polityka prywatnosci
    |   |
    |   +-- Account/              <-- WIDOKI DLA AccountController
    |   |   +-- Login.cshtml      -> Formularz logowania
    |   |   +-- Register.cshtml   -> Formularz rejestracji
    |   |
    |   +-- Listings/             <-- WIDOKI DLA ListingsController
    |       +-- Index.cshtml      -> Lista ogloszen z wyszukiwarka
    |       +-- MyListings.cshtml -> Tabela moich ogloszen
    |       +-- Details.cshtml    -> Szczegoly pojedynczego ogloszenia
    |       +-- Create.cshtml     -> Formularz dodawania (z uploadem)
    |       +-- Edit.cshtml       -> Formularz edycji
    |       +-- Dashboard.cshtml  -> Panel admina ze statystykami
    |
    +-- Data/                     <-- WARSTWA DOSTEPU DO DANYCH
    |   |
    |   +-- ApplicationDbContext.cs
    |       |   Co to jest?
    |       |   DbContext to "most" miedzy kodem C# a baza danych.
    |       |   Dziedziczy po IdentityDbContext<ApplicationUser>
    |       |
    |       |   Zawiera:
    |       |   - DbSet<VehicleListing> VehicleListings - tabela ogloszen
    |       |   - OnModelCreating() - konfiguracja relacji (Fluent API)
    |       |   - Database.EnsureCreated() - automatyczne tworzenie bazy
    |       |
    |       |   Uzycie w kontrolerach:
    |       |   _context.VehicleListings.Add(listing)
    |       |   await _context.SaveChangesAsync()
    |
    +-- Properties/               <-- WLASCIWOSCI PROJEKTU
    |   |
    |   +-- launchSettings.json
    |       |   Co to jest?
    |       |   Ustawienia uruchomienia aplikacji (tylko deweloperskie)
    |       |
    |       |   Profile uruchomienia:
    |       |   - http: localhost:5127
    |       |   - https: localhost:7210
    |       |   - IIS Express: localhost:41808
    |       |
    |       |   Zmienne srodowiskowe:
    |       |   ASPNETCORE_ENVIRONMENT = "Development"
    |       |
    |       |   Ten plik NIE jest deployowany na produkcje
    |
    +-- wwwroot/                  <-- PLIKI STATYCZNE (PUBLICZNE)
    |   |
    |   |   Co to jest?
    |   |   Folder na pliki serwowane bezposrednio przez serwer.
    |   |   Dostepne pod adresem: /nazwa-pliku
    |   |   np. /css/site.css, /js/site.js, /favicon.ico
    |   |
    |   +-- favicon.ico           -> Ikona strony (zakladka przegladarki)
    |   |
    |   +-- css/
    |   |   +-- site.css          -> Wlasne style CSS aplikacji
    |   |
    |   +-- js/
    |   |   +-- site.js           -> Wlasny JavaScript aplikacji
    |   |
    |   +-- images/
    |   |   +-- vehicles/         -> Folder na uploadowane zdjecia
    |   |       +-- .gitkeep      -> Pusty plik zeby Git sledzil folder
    |   |
    |   +-- uploads/              -> Folder na inne uploady (PDF, dokumenty)
    |   |   (zawiera przyklady: pliki PDF z testow)
    |   |
    |   +-- lib/                  -> BIBLIOTEKI FRONTEND (zewnetrzne)
    |       |
    |       +-- bootstrap/
    |       |   |   Framework CSS - responsywny design
    |       |   |   Wersja 5.x
    |       |   +-- dist/css/     -> Pliki CSS (bootstrap.min.css)
    |       |   +-- dist/js/      -> Pliki JS (bootstrap.bundle.min.js)
    |       |
    |       +-- jquery/
    |       |   |   Biblioteka JavaScript - manipulacja DOM
    |       |   +-- dist/         -> jquery.min.js
    |       |
    |       +-- jquery-validation/
    |       |   |   Plugin walidacji formularzy
    |       |   +-- dist/         -> jquery.validate.min.js
    |       |
    |       +-- jquery-validation-unobtrusive/
    |           |   Integracja walidacji z ASP.NET Core
    |           |   Automatycznie podlacza walidatory z modelu
    |           -> jquery.validate.unobtrusive.min.js
    |
    +-- bin/                      <-- SKOMPILOWANY KOD
    |   |
    |   |   Co to jest?
    |   |   Folder generowany automatycznie przez kompilator.
    |   |   Zawiera pliki wykonywalne (.dll, .exe)
    |   |
    |   |   NIGDY nie edytuj tych plikow!
    |   |   Sa nadpisywane przy kazdej kompilacji.
    |   |
    |   +-- Debug/
    |       +-- net8.0/
    |           +-- CarHub.dll    -> Skompilowana aplikacja
    |           +-- CarHub.pdb    -> Symbole debugowania
    |           +-- *.dll         -> Biblioteki zaleznosci
    |           +-- runtimes/     -> Natywne biblioteki dla roznych OS
    |
    +-- obj/                      <-- PLIKI POSREDNIE KOMPILACJI
        |
        |   Co to jest?
        |   Folder z plikami tymczasowymi kompilacji.
        |   Cache kompilatora, pliki projektowe.
        |
        |   NIGDY nie edytuj tych plikow!
        |   Mozna bezpiecznie usunac (zostana odtworzone).
```

---

## 3.4 RELACJE MIEDZY KOMPONENTAMI

### Jak pliki sie ze soba lacza?

```
                    +------------------------------------+
                    |           CarHub.sln               |
                    |    (otwierasz w Visual Studio)     |
                    +------------------------------------+
                                   |
                                   | zawiera
                                   v
                    +------------------------------------+
                    |         CarHub.csproj              |
                    |   (definiuje co kompilowac)        |
                    +------------------------------------+
                                   |
                                   | uruchamia
                                   v
                    +------------------------------------+
                    |          Program.cs                |
                    |    (startuje aplikacje)            |
                    +------------------------------------+
                                   |
           +-----------------------+----------------------+
           |                       |                      |
           v                       v                      v
+-------------------+    +------------------+    +------------------+
|   Controllers/    |    |     Models/      |    |      Data/       |
|                   |    |                  |    |                  |
| Uzywaja Models    |--->| Definiuja        |<---| DbContext uzywa  |
| do walidacji      |    | strukture danych |    | Models do        |
|                   |    |                  |    | mapowania na SQL |
| Uzywaja DbContext |    |                  |    |                  |
| do operacji CRUD  |----+------------------+--->|                  |
+-------------------+    +------------------+    +------------------+
           |                                              |
           |                                              |
           v                                              v
+-------------------+                          +------------------+
|     Views/        |                          |    carhub.db     |
|                   |                          |                  |
| Kontrolery        |                          | Entity Framework |
| przekazuja dane   |                          | wykonuje SQL     |
| (Model) do View   |                          |                  |
+-------------------+                          +------------------+
           |
           v
+-------------------+
|    wwwroot/       |
|                   |
| Views laduja      |
| CSS, JS, obrazy   |
+-------------------+
```

### Dependency Injection - jak komponenty sie "znaja"?

W Program.cs rejestrujemy serwisy:
```csharp
builder.Services.AddDbContext<ApplicationDbContext>(...);
builder.Services.AddDefaultIdentity<ApplicationUser>(...);
```

Kontrolery otrzymuja te serwisy przez konstruktor:
```csharp
public class ListingsController : Controller
{
    private readonly ApplicationDbContext _context;  // Wstrzykniete!
    private readonly UserManager<ApplicationUser> _userManager;  // Wstrzykniete!

    public ListingsController(
        ApplicationDbContext context,  // ASP.NET Core automatycznie dostarcza
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }
}
```

---

## 3.5 NAJWAZNIEJSZE FRAGMENTY KODU

### 1. Program.cs - Konfiguracja aplikacji

```csharp
// ================================================================
// TWORZENIE APLIKACJI (Builder Pattern)
// ================================================================
var builder = WebApplication.CreateBuilder(args);

// ================================================================
// REJESTRACJA SERWISOW (Dependency Injection Container)
// ================================================================

// Wlaczenie MVC (Controllers + Views)
builder.Services.AddControllersWithViews();

// Konfiguracja Entity Framework z baza SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=carhub.db"));

// Konfiguracja systemu uzytkownikow (Identity)
builder.Services.AddDefaultIdentity<ApplicationUser>(options => {
    // Poluzowanie wymagan hasla (dla latwiejszego testowania)
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddRoles<IdentityRole>()  // Wlaczenie systemu rol
.AddEntityFrameworkStores<ApplicationDbContext>();

// Konfiguracja sciezki logowania
builder.Services.ConfigureApplicationCookie(options => {
    options.LoginPath = "/Account/Login";
});

// ================================================================
// BUDOWANIE APLIKACJI
// ================================================================
var app = builder.Build();

// ================================================================
// MIDDLEWARE PIPELINE (kolejnosc MA znaczenie!)
// ================================================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();   // HTTP -> HTTPS
app.UseStaticFiles();        // Serwowanie plikow z wwwroot
app.UseRouting();            // Wlaczenie routingu
app.UseAuthentication();     // KIM jest uzytkownik?
app.UseAuthorization();      // CZY MA dostep?

// ================================================================
// ROUTING - mapowanie URL na akcje kontrolerow
// ================================================================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ================================================================
// INICJALIZACJA DANYCH (role, admin, testowe ogloszenia)
// ================================================================
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<ApplicationUser>>();

    // Tworzenie rol
    if (!await roleManager.RoleExistsAsync("Admin"))
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    if (!await roleManager.RoleExistsAsync("User"))
        await roleManager.CreateAsync(new IdentityRole("User"));

    // Tworzenie konta admina
    if (await userManager.FindByEmailAsync("admin@carhub.com") == null)
    {
        var admin = new ApplicationUser {
            UserName = "admin@carhub.com",
            Email = "admin@carhub.com",
            FirstName = "Admin",
            LastName = "CarHub"
        };
        await userManager.CreateAsync(admin, "Admin123!");
        await userManager.AddToRoleAsync(admin, "Admin");
    }

    // ... tworzenie testowych ogloszen ...
}

// ================================================================
// START APLIKACJI
// ================================================================
app.Run();
```

### 2. Model VehicleListing - Struktura ogloszenia

```csharp
public class VehicleListing
{
    // ================================================================
    // KLUCZ GLOWNY (Primary Key)
    // ================================================================
    public int Id { get; set; }  // Auto-increment

    // ================================================================
    // PODSTAWOWE DANE Z WALIDACJA
    // ================================================================

    [Required(ErrorMessage = "Marka jest wymagana")]
    [StringLength(50, ErrorMessage = "Marka moze miec max 50 znakow")]
    [Display(Name = "Marka")]
    public string Brand { get; set; }

    [Required(ErrorMessage = "Model jest wymagany")]
    [StringLength(50)]
    [Display(Name = "Model")]
    public string Model { get; set; }

    [Required(ErrorMessage = "Cena jest wymagana")]
    [Range(1, 100000000, ErrorMessage = "Cena musi byc miedzy 1 a 100 000 000")]
    [Display(Name = "Cena (PLN)")]
    public decimal Price { get; set; }

    [Required]
    [Range(1900, 2026, ErrorMessage = "Rok musi byc miedzy 1900 a 2026")]
    [Display(Name = "Rok produkcji")]
    public int Year { get; set; }

    // ================================================================
    // ENUMERACJE - ograniczone listy wartosci
    // ================================================================

    [Display(Name = "Typ nadwozia")]
    public BodyType BodyType { get; set; }  // Sedan, SUV, Hatchback...

    [Display(Name = "Rodzaj paliwa")]
    public FuelType FuelType { get; set; }  // Petrol, Diesel, Electric...

    [Display(Name = "Status")]
    public ListingStatus Status { get; set; }  // Active, Sold, Archived

    // ================================================================
    // DANE OPCJONALNE
    // ================================================================

    [Range(0.5, 10.0)]
    [Display(Name = "Pojemnosc silnika (L)")]
    public decimal? EngineCapacity { get; set; }  // ? = nullable

    [StringLength(1000)]
    [Display(Name = "Opis")]
    public string? Description { get; set; }

    [Url]
    [Display(Name = "URL zdjecia")]
    public string? ImageUrl { get; set; }

    // ================================================================
    // METADANE
    // ================================================================

    public DateTime CreatedAt { get; set; }  // Data utworzenia

    // ================================================================
    // RELACJA - klucz obcy do uzytkownika
    // ================================================================

    public string OwnerId { get; set; }  // ID wlasciciela (FK)

    public ApplicationUser Owner { get; set; }  // Nawigacja do wlasciciela
}

// ================================================================
// DEFINICJE ENUMERACJI
// ================================================================

public enum ListingStatus
{
    [Display(Name = "Aktywne")]
    Active,
    [Display(Name = "Sprzedane")]
    Sold,
    [Display(Name = "Archiwum")]
    Archived
}

public enum BodyType
{
    Sedan, Hatchback, Wagon, SUV, Coupe, Convertible, Van, Pickup
}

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
    LPG, CNG
}
```

### 3. ApplicationDbContext - Polaczenie z baza

```csharp
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
        // Automatyczne tworzenie bazy jesli nie istnieje
        Database.EnsureCreated();
    }

    // ================================================================
    // DbSet = reprezentacja tabeli w bazie
    // ================================================================
    public DbSet<VehicleListing> VehicleListings { get; set; }

    // ================================================================
    // KONFIGURACJA RELACJI (Fluent API)
    // ================================================================
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);  // Konfiguracja Identity

        // Relacja 1:N miedzy User a VehicleListing
        builder.Entity<VehicleListing>()
            .HasOne(v => v.Owner)            // Ogloszenie MA jednego wlasciciela
            .WithMany(u => u.Listings)       // Uzytkownik MA wiele ogloszen
            .HasForeignKey(v => v.OwnerId)   // Klucz obcy
            .OnDelete(DeleteBehavior.Cascade); // Kaskadowe usuwanie
    }
}
```

### 4. ListingsController - Glowna logika biznesowa

```csharp
[Authorize]  // Caly kontroler wymaga zalogowania
public class ListingsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    // Dependency Injection - serwisy wstrzykiwane przez konstruktor
    public ListingsController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // ================================================================
    // INDEX - Lista ogloszen z wyszukiwaniem
    // ================================================================
    public async Task<IActionResult> Index(string searchBrand, string searchModel)
    {
        var user = await _userManager.GetUserAsync(User);
        bool isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

        // Pobierz ogloszenia z wlascicielami (Include = Eager Loading)
        var query = _context.VehicleListings.Include(v => v.Owner);

        // Admin widzi wszystkie, User tylko aktywne
        IQueryable<VehicleListing> filteredQuery;
        if (isAdmin)
            filteredQuery = query;
        else
            filteredQuery = query.Where(v => v.Status == ListingStatus.Active);

        // Wyszukiwanie po marce
        if (!string.IsNullOrEmpty(searchBrand))
            filteredQuery = filteredQuery.Where(v => v.Brand.Contains(searchBrand));

        // Wyszukiwanie po modelu
        if (!string.IsNullOrEmpty(searchModel))
            filteredQuery = filteredQuery.Where(v => v.Model.Contains(searchModel));

        // Sortowanie i wykonanie zapytania
        var listings = await filteredQuery
            .OrderByDescending(v => v.CreatedAt)
            .ToListAsync();

        return View(listings);
    }

    // ================================================================
    // CREATE - Dodawanie nowego ogloszenia
    // ================================================================

    [HttpGet]
    public IActionResult Create()
    {
        return View(new VehicleListing());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]  // Ochrona CSRF
    public async Task<IActionResult> Create(
        VehicleListing listing, IFormFile? imageFile)
    {
        ModelState.Remove("Owner");
        ModelState.Remove("OwnerId");

        if (ModelState.IsValid)
        {
            var user = await _userManager.GetUserAsync(User);

            // Obsluga uploadu zdjecia
            if (imageFile != null && imageFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

                if (allowedExtensions.Contains(extension))
                {
                    var fileName = $"{Guid.NewGuid()}{extension}";
                    var filePath = Path.Combine("wwwroot/images/vehicles", fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    listing.ImageUrl = $"/images/vehicles/{fileName}";
                }
            }

            // Ustawienie wlasciciela i metadanych
            listing.OwnerId = user.Id;
            listing.Status = ListingStatus.Active;
            listing.CreatedAt = DateTime.UtcNow;

            // Zapis do bazy
            _context.VehicleListings.Add(listing);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyListings));
        }

        return View(listing);
    }

    // ================================================================
    // EDIT - Edycja z weryfikacja uprawnien
    // ================================================================

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var listing = await _context.VehicleListings.FindAsync(id);
        if (listing == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        bool isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

        // KLUCZOWE: Sprawdzenie czy user jest wlascicielem LUB adminem
        if (!isAdmin && listing.OwnerId != user.Id)
        {
            return Forbid();  // 403 Forbidden
        }

        return View(listing);
    }

    // ================================================================
    // DASHBOARD - Panel admina ze statystykami
    // ================================================================

    [Authorize(Roles = "Admin")]  // Tylko dla admina!
    public async Task<IActionResult> Dashboard()
    {
        // Podstawowe statystyki
        ViewBag.TotalUsers = await _context.Users.CountAsync();
        ViewBag.TotalListings = await _context.VehicleListings.CountAsync();
        ViewBag.ActiveListings = await _context.VehicleListings
            .CountAsync(v => v.Status == ListingStatus.Active);

        // Grupowanie po statusie
        ViewBag.StatusStats = await _context.VehicleListings
            .GroupBy(v => v.Status)
            .Select(g => new { Name = g.Key.ToString(), Count = g.Count() })
            .ToListAsync();

        // Top 10 marek
        ViewBag.BrandStats = await _context.VehicleListings
            .GroupBy(v => v.Brand)
            .Select(g => new { Brand = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(10)
            .ToListAsync();

        // Srednia cena
        ViewBag.AveragePrice = await _context.VehicleListings
            .Where(v => v.Status == ListingStatus.Active)
            .AverageAsync(v => (double?)v.Price) ?? 0;

        return View();
    }
}
```

### 5. Widok Razor - Formularz Create

```html
@model VehicleListing
@{
    ViewData["Title"] = "Dodaj ogloszenie";
}

<h1>Dodaj nowe ogloszenie</h1>

<!-- Formularz z obsluga uploadu plikow -->
<form asp-action="Create" method="post" enctype="multipart/form-data">

    <div class="row">
        <div class="col-md-6">
            <!-- Pole tekstowe z walidacja -->
            <div class="form-group mb-3">
                <label asp-for="Brand" class="form-label"></label>
                <input asp-for="Brand" class="form-control" />
                <span asp-validation-for="Brand" class="text-danger"></span>
            </div>

            <div class="form-group mb-3">
                <label asp-for="Model" class="form-label"></label>
                <input asp-for="Model" class="form-control" />
                <span asp-validation-for="Model" class="text-danger"></span>
            </div>

            <div class="form-group mb-3">
                <label asp-for="Price" class="form-label"></label>
                <input asp-for="Price" class="form-control" type="number" />
                <span asp-validation-for="Price" class="text-danger"></span>
            </div>
        </div>

        <div class="col-md-6">
            <!-- Dropdown z enum -->
            <div class="form-group mb-3">
                <label asp-for="BodyType" class="form-label"></label>
                <select asp-for="BodyType"
                        asp-items="Html.GetEnumSelectList<BodyType>()"
                        class="form-select">
                </select>
            </div>

            <div class="form-group mb-3">
                <label asp-for="FuelType" class="form-label"></label>
                <select asp-for="FuelType"
                        asp-items="Html.GetEnumSelectList<FuelType>()"
                        class="form-select">
                </select>
            </div>

            <!-- Upload zdjecia -->
            <div class="form-group mb-3">
                <label class="form-label">Zdjecie pojazdu</label>
                <input type="file" name="imageFile" class="form-control"
                       accept="image/*" />
                <small class="text-muted">Lub podaj URL ponizej</small>
            </div>

            <div class="form-group mb-3">
                <label asp-for="ImageUrl" class="form-label">URL zdjecia</label>
                <input asp-for="ImageUrl" class="form-control" />
            </div>
        </div>
    </div>

    <div class="form-group mb-3">
        <label asp-for="Description" class="form-label"></label>
        <textarea asp-for="Description" class="form-control" rows="4"></textarea>
    </div>

    <button type="submit" class="btn btn-primary">Dodaj ogloszenie</button>
    <a asp-action="Index" class="btn btn-secondary">Anuluj</a>
</form>

@section Scripts {
    @{await Html.RenderPartialAsync("_ValidationScriptsPartial");}
}
```

---

## 3.6 SCHEMAT BAZY DANYCH

### Tabele i ich relacje

```
+---------------------------------------------------------------+
|                        AspNetUsers                            |
|                    (tabela uzytkownikow)                      |
+---------------------------------------------------------------+
| Id (PK)           | string    | Unikalny identyfikator        |
| UserName          | string    | Nazwa uzytkownika (= email)   |
| Email             | string    | Adres email                   |
| PasswordHash      | string    | Zahashowane haslo             |
| FirstName         | string    | Imie (wlasne pole)            |
| LastName          | string    | Nazwisko (wlasne pole)        |
| Address           | string    | Adres (wlasne pole)           |
| ... (pola Identity)           |                               |
+---------------------------------------------------------------+
         |
         | 1:N (jeden user ma wiele ogloszen)
         |
         v
+---------------------------------------------------------------+
|                      VehicleListings                          |
|                    (tabela ogloszen)                          |
+---------------------------------------------------------------+
| Id (PK)           | int       | Auto-increment                |
| Brand             | string    | Marka pojazdu                 |
| Model             | string    | Model pojazdu                 |
| Price             | decimal   | Cena w PLN                    |
| Year              | int       | Rok produkcji                 |
| BodyType          | int       | Typ nadwozia (enum -> int)    |
| FuelType          | int       | Rodzaj paliwa (enum -> int)   |
| EngineCapacity    | decimal?  | Pojemnosc silnika (nullable)  |
| Description       | string?   | Opis (nullable)               |
| ImageUrl          | string?   | URL zdjecia (nullable)        |
| Status            | int       | Status (enum -> int)          |
| CreatedAt         | datetime  | Data utworzenia               |
| OwnerId (FK)      | string    | Klucz obcy -> AspNetUsers.Id  |
+---------------------------------------------------------------+

+---------------------------------------------------------------+
|                        AspNetRoles                            |
|                      (tabela rol)                             |
+---------------------------------------------------------------+
| Id (PK)           | string    | Identyfikator roli            |
| Name              | string    | Nazwa roli ("Admin", "User")  |
+---------------------------------------------------------------+
         |
         | N:M (wiele userow moze miec wiele rol)
         |
         v
+---------------------------------------------------------------+
|                      AspNetUserRoles                          |
|                   (tabela posrednia)                          |
+---------------------------------------------------------------+
| UserId (FK)       | string    | -> AspNetUsers.Id             |
| RoleId (FK)       | string    | -> AspNetRoles.Id             |
+---------------------------------------------------------------+
```

---

## 3.7 PODSUMOWANIE

### Co warto zapamietac?

| Element | Rola | Lokalizacja |
|---------|------|-------------|
| **CarHub.sln** | Plik solution - otwierasz w VS | /CarHubFinal/ |
| **CarHub.csproj** | Definicja projektu i pakietow | /CarHub/ |
| **Program.cs** | Konfiguracja calej aplikacji | /CarHub/ |
| **appsettings.json** | Ustawienia (connection string) | /CarHub/ |
| **Controllers** | Obsluga zadan HTTP | /CarHub/Controllers/ |
| **Models** | Struktura danych + walidacja | /CarHub/Models/ |
| **Views** | Interfejs uzytkownika | /CarHub/Views/ |
| **Data** | DbContext - polaczenie z baza | /CarHub/Data/ |
| **wwwroot** | Pliki statyczne (CSS, JS) | /CarHub/wwwroot/ |
| **bin/obj** | Pliki kompilacji (nie edytowac) | /CarHub/bin/, /CarHub/obj/ |
| **Properties** | Ustawienia uruchomienia | /CarHub/Properties/ |
| **carhub.db** | Baza danych SQLite | /CarHub/ |

### Kluczowe technologie

- **ASP.NET Core 8.0** - framework webowy
- **Entity Framework Core** - ORM (mapowanie obiektowo-relacyjne)
- **ASP.NET Core Identity** - system uzytkownikow i rol
- **SQLite** - lekka baza danych
- **Razor** - silnik szablonow HTML
- **Bootstrap 5** - framework CSS

### Wzorce projektowe uzyte w projekcie

1. **MVC** - glowna architektura aplikacji
2. **Repository** (czesciowo) - DbContext jako repozytorium
3. **Dependency Injection** - wstrzykiwanie zaleznosci
4. **Builder** - konfiguracja w Program.cs
5. **Decorator** - middleware pipeline

---

*Dokument przygotowany do prezentacji projektu zaliczeniowego z Programowania Zaawansowanego*
