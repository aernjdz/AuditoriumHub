using AuditoriumHub.DataModel.Entities;
using AuditoriumHub.Services.Memory.Services;

namespace AuditoriumHub;

public sealed class ConsoleInterface
{
    private readonly BudynekService _budynekService;
    private readonly SalaService _salaService;
    private readonly UzytkownikService _uzytkownikService;
    private readonly RezerwacjaService _rezerwacjaService;
    private readonly HarmonogramService _harmonogramService;
    private readonly WyposazenieService _wyposazenieService;

    public ConsoleInterface(
        BudynekService budynekService,
        SalaService salaService,
        UzytkownikService uzytkownikService,
        RezerwacjaService rezerwacjaService,
        HarmonogramService harmonogramService,
        WyposazenieService wyposazenieService)
    {
        _budynekService = budynekService;
        _salaService = salaService;
        _uzytkownikService = uzytkownikService;
        _rezerwacjaService = rezerwacjaService;
        _harmonogramService = harmonogramService;
        _wyposazenieService = wyposazenieService;
    }

    public void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "AuditoriumHub";

        while (true)
        {
            Console.Clear();
            Console.WriteLine("====================================");
            Console.WriteLine("          AUDITORIUM HUB");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Budynki");
            Console.WriteLine("2. Sale");
            Console.WriteLine("3. Użytkownicy");
            Console.WriteLine("4. Rezerwacje");
            Console.WriteLine("5. Dzisiejszy harmonogram");
            Console.WriteLine("6. Wyposażenie");
            Console.WriteLine("0. Zakończ");
            Console.Write("\nWybierz opcję: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    MenuBudynkow();
                    break;
                case "2":
                    MenuSal();
                    break;
                case "3":
                    WyswietlUzytkownikow();
                    break;
                case "4":
                    WyswietlRezerwacje();
                    break;
                case "5":
                    WyswietlDzisiejszyHarmonogram();
                    break;
                case "6":
                    WyswietlWyposazenie();
                    break;
                case "0":
                    return;
                default:
                    PokazKomunikat("Nieprawidłowa opcja.");
                    break;
            }
        }
    }

    private void MenuBudynkow()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- BUDYNKI ---");
            Console.WriteLine("1. Wyświetl wszystkie");
            Console.WriteLine("2. Dodaj budynek");
            Console.WriteLine("3. Wyszukaj");
            Console.WriteLine("0. Powrót");
            Console.Write("Wybierz opcję: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    WyswietlBudynki(_budynekService.PobierzWszystkieBudynki());
                    break;
                case "2":
                    DodajBudynek();
                    break;
                case "3":
                    Console.Write("Podaj nazwę lub adres: ");
                    WyswietlBudynki(_budynekService.ZnajdzBudynki(Console.ReadLine()));
                    break;
                case "0":
                    return;
                default:
                    PokazKomunikat("Nieprawidłowa opcja.");
                    break;
            }
        }
    }

    private void MenuSal()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- SALE ---");
            Console.WriteLine("1. Wyświetl wszystkie");
            Console.WriteLine("2. Dodaj salę");
            Console.WriteLine("0. Powrót");
            Console.Write("Wybierz opcję: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    WyswietlSale(_salaService.PobierzWszystkieSale());
                    break;
                case "2":
                    DodajSale();
                    break;
                case "0":
                    return;
                default:
                    PokazKomunikat("Nieprawidłowa opcja.");
                    break;
            }
        }
    }

    private void DodajBudynek()
    {
        Console.Clear();
        Console.WriteLine("--- DODAWANIE BUDYNKU ---");
        var budynek = new Budynek
        {
            Nazwa = PobierzWymaganyTekst("Nazwa: "),
            Adres = PobierzWymaganyTekst("Adres: ")
        };

        WykonajBezpiecznie(
            () => _budynekService.DodajBudynek(budynek),
            "Budynek został dodany.");
    }

    private void DodajSale()
    {
        Console.Clear();
        Console.WriteLine("--- DODAWANIE SALI ---");
        var budynki = _budynekService.PobierzWszystkieBudynki();
        WyswietlBudynki(budynki, false);

        if (budynki.Count == 0)
        {
            PokazKomunikat("Najpierw dodaj budynek.");
            return;
        }

        var sala = new Sala
        {
            Numer = PobierzWymaganyTekst("Numer sali: "),
            Pojemnosc = PobierzDodatniaLiczbe("Pojemność: "),
            BudynekId = PobierzDodatniaLiczbe("ID budynku: ")
        };

        WykonajBezpiecznie(
            () => _salaService.DodajSale(sala),
            "Sala została dodana.");
    }

    private void WyswietlBudynki(List<Budynek> budynki, bool zatrzymaj = true)
    {
        Console.Clear();
        Console.WriteLine("--- BUDYNKI ---");
        if (budynki.Count == 0)
            Console.WriteLine("Brak budynków.");
        else
            foreach (var budynek in budynki)
                Console.WriteLine($"ID: {budynek.Id} | {budynek.Nazwa} | {budynek.Adres} | Sal: {budynek.Sale.Count}");

        if (zatrzymaj)
            CzekajNaEnter();
    }

    private void WyswietlSale(List<Sala> sale)
    {
        Console.Clear();
        Console.WriteLine("--- SALE ---");
        if (sale.Count == 0)
            Console.WriteLine("Brak sal.");
        else
            foreach (var sala in sale)
                Console.WriteLine($"ID: {sala.Id} | Sala {sala.Numer} | Pojemność: {sala.Pojemnosc} | Budynek ID: {sala.BudynekId} | Aktywna: {(sala.CzyAktywna ? "tak" : "nie")}");

        CzekajNaEnter();
    }

    private void WyswietlUzytkownikow()
    {
        Console.Clear();
        Console.WriteLine("--- UŻYTKOWNICY ---");
        var uzytkownicy = _uzytkownikService.PobierzWszystkichUzytkownikow();
        if (uzytkownicy.Count == 0)
            Console.WriteLine("Brak użytkowników.");
        else
            foreach (var uzytkownik in uzytkownicy)
                Console.WriteLine($"ID: {uzytkownik.Id} | {uzytkownik.Imie} {uzytkownik.Nazwisko} | {uzytkownik.Email} | Aktywny: {(uzytkownik.CzyAktywny ? "tak" : "nie")}");

        CzekajNaEnter();
    }

    private void WyswietlRezerwacje()
    {
        Console.Clear();
        Console.WriteLine("--- REZERWACJE ---");
        var rezerwacje = _rezerwacjaService.PobierzWszystkieRezerwacje();
        if (rezerwacje.Count == 0)
            Console.WriteLine("Brak rezerwacji.");
        else
            foreach (var rezerwacja in rezerwacje)
                Console.WriteLine($"ID: {rezerwacja.Id} | Sala ID: {rezerwacja.SalaId} | {rezerwacja.DataOd:g} - {rezerwacja.DataDo:g} | {rezerwacja.Status} | {rezerwacja.Cel}");

        CzekajNaEnter();
    }

    private void WyswietlDzisiejszyHarmonogram()
    {
        Console.Clear();
        Console.WriteLine($"--- HARMONOGRAM: {DateTime.Today:dd.MM.yyyy} ---");
        var rezerwacje = _harmonogramService.PobierzDzienny(DateTime.Today);
        if (rezerwacje.Count == 0)
            Console.WriteLine("Brak rezerwacji na dziś.");
        else
            foreach (var rezerwacja in rezerwacje)
                Console.WriteLine($"Sala ID: {rezerwacja.SalaId} | {rezerwacja.DataOd:t} - {rezerwacja.DataDo:t} | {rezerwacja.Cel}");

        CzekajNaEnter();
    }

    private void WyswietlWyposazenie()
    {
        Console.Clear();
        Console.WriteLine("--- WYPOSAŻENIE ---");
        var wyposazenie = _wyposazenieService.PobierzWszystkieWyposazenia();
        if (wyposazenie.Count == 0)
            Console.WriteLine("Brak wyposażenia.");
        else
            foreach (var element in wyposazenie)
                Console.WriteLine($"ID: {element.Id} | {element.Nazwa} | {element.Opis}");

        CzekajNaEnter();
    }

    private static string PobierzWymaganyTekst(string etykieta)
    {
        while (true)
        {
            Console.Write(etykieta);
            var tekst = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(tekst))
                return tekst;

            Console.WriteLine("Wartość nie może być pusta.");
        }
    }

    private static int PobierzDodatniaLiczbe(string etykieta)
    {
        while (true)
        {
            Console.Write(etykieta);
            if (int.TryParse(Console.ReadLine(), out var liczba) && liczba > 0)
                return liczba;

            Console.WriteLine("Podaj liczbę całkowitą większą od zera.");
        }
    }

    private static void WykonajBezpiecznie(Action akcja, string komunikatSukcesu)
    {
        try
        {
            akcja();
            Console.WriteLine(komunikatSukcesu);
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            Console.WriteLine($"Błąd: {exception.Message}");
        }

        CzekajNaEnter();
    }

    private static void PokazKomunikat(string komunikat)
    {
        Console.WriteLine($"\n{komunikat}");
        CzekajNaEnter();
    }

    private static void CzekajNaEnter()
    {
        Console.WriteLine("\nNaciśnij ENTER, aby kontynuować...");
        Console.ReadLine();
    }
}
