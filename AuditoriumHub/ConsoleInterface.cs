using System.Globalization;
using System.Text;
using AuditoriumHub.DataModel.Entities;
using AuditoriumHub.DataModel.Entities.Users;
using AuditoriumHub.DataModel.Security;
using AuditoriumHub.Services.Memory.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AuditoriumHub;

public sealed class ConsoleInterface
{
    private readonly BudynekService _budynekService;
    private readonly SalaService _salaService;
    private readonly UzytkownikService _uzytkownikService;
    private readonly RezerwacjaService _rezerwacjaService;
    private readonly HarmonogramService _harmonogramService;
    private readonly WyposazenieService _wyposazenieService;
    private readonly ILogger<ConsoleInterface> _logger;
    private int _aktualnyUzytkownikId;

    public ConsoleInterface(BudynekService budynekService, SalaService salaService,
        UzytkownikService uzytkownikService, RezerwacjaService rezerwacjaService,
        HarmonogramService harmonogramService, WyposazenieService wyposazenieService,
        ILogger<ConsoleInterface>? logger = null)
    {
        _budynekService = budynekService;
        _salaService = salaService;
        _uzytkownikService = uzytkownikService;
        _rezerwacjaService = rezerwacjaService;
        _harmonogramService = harmonogramService;
        _wyposazenieService = wyposazenieService;
        _logger = logger ?? NullLogger<ConsoleInterface>.Instance;
    }

    public void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        if (!Console.IsOutputRedirected) Console.Title = "AuditoriumHub";
        if (!Zaloguj()) return;

        while (true)
        {
            ClearScreen();
            Console.WriteLine("=== AUDITORIUM HUB ===");
            Console.WriteLine($"Zalogowano: {_uzytkownikService.PobierzUzytkownika(_aktualnyUzytkownikId)?.Email}");
            Console.WriteLine("1. Budynki  2. Sale  3. Użytkownicy  4. Rezerwacje");
            Console.WriteLine("5. Harmonogram  6. Wyposażenie  7. Wyloguj  0. Zakończ");
            Console.Write("Opcja: ");
            switch (Console.ReadLine()?.Trim())
            {
                case "1": MenuBudynkow(); break;
                case "2": MenuSal(); break;
                case "3": MenuUzytkownikow(); break;
                case "4": MenuRezerwacji(); break;
                case "5": MenuHarmonogramu(); break;
                case "6": MenuWyposazenia(); break;
                case "7":
                    _logger.LogInformation("User {UserId} logged out", _aktualnyUzytkownikId);
                    if (!Zaloguj()) return;
                    break;
                case "0": return;
                default: PokazKomunikat("Nieprawidłowa opcja."); break;
            }
        }
    }

    private bool Zaloguj()
    {
        for (var proba = 1; proba <= 3; proba++)
        {
            ClearScreen();
            Console.WriteLine("--- LOGOWANIE ---");
            Console.Write("Email: ");
            var email = Console.ReadLine()?.Trim();
            var password = PobierzHaslo("Hasło: ");
            var user = _uzytkownikService.PobierzWszystkichUzytkownikow().FirstOrDefault(u =>
                u.CzyAktywny && string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase) &&
                PasswordHasher.Verify(password, u.PasswordHash));
            if (user != null)
            {
                _aktualnyUzytkownikId = user.Id;
                _logger.LogInformation("User {UserId} authenticated successfully", user.Id);
                return true;
            }

            _logger.LogWarning("Rejected console login attempt");
            Console.WriteLine("Nieprawidłowy email lub hasło.");
            if (proba < 3) Console.WriteLine($"Pozostało prób: {3 - proba}.");
            CzekajNaEnter();
        }
        return false;
    }

    private void MenuBudynkow()
    {
        while (true)
        {
            ClearScreen();
            Console.WriteLine("--- BUDYNKI ---\n1. Lista\n2. Dodaj\n3. Edytuj\n4. Usuń\n5. Wyszukaj\n0. Powrót");
            Console.Write("Opcja: ");
            switch (Console.ReadLine()?.Trim())
            {
                case "1": WyswietlBudynki(_budynekService.PobierzWszystkieBudynki()); break;
                case "2": DodajBudynek(); break;
                case "3": EdytujBudynek(); break;
                case "4":
                    WyswietlBudynki(_budynekService.PobierzWszystkieBudynki(), false);
                    WykonajBezpiecznie(() => _budynekService.UsunBudynek(PobierzDodatniaLiczbe("ID budynku do usunięcia: ")), "Budynek usunięty.");
                    break;
                case "5": Console.Write("Nazwa lub adres: "); WyswietlBudynki(_budynekService.ZnajdzBudynki(Console.ReadLine())); break;
                case "0": return;
                default: PokazKomunikat("Nieprawidłowa opcja."); break;
            }
        }
    }

    private void DodajBudynek()
    {
        var building = new Budynek { Nazwa = PobierzWymaganyTekst("Nazwa: "), Adres = PobierzWymaganyTekst("Adres: ") };
        WykonajBezpiecznie(() => _budynekService.DodajBudynek(building), "Budynek dodany.");
    }

    private void EdytujBudynek()
    {
        WyswietlBudynki(_budynekService.PobierzWszystkieBudynki(), false);
        var building = _budynekService.PobierzBudynek(PobierzDodatniaLiczbe("ID budynku do edycji: "));
        if (building == null) { PokazKomunikat("Budynek nie istnieje."); return; }
        Console.WriteLine("1. Zmień nazwę\n2. Zmień adres\n3. Zmień nazwę i adres");
        switch (Console.ReadLine()?.Trim())
        {
            case "1": building.Nazwa = PobierzWymaganyTekst("Nowa nazwa: "); break;
            case "2": building.Adres = PobierzWymaganyTekst("Nowy adres: "); break;
            case "3":
                building.Nazwa = PobierzWymaganyTekst("Nowa nazwa: ");
                building.Adres = PobierzWymaganyTekst("Nowy adres: ");
                break;
            default: PokazKomunikat("Nieprawidłowa opcja — zmiany anulowano."); return;
        }
        WykonajBezpiecznie(() => _budynekService.EdytujBudynek(building), "Budynek zaktualizowany.");
    }

    private void MenuSal()
    {
        while (true)
        {
            ClearScreen();
            Console.WriteLine("--- SALE ---\n1. Lista\n2. Dodaj\n3. Edytuj\n4. Usuń\n5. Wyszukaj\n6. Dezaktywuj\n0. Powrót");
            Console.Write("Opcja: ");
            switch (Console.ReadLine()?.Trim())
            {
                case "1": WyswietlSale(_salaService.PobierzWszystkieSale()); break;
                case "2": DodajSale(); break;
                case "3": EdytujSale(); break;
                case "4":
                    WyswietlSale(_salaService.PobierzWszystkieSale(), false);
                    WykonajBezpiecznie(() => _salaService.UsunSale(PobierzDodatniaLiczbe("ID sali do usunięcia: ")), "Sala usunięta.");
                    break;
                case "5": Console.Write("Numer sali (puste = wszystkie): "); WyswietlSale(_salaService.ZnajdzSale(numer: Console.ReadLine())); break;
                case "6":
                    WyswietlSale(_salaService.PobierzWszystkieSale(), false);
                    WykonajBezpiecznie(() => _salaService.DezaktywujSale(PobierzDodatniaLiczbe("ID sali do dezaktywacji: ")), "Sala dezaktywowana.");
                    break;
                case "0": return;
                default: PokazKomunikat("Nieprawidłowa opcja."); break;
            }
        }
    }

    private void DodajSale()
    {
        var buildings = _budynekService.PobierzWszystkieBudynki();
        WyswietlBudynki(buildings, false);
        if (buildings.Count == 0) { PokazKomunikat("Najpierw dodaj budynek."); return; }
        var room = new Sala
        {
            Numer = PobierzWymaganyTekst("Numer sali: "),
            Pojemnosc = PobierzDodatniaLiczbe("Pojemność: "),
            BudynekId = PobierzDodatniaLiczbe("ID budynku: ")
        };
        WykonajBezpiecznie(() => _salaService.DodajSale(room), "Sala dodana.");
    }

    private void EdytujSale()
    {
        WyswietlSale(_salaService.PobierzWszystkieSale(), false);
        var room = _salaService.PobierzSale(PobierzDodatniaLiczbe("ID sali do edycji: "));
        if (room == null) { PokazKomunikat("Sala nie istnieje."); return; }
        Console.WriteLine("1. Zmień numer\n2. Zmień pojemność\n3. Zmień budynek\n4. Zmień aktywność\n5. Edytuj wszystkie pola");
        switch (Console.ReadLine()?.Trim())
        {
            case "1": room.Numer = PobierzWymaganyTekst("Nowy numer: "); break;
            case "2": room.Pojemnosc = PobierzDodatniaLiczbe("Nowa pojemność: "); break;
            case "3": ZmienBudynekSali(room); break;
            case "4": room.CzyAktywna = PobierzNowyStatus(room.CzyAktywna); break;
            case "5":
                room.Numer = PobierzWymaganyTekst("Nowy numer: ");
                room.Pojemnosc = PobierzDodatniaLiczbe("Nowa pojemność: ");
                ZmienBudynekSali(room);
                room.CzyAktywna = PobierzNowyStatus(room.CzyAktywna);
                break;
            default: PokazKomunikat("Nieprawidłowa opcja — zmiany anulowano."); return;
        }
        WykonajBezpiecznie(() => _salaService.EdytujSale(room), "Sala zaktualizowana.");
    }

    private void ZmienBudynekSali(Sala room)
    {
        WyswietlBudynki(_budynekService.PobierzWszystkieBudynki(), false);
        room.BudynekId = PobierzDodatniaLiczbe("ID nowego budynku: ");
    }

    private static bool PobierzNowyStatus(bool current)
    {
        while (true)
        {
            Console.WriteLine($"Aktualnie: {(current ? "aktywna" : "nieaktywna")}. Wybierz 1 — aktywna, 2 — nieaktywna:");
            switch (Console.ReadLine()?.Trim())
            {
                case "1": return true;
                case "2": return false;
                default: Console.WriteLine("Wybierz 1 albo 2."); break;
            }
        }
    }

    private void MenuUzytkownikow()
    {
        while (true)
        {
            ClearScreen();
            Console.WriteLine("--- UŻYTKOWNICY ---\n1. Lista\n2. Dodaj\n3. Edytuj\n4. Usuń\n5. Wyszukaj po nazwisku\n6. Aktywuj/dezaktywuj\n7. Zmień rolę\n8. Zmień hasło\n0. Powrót");
            Console.Write("Opcja: ");
            switch (Console.ReadLine()?.Trim())
            {
                case "1": WyswietlUzytkownikow(_uzytkownikService.PobierzWszystkichUzytkownikow()); break;
                case "2": DodajUzytkownika(); break;
                case "3": EdytujUzytkownika(); break;
                case "4":
                    WyswietlUzytkownikow(_uzytkownikService.PobierzWszystkichUzytkownikow(), false);
                    WykonajBezpiecznie(() => _uzytkownikService.UsunUzytkownika(PobierzDodatniaLiczbe("ID użytkownika do usunięcia: ")), "Użytkownik usunięty.");
                    break;
                case "5": Console.Write("Nazwisko: "); WyswietlUzytkownikow(_uzytkownikService.ZnajdzPoNazwisku(Console.ReadLine() ?? string.Empty)); break;
                case "6": ZmienStatusUzytkownika(); break;
                case "7":
                    WyswietlUzytkownikow(_uzytkownikService.PobierzWszystkichUzytkownikow(), false);
                    var id = PobierzDodatniaLiczbe("ID użytkownika: ");
                    Console.Write("Rola (Administrator/Prowadzacy): ");
                    var role = Console.ReadLine() ?? string.Empty;
                    WykonajBezpiecznie(() => _uzytkownikService.ZmienRole(id, role), "Rola zmieniona.");
                    break;
                case "8": ZmienHasloUzytkownika(); break;
                case "0": return;
                default: PokazKomunikat("Nieprawidłowa opcja."); break;
            }
        }
    }

    private void DodajUzytkownika()
    {
        Console.Write("Rola (1 - Administrator, 2 - Prowadzacy): ");
        Uzytkownik? user = Console.ReadLine()?.Trim() switch
        {
            "1" => new Administrator(),
            "2" => new Prowadzacy(),
            _ => null
        };
        if (user == null) { PokazKomunikat("Nieprawidłowa rola."); return; }
        user.Imie = PobierzWymaganyTekst("Imię: ");
        user.Nazwisko = PobierzWymaganyTekst("Nazwisko: ");
        user.Email = PobierzWymaganyTekst("Email: ");
        var password = PobierzHaslo("Hasło (min. 8 znaków): ");
        if (password.Length < 8) { PokazKomunikat("Hasło musi mieć co najmniej 8 znaków."); return; }
        user.PasswordHash = PasswordHasher.Hash(password);
        WykonajBezpiecznie(() => _uzytkownikService.DodajUzytkownika(user), "Użytkownik dodany.");
    }

    private void EdytujUzytkownika()
    {
        WyswietlUzytkownikow(_uzytkownikService.PobierzWszystkichUzytkownikow(), false);
        var user = _uzytkownikService.PobierzUzytkownika(PobierzDodatniaLiczbe("ID użytkownika do edycji: "));
        if (user == null) { PokazKomunikat("Użytkownik nie istnieje."); return; }
        Console.WriteLine("1. Zmień imię\n2. Zmień nazwisko\n3. Zmień email\n4. Zmień wszystkie dane");
        switch (Console.ReadLine()?.Trim())
        {
            case "1": user.Imie = PobierzWymaganyTekst("Nowe imię: "); break;
            case "2": user.Nazwisko = PobierzWymaganyTekst("Nowe nazwisko: "); break;
            case "3": user.Email = PobierzWymaganyTekst("Nowy email: "); break;
            case "4":
                user.Imie = PobierzWymaganyTekst("Nowe imię: ");
                user.Nazwisko = PobierzWymaganyTekst("Nowe nazwisko: ");
                user.Email = PobierzWymaganyTekst("Nowy email: ");
                break;
            default: PokazKomunikat("Nieprawidłowa opcja — zmiany anulowano."); return;
        }
        WykonajBezpiecznie(() => _uzytkownikService.EdytujUzytkownika(user), "Użytkownik zaktualizowany.");
    }

    private void ZmienHasloUzytkownika()
    {
        WyswietlUzytkownikow(_uzytkownikService.PobierzWszystkichUzytkownikow(), false);
        var user = _uzytkownikService.PobierzUzytkownika(PobierzDodatniaLiczbe("ID użytkownika do zmiany hasła: "));
        if (user == null) { PokazKomunikat("Użytkownik nie istnieje."); return; }
        var password = PobierzHaslo("Nowe hasło (min. 8 znaków): ");
        if (password.Length < 8) { PokazKomunikat("Hasło musi mieć co najmniej 8 znaków."); return; }
        user.PasswordHash = PasswordHasher.Hash(password);
        WykonajBezpiecznie(() => _uzytkownikService.EdytujUzytkownika(user), "Hasło zmienione.");
    }

    private void ZmienStatusUzytkownika()
    {
        WyswietlUzytkownikow(_uzytkownikService.PobierzWszystkichUzytkownikow(), false);
        var user = _uzytkownikService.PobierzUzytkownika(PobierzDodatniaLiczbe("ID użytkownika do zmiany statusu: "));
        if (user == null) { PokazKomunikat("Użytkownik nie istnieje."); return; }
        WykonajBezpiecznie(() =>
        {
            if (user.CzyAktywny) _uzytkownikService.DezaktywujUzytkownika(user.Id);
            else _uzytkownikService.AktywujUzytkownika(user.Id);
        }, "Status konta zmieniony.");
    }

    private void MenuRezerwacji()
    {
        while (true)
        {
            ClearScreen();
            Console.WriteLine("--- REZERWACJE ---\n1. Lista\n2. Dodaj\n3. Edytuj\n4. Anuluj\n0. Powrót");
            Console.Write("Opcja: ");
            switch (Console.ReadLine()?.Trim())
            {
                case "1": WyswietlRezerwacje(_rezerwacjaService.PobierzWszystkieRezerwacje()); break;
                case "2":
                    var reservation = PobierzDaneRezerwacji();
                    WykonajBezpiecznie(() => _rezerwacjaService.UtworzRezerwacje(reservation, _aktualnyUzytkownikId), "Rezerwacja utworzona.");
                    break;
                case "3": EdytujRezerwacje(); break;
                case "4":
                    WyswietlRezerwacje(_rezerwacjaService.PobierzWszystkieRezerwacje(), false);
                    WykonajBezpiecznie(() => _rezerwacjaService.AnulujRezerwacje(PobierzDodatniaLiczbe("ID rezerwacji do anulowania: "), _aktualnyUzytkownikId), "Rezerwacja anulowana.");
                    break;
                case "0": return;
                default: PokazKomunikat("Nieprawidłowa opcja."); break;
            }
        }
    }

    private void EdytujRezerwacje()
    {
        WyswietlRezerwacje(_rezerwacjaService.PobierzWszystkieRezerwacje(), false);
        var id = PobierzDodatniaLiczbe("ID rezerwacji do edycji: ");
        var reservation = _rezerwacjaService.PobierzRezerwacje(id);
        if (reservation == null) { PokazKomunikat("Rezerwacja nie istnieje."); return; }
        Console.WriteLine("1. Zmień salę\n2. Zmień użytkownika\n3. Zmień datę rozpoczęcia\n4. Zmień datę zakończenia\n5. Zmień cel\n6. Edytuj wszystkie dane");
        switch (Console.ReadLine()?.Trim())
        {
            case "1": ZmienSaleRezerwacji(reservation); break;
            case "2": ZmienUzytkownikaRezerwacji(reservation); break;
            case "3": reservation.DataOd = PobierzDate("Nowa data i godzina rozpoczęcia: "); break;
            case "4": reservation.DataDo = PobierzDate("Nowa data i godzina zakończenia: "); break;
            case "5": reservation.Cel = PobierzWymaganyTekst("Nowy cel: "); break;
            case "6":
                ZmienSaleRezerwacji(reservation);
                ZmienUzytkownikaRezerwacji(reservation);
                ZmienTerminRezerwacji(reservation);
                reservation.Cel = PobierzWymaganyTekst("Nowy cel: ");
                break;
            default: PokazKomunikat("Nieprawidłowa opcja — zmiany anulowano."); return;
        }
        WykonajBezpiecznie(() => _rezerwacjaService.EdytujRezerwacje(reservation, _aktualnyUzytkownikId), "Rezerwacja zaktualizowana.");
    }

    private void ZmienSaleRezerwacji(Rezerwacja reservation)
    {
        WyswietlSale(_salaService.PobierzWszystkieSale(), false);
        reservation.SalaId = PobierzDodatniaLiczbe("ID nowej sali: ");
    }

    private void ZmienUzytkownikaRezerwacji(Rezerwacja reservation)
    {
        WyswietlUzytkownikow(_uzytkownikService.PobierzWszystkichUzytkownikow().Where(u => u.CzyAktywny).ToList(), false);
        reservation.UzytkownikId = PobierzDodatniaLiczbe("ID nowego użytkownika: ");
    }

    private static void ZmienTerminRezerwacji(Rezerwacja reservation)
    {
        reservation.DataOd = PobierzDate("Nowa data i godzina od: ");
        reservation.DataDo = PobierzDate("Nowa data i godzina do: ");
    }

    private Rezerwacja PobierzDaneRezerwacji()
    {
        Console.WriteLine("Sale:");
        foreach (var room in _salaService.PobierzWszystkieSale()) Console.WriteLine($"{room.Id}: {room.Numer} (budynek {room.BudynekId})");
        Console.WriteLine("Użytkownicy:");
        foreach (var user in _uzytkownikService.PobierzWszystkichUzytkownikow().Where(u => u.CzyAktywny)) Console.WriteLine($"{user.Id}: {user.Imie} {user.Nazwisko}");
        return new Rezerwacja
        {
            SalaId = PobierzDodatniaLiczbe("ID sali: "),
            UzytkownikId = PobierzDodatniaLiczbe("ID użytkownika: "),
            DataOd = PobierzDate("Data i godzina od: "),
            DataDo = PobierzDate("Data i godzina do: "),
            Cel = PobierzWymaganyTekst("Cel: ")
        };
    }

    private void MenuHarmonogramu()
    {
        ClearScreen();
        Console.WriteLine("1. Dzisiaj\n2. Bieżący tydzień\n3. Harmonogram sali");
        Console.Write("Opcja: ");
        var bookings = Console.ReadLine()?.Trim() switch
        {
            "1" => _harmonogramService.PobierzDzienny(DateTime.Today),
            "2" => _harmonogramService.PobierzTygodniowy(DateTime.Today),
            "3" => _harmonogramService.PobierzDlaSali(PobierzDodatniaLiczbe("ID sali: ")),
            _ => null
        };
        if (bookings == null) { PokazKomunikat("Nieprawidłowa opcja."); return; }
        WyswietlRezerwacje(bookings);
    }

    private void MenuWyposazenia()
    {
        while (true)
        {
            ClearScreen();
            Console.WriteLine("--- WYPOSAŻENIE ---\n1. Lista\n2. Dodaj\n3. Edytuj\n4. Usuń\n5. Przypisania do sal\n0. Powrót");
            Console.Write("Opcja: ");
            switch (Console.ReadLine()?.Trim())
            {
                case "1": WyswietlWyposazenie(_wyposazenieService.PobierzWszystkieWyposazenia()); break;
                case "2":
                    var item = new Wyposazenie { Nazwa = PobierzWymaganyTekst("Nazwa: "), Opis = PobierzWymaganyTekst("Opis: ") };
                    WykonajBezpiecznie(() => _wyposazenieService.DodajWyposazenie(item), "Wyposażenie dodane.");
                    break;
                case "3": EdytujWyposazenie(); break;
                case "4":
                    WyswietlWyposazenie(_wyposazenieService.PobierzWszystkieWyposazenia(), false);
                    WykonajBezpiecznie(() => _wyposazenieService.UsunWyposazenie(PobierzDodatniaLiczbe("ID wyposażenia do usunięcia: ")), "Wyposażenie usunięte.");
                    break;
                case "5": MenuPrzypisanWyposazenia(); break;
                case "0": return;
                default: PokazKomunikat("Nieprawidłowa opcja."); break;
            }
        }
    }

    private void EdytujWyposazenie()
    {
        WyswietlWyposazenie(_wyposazenieService.PobierzWszystkieWyposazenia(), false);
        var item = _wyposazenieService.PobierzWyposazenie(PobierzDodatniaLiczbe("ID wyposażenia do edycji: "));
        if (item == null) { PokazKomunikat("Wyposażenie nie istnieje."); return; }
        Console.WriteLine("1. Zmień nazwę\n2. Zmień opis\n3. Zmień nazwę i opis");
        switch (Console.ReadLine()?.Trim())
        {
            case "1": item.Nazwa = PobierzWymaganyTekst("Nowa nazwa: "); break;
            case "2": item.Opis = PobierzWymaganyTekst("Nowy opis: "); break;
            case "3":
                item.Nazwa = PobierzWymaganyTekst("Nowa nazwa: ");
                item.Opis = PobierzWymaganyTekst("Nowy opis: ");
                break;
            default: PokazKomunikat("Nieprawidłowa opcja — zmiany anulowano."); return;
        }
        WykonajBezpiecznie(() => _wyposazenieService.EdytujWyposazenie(item), "Wyposażenie zaktualizowane.");
    }

    private void MenuPrzypisanWyposazenia()
    {
        while (true)
        {
            ClearScreen();
            Console.WriteLine("1. Lista przypisań sali\n2. Dodaj przypisanie\n3. Zmień ilość\n4. Usuń przypisanie\n0. Powrót");
            Console.Write("Opcja: ");
            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    WyswietlSale(_salaService.PobierzWszystkieSale(), false);
                    var roomId = PobierzDodatniaLiczbe("ID sali: ");
                    WyswietlPrzypisaniaWyposazenia(roomId);
                    break;
                case "2":
                    WyswietlSale(_salaService.PobierzWszystkieSale(), false);
                    var newRoomId = PobierzDodatniaLiczbe("ID sali: ");
                    WyswietlWyposazenie(_wyposazenieService.PobierzWszystkieWyposazenia(), false);
                    var newEquipmentId = PobierzDodatniaLiczbe("ID wyposażenia: ");
                    WykonajBezpiecznie(() => _wyposazenieService.DodajWyposazenieDoSali(newRoomId, newEquipmentId, PobierzDodatniaLiczbe("Ilość: ")), "Przypisanie dodane.");
                    break;
                case "3":
                    var (quantityRoomId, quantityEquipmentId) = PobierzIstniejacePrzypisanie();
                    WykonajBezpiecznie(() => _wyposazenieService.ZmienIloscWyposazeniaWSali(quantityRoomId, quantityEquipmentId, PobierzDodatniaLiczbe("Nowa ilość: ")), "Ilość zmieniona.");
                    break;
                case "4":
                    var (deleteRoomId, deleteEquipmentId) = PobierzIstniejacePrzypisanie();
                    WykonajBezpiecznie(() => _wyposazenieService.UsunWyposazenieZSali(deleteRoomId, deleteEquipmentId), "Przypisanie usunięte.");
                    break;
                case "0": return;
                default: PokazKomunikat("Nieprawidłowa opcja."); break;
            }
        }
    }

    private void WyswietlPrzypisaniaWyposazenia(int roomId)
    {
        var assignments = _wyposazenieService.PobierzWyposazenieSali(roomId);
        var equipment = _wyposazenieService.PobierzWszystkieWyposazenia();
        Console.WriteLine($"Wyposażenie sali {roomId}:");
        if (assignments.Count == 0) Console.WriteLine("Brak przypisanego wyposażenia.");
        foreach (var assignment in assignments)
        {
            var item = equipment.FirstOrDefault(e => e.Id == assignment.WyposazenieId);
            Console.WriteLine($"ID wyposażenia: {assignment.WyposazenieId} | {item?.Nazwa ?? "(brak nazwy)"} | ilość: {assignment.Ilosc}");
        }
        CzekajNaEnter();
    }

    private (int RoomId, int EquipmentId) PobierzIstniejacePrzypisanie()
    {
        WyswietlSale(_salaService.PobierzWszystkieSale(), false);
        var roomId = PobierzDodatniaLiczbe("ID sali: ");
        var assignments = _wyposazenieService.PobierzWyposazenieSali(roomId);
        var equipment = _wyposazenieService.PobierzWszystkieWyposazenia();
        Console.WriteLine($"Wyposażenie sali {roomId}:");
        if (assignments.Count == 0) Console.WriteLine("Brak przypisanego wyposażenia.");
        foreach (var assignment in assignments)
        {
            var item = equipment.FirstOrDefault(e => e.Id == assignment.WyposazenieId);
            Console.WriteLine($"ID wyposażenia: {assignment.WyposazenieId} | {item?.Nazwa ?? "(brak nazwy)"} | ilość: {assignment.Ilosc}");
        }
        return (roomId, PobierzDodatniaLiczbe("ID wyposażenia: "));
    }

    private void WyswietlBudynki(List<Budynek> buildings, bool wait = true)
    {
        ClearScreen();
        Console.WriteLine("--- BUDYNKI ---");
        if (buildings.Count == 0) Console.WriteLine("Brak budynków.");
        foreach (var building in buildings) Console.WriteLine($"ID: {building.Id} | {building.Nazwa} | {building.Adres}");
        if (wait) CzekajNaEnter();
    }

    private void WyswietlSale(List<Sala> rooms, bool wait = true)
    {
        ClearScreen();
        Console.WriteLine("--- SALE ---");
        if (rooms.Count == 0) Console.WriteLine("Brak sal.");
        foreach (var room in rooms) Console.WriteLine($"ID: {room.Id} | {room.Numer} | Pojemność: {room.Pojemnosc} | Budynek: {room.BudynekId} | Aktywna: {(room.CzyAktywna ? "tak" : "nie")}");
        if (wait) CzekajNaEnter();
    }

    private void WyswietlUzytkownikow(List<Uzytkownik> users, bool wait = true)
    {
        ClearScreen();
        Console.WriteLine("--- UŻYTKOWNICY ---");
        if (users.Count == 0) Console.WriteLine("Brak użytkowników.");
        foreach (var user in users) Console.WriteLine($"ID: {user.Id} | {user.Imie} {user.Nazwisko} | {user.Email} | {user.GetType().Name} | Aktywny: {(user.CzyAktywny ? "tak" : "nie")}");
        if (wait) CzekajNaEnter();
    }

    private void WyswietlRezerwacje(List<Rezerwacja> bookings, bool wait = true)
    {
        ClearScreen();
        Console.WriteLine("--- REZERWACJE ---");
        if (bookings.Count == 0) Console.WriteLine("Brak rezerwacji.");
        foreach (var booking in bookings) Console.WriteLine($"ID: {booking.Id} | Sala: {booking.SalaId} | Użytkownik: {booking.UzytkownikId} | {booking.DataOd:g} - {booking.DataDo:g} | {booking.Status} | {booking.Cel}");
        if (wait) CzekajNaEnter();
    }

    private void WyswietlWyposazenie(List<Wyposazenie> items, bool wait = true)
    {
        ClearScreen();
        Console.WriteLine("--- WYPOSAŻENIE ---");
        if (items.Count == 0) Console.WriteLine("Brak wyposażenia.");
        foreach (var item in items) Console.WriteLine($"ID: {item.Id} | {item.Nazwa} | {item.Opis}");
        if (wait) CzekajNaEnter();
    }

    private static string PobierzWymaganyTekst(string label)
    {
        while (true)
        {
            Console.Write(label);
            var value = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(value)) return value;
            Console.WriteLine("Wartość nie może być pusta.");
        }
    }

    private static string PobierzHaslo(string label)
    {
        Console.Write(label);
        if (Console.IsInputRedirected) return Console.ReadLine() ?? string.Empty;
        var password = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); return password.ToString(); }
            if (key.Key == ConsoleKey.Backspace && password.Length > 0) password.Length--;
            else if (!char.IsControl(key.KeyChar)) password.Append(key.KeyChar);
        }
    }

    private static DateTime PobierzDate(string label)
    {
        while (true)
        {
            Console.Write(label);
            if (DateTime.TryParse(Console.ReadLine(), CultureInfo.CurrentCulture, DateTimeStyles.None, out var value)) return value;
            Console.WriteLine("Podaj poprawną datę i godzinę.");
        }
    }

    private static int PobierzDodatniaLiczbe(string label)
    {
        while (true)
        {
            Console.Write(label);
            if (int.TryParse(Console.ReadLine(), out var value) && value > 0) return value;
            Console.WriteLine("Podaj liczbę całkowitą większą od zera.");
        }
    }

    private void WykonajBezpiecznie(Action action, string success)
    {
        try
        {
            action();
            _logger.LogInformation("Console operation completed: {Operation}", success);
            Console.WriteLine(success);
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException or DbUpdateException)
        {
            if (exception is DbUpdateException)
                _logger.LogError(exception, "Console operation failed: {Operation}", success);
            else
                _logger.LogWarning(exception, "Console operation rejected: {Operation}", success);
            Console.WriteLine($"Błąd: {exception.Message}");
        }
        CzekajNaEnter();
    }

    private static void PokazKomunikat(string message)
    {
        Console.WriteLine($"\n{message}");
        CzekajNaEnter();
    }

    private static void ClearScreen()
    {
        if (!Console.IsInputRedirected && !Console.IsOutputRedirected)
            Console.Clear();
    }

    private static void CzekajNaEnter()
    {
        Console.WriteLine("\nNaciśnij ENTER, aby kontynuować...");
        if (!Console.IsInputRedirected) Console.ReadLine();
    }
}
