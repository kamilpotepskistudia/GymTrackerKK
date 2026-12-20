# GymTracker - dziennik treningowy

Aplikacja internetowa do zapisywania treningów siłowych (przysiad, wyciskanie leżąc, martwy ciąg, wyciskanie żołnierskie).
Projekt na zajęcia **Programowanie aplikacji internetowych**.

## Funkcje

- logowanie nazwą użytkownika (ASP.NET Core Identity), role użytkownik / administrator,
- dodawanie, edycja i usuwanie treningów (data, ćwiczenie, ciężar, powtórzenia, notatki, zdjęcie),
- szacowany 1RM (wzór Epleya) liczony na żywo w formularzu,
- pulpit: rekordy 1RM, mini-wykresy postępu, objętość tygodniowa, ostatnie treningi, cytat motywacyjny,
- historia z zaznaczaniem i usuwaniem wielu treningów naraz,
- analityka: wykres 1RM, ciężaru i objętości w czasie,
- kalendarz treningów z podsumowaniem wybranego dnia,
- zdjęcia do treningów (zmniejszane w przeglądarce przed wysłaniem),
- tryb jasny i ciemny, własne kolory ćwiczeń i długość wykresów (ustawienia zapisywane na koncie, w tabeli UserSettings),
- panel administratora: lista kont, dodawanie, edycja, usuwanie, reset hasła i nadawanie roli administratora; konto administratora służy wyłącznie do administracji (nie prowadzi dziennika).

## Technologie

- ASP.NET Core 8 MVC, Razor
- Entity Framework Core 8 + SQLite
- ASP.NET Core Identity
- Bootstrap 5, własny CSS i JavaScript (wykresy SVG bez zewnętrznych bibliotek)

## Uruchomienie

1. Otwórz `GymTracker.sln` w Visual Studio 2022 (wymagany .NET 8 SDK).
2. Uruchom projekt (F5). Pakiety NuGet pobiorą się automatycznie.
3. Przy pierwszym uruchomieniu powstaje plik bazy `GymTracker/gym.db` z kontami i cytatami.

Baza to jeden plik w folderze projektu, więc cały projekt można przenieść jako spakowany folder.
Żeby zacząć od czystej bazy, zamknij aplikację i usuń `gym.db` - utworzy się ponownie.

## Migracje

Schemat bazy tworzą migracje Entity Framework Core z folderu `GymTracker/Data/Migrations`.
Aplikacja przy starcie wywołuje `Database.MigrateAsync()`, więc brakujące migracje stosują się same.

Po zmianie modelu dodaj nową migrację w konsoli menedżera pakietów (Narzędzia > Menedżer pakietów NuGet > Konsola):

```
Add-Migration NazwaZmiany -OutputDir Data\Migrations
Update-Database
```

## Konta testowe

| Login | Hasło | Rola |
|-------|-------|------|
| Admin | Admin | administrator (tylko panel administracji) |
| Kamil | Kamil | użytkownik |
| Kasia | Kasia | użytkownik |

## Dane przykładowe

Przy tworzeniu bazy konta dostają przykładowe treningi (czerwiec - grudzień 2026, 454 serie):

- **Kamil** - wyniki z mojego dziennika treningowego, z notatkami,
- **Kasia** - te same treningi z ciężarem mniejszym o 60% (zaokrąglonym do 0,5 kg).

Dane wgrywają się tylko do bazy bez żadnego treningu. Żeby je załadować w istniejącej bazie, usuń `gym.db`.

## Struktura

```
GymTracker/
  Controllers/   Home, Account, Workouts, Analytics, Calendar, Settings, Admin
  Data/          ApplicationDbContext, DbSeeder (konta, role), QuoteSeed (cytaty), SampleData (treningi),
                 Migrations (migracje EF Core)
  Helpers/       formatowanie liczb i dat, obsługa zdjęć, UserSettingsService
  Models/        Workout, Exercise, Quote, AppUser, UserSettings, modele widoków
  Views/         widoki Razor
  wwwroot/       css, js, grafika, uploads (zdjęcia treningów)
```

Każdy użytkownik widzi tylko swoje treningi. Panel administratora (`/Admin`) jest dostępny wyłącznie dla roli Admin, a strony dziennika (pulpit, treningi, analityka, kalendarz, ustawienia) - wyłącznie dla kont bez tej roli (polityka autoryzacji `Trainee`).
