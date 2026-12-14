# 🎓 AuditoriumHub

### System zarządzania rezerwacjami sal dydaktycznych

**AuditoriumHub** to aplikacja napisana w języku **C#**, której celem jest usprawnienie zarządzania salami dydaktycznymi, ich wyposażeniem oraz rezerwacjami w środowisku akademickim.

Projekt powstał w ramach przedmiotu **Programowanie Obiektowe (OOP)**. Jego głównym celem jest praktyczne zastosowanie zasad programowania obiektowego, architektury warstwowej oraz wzorców projektowych.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Programming-239120?logo=sharp&logoColor=white)
![Status](https://img.shields.io/badge/Status-In%20Development-orange)
![Tests](https://img.shields.io/badge/xUnit-37%20Passed-brightgreen)

---

## 📋 O projekcie

System umożliwia zarządzanie infrastrukturą dydaktyczną uczelni, w szczególności budynkami, salami, użytkownikami, wyposażeniem oraz rezerwacjami.

Aplikacja została podzielona na warstwy odpowiedzialne za model danych, abstrakcje usług i repozytoriów, dostęp do danych oraz logikę biznesową. Takie podejście ułatwia rozwój projektu i pozwala w przyszłości zmienić sposób przechowywania danych bez konieczności przebudowy całej logiki aplikacji.

## ✨ Funkcjonalności

### 🏢 Zarządzanie budynkami i salami

- Dodawanie, edytowanie, wyszukiwanie i usuwanie budynków.
- Zarządzanie salami dydaktycznymi.
- Określanie pojemności oraz aktywności sal.
- Wyszukiwanie sal według numeru, budynku, pojemności i statusu.
- Wyszukiwanie wolnych sal w wybranym przedziale czasowym.
- Filtrowanie dostępnych sal według wymaganego wyposażenia.
- Ochrona przed usuwaniem budynków posiadających sale.

### 📅 System rezerwacji

- Tworzenie, edytowanie i anulowanie rezerwacji.
- Przypisywanie rezerwacji do sal i użytkowników.
- Automatyczne wykrywanie konfliktów czasowych.
- Weryfikacja dostępności sal oraz statusu użytkowników.
- Ponowne udostępnianie sal po anulowaniu rezerwacji.
- Rejestrowanie operacji dotyczących rezerwacji w historii.

### 👥 Zarządzanie użytkownikami

- Obsługa administratorów i prowadzących.
- Dodawanie i edytowanie użytkowników.
- Weryfikacja unikalności adresów e-mail.
- Wyszukiwanie użytkowników.
- Zmiana ról oraz aktywowanie i dezaktywowanie kont.
- Ochrona danych powiązanych z rezerwacjami.

### 🖥️ Zarządzanie wyposażeniem

- Dodawanie, edytowanie i usuwanie wyposażenia.
- Przypisywanie wyposażenia do sal.
- Określanie i zmiana liczby dostępnych urządzeń.
- Wyszukiwanie sal na podstawie wyposażenia.
- Kontrola powiązań między wyposażeniem a salami.

### 🗓️ Harmonogram rezerwacji

- Wyświetlanie harmonogramu dziennego i tygodniowego.
- Przegląd rezerwacji wybranej sali.
- Przegląd rezerwacji konkretnego użytkownika.
- Wyświetlanie historii anulowanych rezerwacji.
- Chronologiczne sortowanie rezerwacji.

---

## 🛠️ Technologie

| Technologia | Zastosowanie |
|---|---|
| C# | Język programowania |
| .NET 10 | Platforma aplikacji |
| LINQ | Filtrowanie i przetwarzanie danych |
| Entity Framework Core 10 | ORM i trwały dostęp do danych |
| Microsoft SQL Server | Relacyjna baza danych aplikacji |
| Visual Studio | Środowisko programistyczne |
| Git & GitHub | Kontrola wersji |

## 🏗️ Architektura projektu

Projekt wykorzystuje architekturę warstwową. Każdy projekt odpowiada za określony obszar działania systemu.

| Projekt | Odpowiedzialność |
|---|---|
| **AuditoriumHub** | Aplikacja konsolowa — punkt wejścia programu |
| **AuditoriumHub.DataModel** | Encje, relacje i typy wyliczeniowe |
| **AuditoriumHub.ServiceAbstractions** | Interfejsy usług i repozytoriów |
| **AuditoriumHub.DataAccess.Memory** | Implementacje dostępu do danych w pamięci i EF Core/SQL Server |
| **AuditoriumHub.Services.Memory** | Logika biznesowa współdzielona przez oba magazyny |

### Zastosowane wzorce i zasady

- **Repository Pattern** — ujednolicony interfejs dostępu do danych.
- **Unit of Work Pattern** — wspólny punkt dostępu do repozytoriów i operacji zapisu.
- **Dependency Injection** — przekazywanie zależności przez konstruktory.
- **Separation of Concerns** — rozdzielenie odpowiedzialności między warstwami.
- **Abstraction & Polymorphism** — wykorzystanie interfejsów, klas abstrakcyjnych i polimorfizmu.
- **Encapsulation** — ukrywanie szczegółów implementacji i umieszczanie wybranych operacji biznesowych w encjach.

## 📦 Model danych

Główne encje systemu:

- `Budynek` — budynek uczelni.
- `Sala` — sala dydaktyczna.
- `Uzytkownik` — abstrakcyjna klasa bazowa użytkownika.
- `Administrator` — użytkownik administrujący systemem.
- `Prowadzacy` — prowadzący zajęcia.
- `Rezerwacja` — rezerwacja sali w określonym terminie.
- `HistoriaRezerwacji` — zapis operacji wykonywanych na rezerwacjach.
- `Wyposazenie` — rodzaj wyposażenia.
- `WyposazenieSali` — powiązanie wyposażenia z salą wraz z jego ilością.

## 🧪 Testowanie

Projekt posiada osobny projekt testowy **AuditoriumHub.Tests**, oparty na frameworku **xUnit**. Testy korzystają z odizolowanego środowiska in-memory, dzięki czemu poszczególne scenariusze mogą być uruchamiane niezależnie.

Testy obejmują między innymi:

- operacje CRUD dla głównych obszarów systemu;
- walidację danych wejściowych i reguły biznesowe;
- wykrywanie konfliktów rezerwacji;
- tworzenie, edytowanie i anulowanie rezerwacji;
- zarządzanie użytkownikami, rolami i wyposażeniem;
- generowanie harmonogramów;
- scenariusze integracyjne oraz ochronę powiązanych danych.

**Wynik ostatniego uruchomienia testów:**

| Wynik | Liczba |
|---|---:|
| ✅ Testy zaliczone | 37 |
| ❌ Testy niezaliczone | 0 |
| Łącznie | 37 |

```bash
dotnet test AuditoriumHub.slnx
```

*Podana liczba testów odpowiada ostatniemu lokalnemu uruchomieniu. Wynik może się zmienić wraz z rozwojem projektu.*

---

## 🚀 Uruchomienie projektu

### Wymagania

- .NET SDK 10.0
- Visual Studio z obsługą .NET lub inne kompatybilne środowisko programistyczne
- Git

### Instalacja

**1. Sklonuj repozytorium:**

```bash
git clone https://github.com/aernjdz/AuditoriumHub.git
```

**2. Przejdź do katalogu projektu:**

```bash
cd AuditoriumHub
```

**3. Skompiluj rozwiązanie:**

```bash
dotnet build AuditoriumHub.slnx
```

**4. Uruchom aplikację:**

```bash
dotnet run --project AuditoriumHub
```

### Baza danych, logowanie i dane demonstracyjne

Aplikacja używa SQL Server LocalDB (`(localdb)\MSSQLLocalDB`) domyślnie. Schemat jest tworzony automatycznie przy pierwszym uruchomieniu, a przykładowe rekordy są dodawane tylko do pustej bazy. Dla innego serwera ustaw zmienną środowiskową `AUDITORIUMHUB_CONNECTION_STRING` na poprawny connection string SQL Server przed uruchomieniem.

- Administrator: `anna.kowalska@auditoriumhub.pl` / `Admin123!`
- Prowadzący: `piotr.nowak@auditoriumhub.pl` / `Prowadzacy123!`

Hasła są przechowywane jako PBKDF2 hash. Zmień demonstracyjne hasła przed użyciem aplikacji w rzeczywistym środowisku.

### Logowanie aplikacji

Aplikacja używa Serilog do logowania zdarzeń uruchomienia, błędów, prób uwierzytelnienia, operacji CRUD i zapisów w bazie. W katalogu projektu powstaje folder `logs` z plikami `auditoriumhub-YYYYMMDD.log`; aplikacja wypisuje pełną ścieżkę folderu przy starcie. Dla wdrożenia lub innego miejsca zapisu ustaw zmienną środowiskową `AUDITORIUMHUB_LOG_DIRECTORY` (wartością ma być katalog nadrzędny, do którego aplikacja doda `logs`). Pliki dzienne starsze niż siedem dni są usuwane, a rozmiar pojedynczego pliku jest ograniczony do 10 MB. Folder `logs` jest pomijany przez Git zgodnie z `.gitignore`.

---

## 🔮 Plany rozwoju

- [ ] Przygotowanie mechanizmu inicjalizacji przykładowych danych (DataSeeder).
- [ ] Rozbudowa interaktywnego interfejsu konsolowego.
- [ ] Dalsze rozszerzanie testów jednostkowych i integracyjnych.
- [ ] Implementacja trwałego dostępu do danych z wykorzystaniem Entity Framework Core.
- [ ] Integracja z bazą danych PostgreSQL.
- [ ] Rozszerzenie dokumentacji technicznej projektu.

---

## 📄 Licencja

- [ ] Pełna implementacja historii rezerwacji.
- [ ] Rozszerzenie walidacji i reguł biznesowych.
- [x] Automatyczne generowanie identyfikatorów encji.
- [ ] Rozbudowa filtrowania sal według wyposażenia i budynku.
- [ ] Implementacja trwałego prze
