
using AuditoriumHub.DataAccess.Memory.Context;
using AuditoriumHub.DataAccess.Memory.UnitOfWork;
using AuditoriumHub.DataModel.Entities;
using AuditoriumHub.DataModel.Entities.Users;
using AuditoriumHub.DataModel.Enums;
using AuditoriumHub.Services.Memory.Services;

var context = new MemoryDbContext();
var unitOfWork = new UnitOfWorkMemory(context);

var budynekService = new BudynekService(unitOfWork);
var salaService = new SalaService(unitOfWork);
var uzytkownikService = new UzytkownikService(unitOfWork);
var rezerwacjaService = new RezerwacjaService(unitOfWork);
var harmonogramService = new HarmonogramService(unitOfWork);
var wyposazenieService = new WyposazenieService(unitOfWork);

int zaliczone = 0;
int niezaliczone = 0;

void Test(string nazwa, Action akcja)
{
    try
    {
        akcja();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[PASS] {nazwa}");
        zaliczone++;
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[FAIL] {nazwa}: {ex.Message}");
        niezaliczone++;
    }
    finally
    {
        Console.ResetColor();
    }
}

void Sprawdz(bool warunek, string komunikat)
{
    if (!warunek)
        throw new Exception(komunikat);
}

void OczekujWyjatku<T>(Action akcja)
    where T : Exception
{
    try
    {
        akcja();
    }
    catch (T)
    {
        return;
    }

    throw new Exception(
        $"Oczekiwano wyjątku {typeof(T).Name}.");
}

void Sekcja(string nazwa)
{
    Console.WriteLine();
    Console.WriteLine($"========== {nazwa} ==========");
}

Console.WriteLine("AUDITORIUM HUB - TESTY INTEGRACYJNE");

// =======================================
// 1. BUDYNKI
// =======================================

Sekcja("BUDYNEK SERVICE");

var budynek = new Budynek
{
    Id = 1,
    Nazwa = "Budynek A",
    Adres = "ul. Akademicka 1"
};

Test("Dodawanie budynku", () =>
{
    budynekService.DodajBudynek(budynek);

    Sprawdz(
        budynekService.PobierzWszystkieBudynki().Count == 1,
        "Nie dodano budynku.");
});

Test("Pobieranie budynku", () =>
{
    var wynik = budynekService.PobierzBudynek(1);

    Sprawdz(wynik != null, "Nie znaleziono budynku.");
    Sprawdz(wynik?.Nazwa == "Budynek A", "Błędna nazwa.");
});

Test("Edycja budynku", () =>
{
    budynekService.EdytujBudynek(new Budynek
    {
        Id = 1,
        Nazwa = "Budynek Informatyki",
        Adres = "ul. Akademicka 1"
    });

    Sprawdz(
        budynekService.PobierzBudynek(1)?.Nazwa
            == "Budynek Informatyki",
        "Nie zmieniono nazwy.");
});

Test("Odrzucenie pustej nazwy budynku", () =>
{
    OczekujWyjatku<ArgumentException>(() =>
        budynekService.DodajBudynek(new Budynek
        {
            Id = 2,
            Nazwa = "",
            Adres = "Test"
        }));
});

Test("Odrzucenie zduplikowanej nazwy budynku", () =>
{
    OczekujWyjatku<InvalidOperationException>(() =>
        budynekService.DodajBudynek(new Budynek
        {
            Id = 2,
            Nazwa = "  budynek informatyki ",
            Adres = "ul. Testowa 2"
        }));
});

Test("Wyszukiwanie budynków po nazwie i adresie", () =>
{
    var poNazwie = budynekService.ZnajdzBudynki("informatyki");
    var poAdresie = budynekService.ZnajdzBudynki("akademicka");

    Sprawdz(poNazwie.Count == 1, "Nie znaleziono budynku po nazwie.");
    Sprawdz(poAdresie.Count == 1, "Nie znaleziono budynku po adresie.");
});

Test("Odrzucenie zbyt długiego adresu budynku", () =>
{
    OczekujWyjatku<ArgumentException>(() =>
        budynekService.DodajBudynek(new Budynek
        {
            Id = 2,
            Nazwa = "Budynek B",
            Adres = new string('A', BudynekService.MaksymalnaDlugoscAdresu + 1)
        }));
});

// =======================================
// 2. SALE
// =======================================

Sekcja("SALA SERVICE");

var sala = new Sala
{
    Id = 1,
    Numer = "101",
    Pojemnosc = 30,
    BudynekId = 1,
    CzyAktywna = true
};

Test("Dodawanie sali", () =>
{
    salaService.DodajSale(sala);

    Sprawdz(
        salaService.PobierzWszystkieSale().Count == 1,
        "Nie dodano sali.");
});

Test("Odrzucenie sali bez budynku", () =>
{
    OczekujWyjatku<InvalidOperationException>(() =>
        salaService.DodajSale(new Sala
        {
            Id = 2,
            Numer = "102",
            Pojemnosc = 20,
            BudynekId = 999
        }));
});

Test("Odrzucenie nieprawidłowej pojemności", () =>
{
    OczekujWyjatku<ArgumentException>(() =>
        salaService.DodajSale(new Sala
        {
            Id = 2,
            Numer = "102",
            Pojemnosc = -5,
            BudynekId = 1
        }));
});

Test("Edycja sali", () =>
{
    salaService.EdytujSale(new Sala
    {
        Id = 1,
        Numer = "101",
        Pojemnosc = 40,
        BudynekId = 1
    });

    Sprawdz(
        salaService.PobierzSale(1)?.Pojemnosc == 40,
        "Nie zmieniono pojemności.");
});

Test("Odrzucenie zduplikowanego numeru sali w budynku", () =>
{
    OczekujWyjatku<InvalidOperationException>(() =>
        salaService.DodajSale(new Sala
        {
            Id = 2,
            Numer = " 101 ",
            Pojemnosc = 20,
            BudynekId = 1
        }));
});

Test("Wyszukiwanie sal po numerze i pojemności", () =>
{
    var wynik = salaService.ZnajdzSale("10", 1, 30, true);

    Sprawdz(wynik.Count == 1 && wynik[0].Id == 1,
        "Nie znaleziono sali według filtrów.");
});

Test("Pobieranie sal budynku", () =>
{
    var sale = budynekService.PobierzSaleBudynku(1);

    Sprawdz(sale.Count == 1, "Nie znaleziono sali.");
});

Test("Blokowanie usuwania budynku z salami", () =>
{
    OczekujWyjatku<InvalidOperationException>(() =>
        budynekService.UsunBudynek(1));
});

// =======================================
// 3. UZYTKOWNICY
// =======================================

Sekcja("UZYTKOWNIK SERVICE");

var prowadzacy = new Prowadzacy
{
    Id = 1,
    Imie = "Jan",
    Nazwisko = "Kowalski",
    Email = "jan@example.com",
    CzyAktywny = true
};

Test("Dodawanie użytkownika", () =>
{
    uzytkownikService.DodajUzytkownika(prowadzacy);

    Sprawdz(
        uzytkownikService.PobierzWszystkichUzytkownikow()
            .Count == 1,
        "Nie dodano użytkownika.");
});

Test("Odrzucenie zduplikowanego emaila", () =>
{
    OczekujWyjatku<InvalidOperationException>(() =>
        uzytkownikService.DodajUzytkownika(new Prowadzacy
        {
            Id = 2,
            Imie = "Adam",
            Nazwisko = "Nowak",
            Email = "JAN@example.com"
        }));
});

Test("Wyszukiwanie po nazwisku", () =>
{
    var wynik = uzytkownikService.ZnajdzPoNazwisku("kow");

    Sprawdz(wynik.Count == 1, "Nie znaleziono użytkownika.");
});

Test("Normalizacja emaila i wyszukiwanie wielokryterialne", () =>
{
    Sprawdz(prowadzacy.Email == "jan@example.com",
        "Email nie został znormalizowany.");

    var wynik = uzytkownikService.ZnajdzUzytkownikow(
        email: "JAN@EXAMPLE.COM", rola: "Prowadzacy", tylkoAktywni: true);

    Sprawdz(wynik.Count == 1 && wynik[0].Id == 1,
        "Niepoprawne wyszukiwanie wielokryterialne.");
});

Test("Odrzucenie niepoprawnego emaila", () =>
{
    OczekujWyjatku<ArgumentException>(() =>
        uzytkownikService.DodajUzytkownika(new Prowadzacy
        {
            Id = 3,
            Imie = "Test",
            Nazwisko = "Błędny",
            Email = "niepoprawny-email"
        }));
});

Test("Dodawanie drugiego aktywnego użytkownika", () =>
{
    uzytkownikService.DodajUzytkownika(new Prowadzacy
    {
        Id = 2,
        Imie = "Adam",
        Nazwisko = "Nowak",
        Email = "adam@example.com",
        CzyAktywny = true
    });

    Sprawdz(uzytkownikService.PobierzUzytkownika(2)?.CzyAktywny == true,
        "Nie dodano drugiego użytkownika.");
});

Test("Dezaktywacja i ponowna aktywacja użytkownika", () =>
{
    uzytkownikService.DezaktywujUzytkownika(2);
    Sprawdz(uzytkownikService.PobierzUzytkownika(2)?.CzyAktywny == false,
        "Nie dezaktywowano użytkownika.");

    uzytkownikService.AktywujUzytkownika(2);
    Sprawdz(uzytkownikService.PobierzUzytkownika(2)?.CzyAktywny == true,
        "Nie aktywowano ponownie użytkownika.");
});

Test("Zmiana roli użytkownika", () =>
{
    uzytkownikService.ZmienRole(2, "Administrator");

    Sprawdz(uzytkownikService.PobierzUzytkownika(2) is Administrator,
        "Nie zmieniono roli użytkownika.");
});

// =======================================
// 4. WYPOSAZENIE
// =======================================

Sekcja("WYPOSAZENIE SERVICE");

var projektor = new Wyposazenie
{
    Id = 1,
    Nazwa = "Projektor",
    Opis = "Projektor multimedialny"
};

Test("Dodawanie wyposażenia", () =>
{
    wyposazenieService.DodajWyposazenie(projektor);

    Sprawdz(
        wyposazenieService.PobierzWszystkieWyposazenia()
            .Count == 1,
        "Nie dodano wyposażenia.");
});

Test("Odrzucenie zduplikowanej nazwy wyposażenia", () =>
{
    OczekujWyjatku<InvalidOperationException>(() =>
        wyposazenieService.DodajWyposazenie(new Wyposazenie
        {
            Id = 2,
            Nazwa = "  projektor ",
            Opis = "Duplikat"
        }));
});

Test("Przypisanie wyposażenia do sali", () =>
{
    wyposazenieService.DodajWyposazenieDoSali(1, 1, 2);

    var wynik = wyposazenieService.PobierzWyposazenieSali(1);

    Sprawdz(
        wynik.Count == 1 && wynik[0].Ilosc == 2,
        "Nie przypisano wyposażenia.");
});

Test("Zmiana ilości wyposażenia w sali", () =>
{
    wyposazenieService.ZmienIloscWyposazeniaWSali(1, 1, 3);

    Sprawdz(
        wyposazenieService.PobierzWyposazenieSali(1)[0].Ilosc == 3,
        "Nie zmieniono ilości wyposażenia.");
});

Test("Wyszukiwanie sal po wymaganym wyposażeniu", () =>
{
    var wynik = wyposazenieService.ZnajdzSalePoWyposazeniu(
        new Dictionary<int, int> { [1] = 3 });

    Sprawdz(wynik.Count == 1 && wynik[0].Id == 1,
        "Nie znaleziono sali z wymaganym wyposażeniem.");
});

Test("Odrzucenie nieprawidłowej ilości wyposażenia", () =>
{
    OczekujWyjatku<ArgumentOutOfRangeException>(() =>
        wyposazenieService.ZmienIloscWyposazeniaWSali(1, 1, 0));
});

Test("Wyszukiwanie wolnej sali z wymaganym wyposażeniem", () =>
{
    var wynik = salaService.ZnajdzWolneSale(
        od: new DateTime(2026, 12, 1, 10, 0, 0),
        doDaty: new DateTime(2026, 12, 1, 12, 0, 0),
        pojemnosc: 20,
        budynekId: 1,
        wymaganeWyposazenie: new Dictionary<int, int> { [1] = 2 });

    Sprawdz(wynik.Count == 1, "Nie znaleziono sali z wymaganym wyposażeniem.");
});

Test("Odrzucenie ponownego przypisania", () =>
{
    OczekujWyjatku<InvalidOperationException>(() =>
        wyposazenieService.DodajWyposazenieDoSali(1, 1, 1));
});

Test("Blokowanie usuwania przypisanego wyposażenia", () =>
{
    OczekujWyjatku<InvalidOperationException>(() =>
        wyposazenieService.UsunWyposazenie(1));
});

// =======================================
// 5. REZERWACJE
// =======================================

Sekcja("REZERWACJA SERVICE");

DateTime data = new DateTime(2026, 11, 20);

var rezerwacja1 = new Rezerwacja
{
    Id = 1,
    SalaId = 1,
    UzytkownikId = 1,
    DataOd = data.AddHours(10),
    DataDo = data.AddHours(12),
    Cel = "Wykład z programowania"
};

Test("Tworzenie rezerwacji", () =>
{
    rezerwacjaService.UtworzRezerwacje(rezerwacja1);

    Sprawdz(
        rezerwacjaService.PobierzRezerwacje(1)?.Status
            == StatusRezerwacji.Aktywna,
        "Rezerwacja nie jest aktywna.");
});

Test("Zapisywanie historii utworzenia rezerwacji", () =>
{
    var historia = unitOfWork.HistoriaRezerwacji.GetAll();

    Sprawdz(historia.Count == 1, "Nie zapisano historii utworzenia.");
    Sprawdz(historia[0].RezerwacjaId == 1
        && historia[0].RodzajOperacji == "UTWORZENIE"
        && historia[0].UzytkownikId == 1,
        "Historia utworzenia ma niepoprawne dane.");
});

Test("Blokowanie zmniejszenia pojemności sali z rezerwacją", () =>
{
    OczekujWyjatku<InvalidOperationException>(() =>
        salaService.EdytujSale(new Sala
        {
            Id = 1,
            Numer = "101",
            Pojemnosc = 20,
            BudynekId = 1
        }));
});

var rezerwacja2 = new Rezerwacja
{
    Id = 2,
    SalaId = 1,
    UzytkownikId = 1,
    DataOd = data.AddHours(11),
    DataDo = data.AddHours(13),
    Cel = "Ćwiczenia"
};

Test("Wykrywanie konfliktu rezerwacji", () =>
{
    Sprawdz(
        rezerwacjaService.SprawdzKonflikt(
            1, data.AddHours(11), data.AddHours(13)),
        "Nie wykryto konfliktu.");
});

Test("Odrzucenie kolidującej rezerwacji", () =>
{
    OczekujWyjatku<InvalidOperationException>(() =>
        rezerwacjaService.UtworzRezerwacje(rezerwacja2));

    Sprawdz(
        rezerwacjaService.PobierzRezerwacje(2) == null,
        "Kolidująca rezerwacja została zapisana.");
});

Test("Odrzucenie niepoprawnego terminu", () =>
{
    OczekujWyjatku<ArgumentException>(() =>
        rezerwacjaService.SprawdzKonflikt(
            1, data.AddHours(15), data.AddHours(10)));
});

Test("Wyszukiwanie wolnych sal", () =>
{
    var wynik = salaService.ZnajdzWolneSale(
        data.AddHours(11), data.AddHours(12), 20);

    Sprawdz(wynik.Count == 0, "Zajęta sala jest dostępna.");
});

Test("Edycja terminu własnej rezerwacji", () =>
{
    rezerwacjaService.EdytujRezerwacje(new Rezerwacja
    {
        Id = 1,
        SalaId = 1,
        UzytkownikId = 1,
        DataOd = data.AddHours(9),
        DataDo = data.AddHours(11),
        Cel = "Nowy termin wykładu"
    });

    var wynik = rezerwacjaService.PobierzRezerwacje(1);

    Sprawdz(
        wynik?.DataOd == data.AddHours(9),
        "Nie zmieniono terminu.");

    Sprawdz(
        wynik?.Cel == "Nowy termin wykładu",
        "Nie zmieniono celu.");
});

Test("Zapisywanie historii edycji rezerwacji", () =>
{
    Sprawdz(
        unitOfWork.HistoriaRezerwacji.GetAll()
            .Count(h => h.RezerwacjaId == 1 && h.RodzajOperacji == "EDYCJA") == 1,
        "Nie zapisano historii edycji.");
});

Test("Zmiana użytkownika rezerwacji", () =>
{
    rezerwacjaService.EdytujRezerwacje(new Rezerwacja
    {
        Id = 1,
        SalaId = 1,
        UzytkownikId = 2,
        DataOd = data.AddHours(9),
        DataDo = data.AddHours(11),
        Cel = "Rezerwacja przekazana"
    });

    Sprawdz(rezerwacjaService.PobierzRezerwacje(1)?.UzytkownikId == 2,
        "Nie zmieniono użytkownika rezerwacji.");
});

Test("Historia zmiany użytkownika rezerwacji", () =>
{
    Sprawdz(
        unitOfWork.HistoriaRezerwacji.GetAll()
            .Count(h => h.RezerwacjaId == 1 && h.RodzajOperacji == "EDYCJA") == 2,
        "Nie zapisano historii zmiany użytkownika.");
});

Test("Anulowanie rezerwacji", () =>
{
    rezerwacjaService.AnulujRezerwacje(1);

    Sprawdz(
        rezerwacjaService.PobierzRezerwacje(1)?.Status
            == StatusRezerwacji.Anulowana,
        "Nie anulowano rezerwacji.");
});

Test("Zapisywanie historii anulowania rezerwacji", () =>
{
    Sprawdz(
        unitOfWork.HistoriaRezerwacji.GetAll()
            .Count(h => h.RezerwacjaId == 1 && h.RodzajOperacji == "ANULOWANIE") == 1,
        "Nie zapisano historii anulowania.");
});

Test("Blokowanie ponownego anulowania", () =>
{
    OczekujWyjatku<InvalidOperationException>(() =>
        rezerwacjaService.AnulujRezerwacje(1));
});

Test("Ponowne wykorzystanie sali po anulowaniu", () =>
{
    rezerwacjaService.UtworzRezerwacje(rezerwacja2);

    Sprawdz(
        rezerwacjaService.PobierzRezerwacje(2)?.Status
            == StatusRezerwacji.Aktywna,
        "Nie udało się utworzyć rezerwacji.");
});

// =======================================
// 6. HARMONOGRAM
// =======================================

Sekcja("HARMONOGRAM SERVICE");

Test("Harmonogram dzienny", () =>
{
    var wynik = harmonogramService.PobierzDzienny(data);

    Sprawdz(wynik.Count == 1, "Błędny harmonogram dzienny.");
    Sprawdz(wynik[0].Id == 2, "Niepoprawna rezerwacja.");
});

Test("Harmonogram tygodniowy", () =>
{
    var wynik = harmonogramService.PobierzTygodniowy(data);

    Sprawdz(wynik.Count == 1, "Błędny harmonogram tygodniowy.");
});

Test("Harmonogram sali", () =>
{
    var wynik = harmonogramService.PobierzDlaSali(1);

    Sprawdz(
        wynik.Count == 1 && wynik[0].Id == 2,
        "Niepoprawny harmonogram sali.");
});

Test("Harmonogram użytkownika", () =>
{
    var wynik = harmonogramService.PobierzDlaUzytkownika(1);

    Sprawdz(
        wynik.Count == 1 && wynik[0].Id == 2,
        "Niepoprawny harmonogram użytkownika.");
});

Test("Filtrowanie harmonogramu według budynku", () =>
{
    var wynik = harmonogramService.PobierzDzienny(data, budynekId: 1);

    Sprawdz(wynik.Count == 1 && wynik[0].Id == 2,
        "Niepoprawne filtrowanie harmonogramu według budynku.");
});

Test("Harmonogram sali w wybranym dniu i tygodniu", () =>
{
    var dzienny = harmonogramService.PobierzDlaSaliDzien(1, data);
    var tygodniowy = harmonogramService.PobierzDlaSaliTydzien(1, data);

    Sprawdz(dzienny.Count == 1 && dzienny[0].Id == 2,
        "Niepoprawny harmonogram dnia sali.");
    Sprawdz(tygodniowy.Count == 1 && tygodniowy[0].Id == 2,
        "Niepoprawny harmonogram tygodnia sali.");
});

Test("Historia anulowanych rezerwacji", () =>
{
    var wynik = harmonogramService.PobierzHistorieAnulowanych(
        budynekId: 1, salaId: 1, uzytkownikId: 2);

    Sprawdz(wynik.Count == 1 && wynik[0].Id == 1,
        "Niepoprawna historia anulowanych rezerwacji.");
});

Test("Sortowanie malejące i paginacja harmonogramu", () =>
{
    var wynik = harmonogramService.PobierzDlaSali(
        1, numerStrony: 1, rozmiarStrony: 1, malejaco: true);

    Sprawdz(wynik.Count == 1 && wynik[0].Id == 2,
        "Niepoprawne sortowanie lub paginacja.");
});

Test("Rezerwacja przechodząca przez północ", () =>
{
    rezerwacjaService.UtworzRezerwacje(new Rezerwacja
    {
        Id = 3,
        SalaId = 1,
        UzytkownikId = 2,
        DataOd = data.AddDays(1).AddHours(23),
        DataDo = data.AddDays(2).AddHours(1),
        Cel = "Wydarzenie nocne"
    });

    var wynik = harmonogramService.PobierzDzienny(data.AddDays(2));

    Sprawdz(wynik.Count == 1 && wynik[0].Id == 3,
        "Nie znaleziono rezerwacji przechodzącej przez północ.");
});

Test("Granica tygodnia", () =>
{
    var tydzienPoprzedni = harmonogramService.PobierzTygodniowy(data);
    var tydzienNastepny = harmonogramService.PobierzTygodniowy(data.AddDays(7));

    Sprawdz(tydzienPoprzedni.Count == 2,
        "Rezerwacja nocna nie znajduje się w poprawnym tygodniu.");
    Sprawdz(tydzienNastepny.Count == 0,
        "Rezerwacja została przypisana do niepoprawnego tygodnia.");
});

// =======================================
// 7. OCHRONA DANYCH
// =======================================

Sekcja("OCHRONA DANYCH");

Test("Blokowanie usunięcia sali z rezerwacją", () =>
{
    OczekujWyjatku<InvalidOperationException>(() =>
        salaService.UsunSale(1));
});

Test("Blokowanie usunięcia użytkownika z rezerwacjami", () =>
{
    OczekujWyjatku<InvalidOperationException>(() =>
        uzytkownikService.UsunUzytkownika(1));
});

Test("Dezaktywowanie użytkownika", () =>
{
    uzytkownikService.DezaktywujUzytkownika(1);

    Sprawdz(
        uzytkownikService.PobierzUzytkownika(1)?
            .CzyAktywny == false,
        "Użytkownik nadal jest aktywny.");
});

Test("Dezaktywowanie sali", () =>
{
    salaService.DezaktywujSale(1);

    Sprawdz(
        salaService.PobierzSale(1)?.CzyAktywna == false,
        "Sala nadal jest aktywna.");
});

Test("Usuwanie wyposażenia z sali", () =>
{
    wyposazenieService.UsunWyposazenieZSali(1, 1);

    Sprawdz(
        wyposazenieService.PobierzWyposazenieSali(1)
            .Count == 0,
        "Wyposażenie nadal jest przypisane.");
});

Test("Usuwanie nieprzypisanego wyposażenia", () =>
{
    wyposazenieService.UsunWyposazenie(1);

    Sprawdz(
        wyposazenieService.PobierzWyposazenie(1) == null,
        "Wyposażenie nie zostało usunięte.");
});

// =======================================
// PODSUMOWANIE
// =======================================

Sekcja("PODSUMOWANIE");

Console.WriteLine($"Zaliczone: {zaliczone}");
Console.WriteLine($"Niezaliczone: {niezaliczone}");
Console.WriteLine($"Łącznie: {zaliczone + niezaliczone}");

if (niezaliczone == 0)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("WSZYSTKIE TESTY ZALICZONE!");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("NIEKTÓRE TESTY NIE POWIODŁY SIĘ!");
}

Console.ResetColor();
