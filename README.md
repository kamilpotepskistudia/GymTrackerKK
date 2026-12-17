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
- tryb jasny i ciemny, własne kolory ćwiczeń i długość wykresów (ustawienia zapisywane w przeglądarce),
- panel administratora: lista kont, dodawanie, edycja, usuwanie, reset hasła i nadawanie roli administratora.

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
Żeby zacząć od czystej bazy (np. po zmianie modelu), zamknij aplikację i usuń `gym.db` - utworzy się ponownie.

## Konta testowe

| Login | Hasło | Rola |
|-------|-------|------|
| Admin | Admin | administrator |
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
  Data/          ApplicationDbContext, DbSeeder (konta, role), QuoteSeed (cytaty), SampleData (treningi)
  Helpers/       formatowanie liczb i dat, obsługa zdjęć
  Models/        Workout, Exercise, Quote, AppUser, modele widoków
  Views/         widoki Razor
  wwwroot/       css, js, grafika, uploads (zdjęcia treningów)
```

Każdy użytkownik widzi tylko swoje treningi. Panel administratora (`/Admin`) jest dostępny wyłącznie dla roli Admin.
