using DAL;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Model;

namespace UnitTesting.RepositoryTests;

public class ZlecenieRepositoryTests : IDisposable
{
    private readonly DbContextOptions<DbSerwis> _options;
    private readonly DbSerwis _context;

    public ZlecenieRepositoryTests()
    {
        _options = new DbContextOptionsBuilder<DbSerwis>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new DbSerwis(_options);

        WygenerujDane();
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    private void WygenerujDane()
    {
        var zlecenie1 = new Zlecenie()
        {
            ZlecenieId = 1,
            Opis = "Opis11",
            Zleceniodawca = new Uzytkownik()
            {
                Nazwa = "User 1",
                Haslo = "haslo1", // Dodane has這
                Rola = RolaUzytkownika.Klient // Dodana rola
            },
            Wykonawca = new Uzytkownik()
            {
                Nazwa = "User 2",
                Haslo = "haslo2", // Dodane has這
                Rola = RolaUzytkownika.Pracownik // Dodana rola
            },
            Sprzety = new List<Sprzet>
            {
                new()
                {
                    SprzetId = 1,
                    Nazwa = "Sprzet 1",
                    NrSeryjny = "123",
                    Typ = "Typ 1"
                }
            }
        };

        var zlecenie2 = new Zlecenie
        {
            ZlecenieId = 2,
            Opis = "Opis22",
            Zleceniodawca = new Uzytkownik()
            {
                Nazwa = "User 3",
                Haslo = "haslo3", // Dodane has這
                Rola = RolaUzytkownika.Klient // Dodana rola
            },
            Wykonawca = new Uzytkownik()
            {
                Nazwa = "User 4",
                Haslo = "haslo4", // Dodane has這
                Rola = RolaUzytkownika.Pracownik // Dodana rola
            },
            Sprzety = new List<Sprzet>
            {
                new()
                {
                    SprzetId = 2,
                    Nazwa = "Sprzet 2",
                    NrSeryjny = "12456",
                    Typ = "Typ 2"
                }
            }
        };

        _context.Zlecenia.AddRange(zlecenie1, zlecenie2);
        _context.SaveChanges();
    }

    [Fact]
    public void ZleceniePobierzWszystkie_Test()
    {
        var repository = new ZlecenieRepository(_context);
        var result = repository.PobierzWszystkie();

        result.Should().HaveCount(2);
        result.Should().NotBeNull();
    }

    [Fact]
    public void ZleceniePobierzPoId_Test()
    {
        var repository = new ZlecenieRepository(_context);
        var result = repository.PobierzPoId(1);

        result.Should().NotBeNull();
        result.Opis.Should().Be("Opis11");
    }

    [Fact]
    public void ZleceniePobierzPoId_ZlecenieNieIstnieje_Test()
    {
        var repository = new ZlecenieRepository(_context);
        var result = repository.PobierzPoId(int.MinValue);

        result.Should().BeNull();
    }

    [Fact]
    public void ZlecenieDodaj_Test()
    {
        var repository = new ZlecenieRepository(_context);

        var nowe = new Zlecenie
        {
            ZlecenieId = 3,
            Opis = "Dodane zlecenie",
            Zleceniodawca = new Uzytkownik()
            {
                Nazwa = "Dodany u篡tkownik 1",
                Haslo = "haslo5", // Dodane has這
                Rola = RolaUzytkownika.Klient // Dodana rola
            },
            Wykonawca = new Uzytkownik()
            {
                Nazwa = "Dodany u篡tkownik 2",
                Haslo = "haslo6", // Dodane has這
                Rola = RolaUzytkownika.Pracownik // Dodana rola
            },
            Sprzety = new List<Sprzet>
            {
                new()
                {
                    SprzetId = 3,
                    Nazwa = "Sprzet 3",
                    NrSeryjny = "124563233",
                    Typ = "Typ 77"
                }
            }
        };

        repository.Dodaj(nowe);
        repository.Zapisz();

        var result = repository.PobierzPoId(3);

        result.Should().NotBeNull();
        result.Opis.Should().Be("Dodane zlecenie");
        repository.PobierzWszystkie().Should().HaveCount(3);
    }

    [Fact]
    public void ZlecenieDodaj_PusteZlecenie_Test()
    {
        var repository = new ZlecenieRepository(_context);

        Action act = () =>
            repository.Dodaj(null);

        act.Should().Throw<ArgumentNullException>();
        repository.PobierzWszystkie().Should().HaveCount(2);
    }

    [Fact]
    public void ZlecenieUsun_Test()
    {
        var repository = new ZlecenieRepository(_context);
        repository.Usun(1);
        repository.Zapisz();
        var result = repository.PobierzPoId(1);

        result.Should().BeNull();
        repository.PobierzWszystkie().Should().HaveCount(1);
    }

    [Fact]
    public void ZlecenieUsun_PusteZlecenie_Test()
    {
        var repository = new ZlecenieRepository(_context);
        int count = repository.PobierzWszystkie().Count();

        Action act = () =>
            repository.Usun(int.MinValue);

        act.Should().NotThrow<ArgumentNullException>();
        repository.PobierzWszystkie().Should().HaveCount(count);
    }

    [Fact]
    public void ZlecenieAktualizuj_Test()
    {
        var repository = new ZlecenieRepository(_context);

        var zlecenie = repository.PobierzPoId(2);
        zlecenie.Opis = "Opis1234";

        repository.Aktualizuj(zlecenie);
        repository.Zapisz();

        var result = repository.PobierzPoId(2);
        result.Opis.Should().Be("Opis1234");
    }

    [Fact]
    public void ZlecenieAktualizuj_PusteZlecenie_Test()
    {
        var repository = new ZlecenieRepository(_context);

        Action act = () =>
            repository.Aktualizuj(null);

        act.Should().Throw<ArgumentNullException>();
    }
}