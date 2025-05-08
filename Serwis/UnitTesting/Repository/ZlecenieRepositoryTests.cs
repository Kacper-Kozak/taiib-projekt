using DAL;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Model;

namespace UnitTesting.Repository;

public class ZlecenieRepositoryTests : IDisposable
{
    private readonly DbContextOptions<DbSerwis> _options;
    private readonly DbSerwis _context;

    public ZlecenieRepositoryTests()
    {
        _options = new DbContextOptionsBuilder<DbSerwis>()
            .UseInMemoryDatabase(databaseName: "ZlecenieMockDbContext")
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
                Nazwa = "User 1"
            },
            Wykonawca = new Uzytkownik()
            {
                Nazwa = "User 2"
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
                Nazwa = "User 3"
            },
            Wykonawca = new Uzytkownik()
            {
                Nazwa = "User 4"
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

        result.Should().NotBeNull();
    }
    
    [Fact]
    public void ZleceniePobierzPoId_Test()
    {
        var repository = new ZlecenieRepository(_context);
        var result = repository.PobierzPoId(1);

        result.Should().NotBeNull();
    }

    [Fact]
    public void ZleceniePobierzPoIdNieMaTakiego_Test()
    {
        var repository = new ZlecenieRepository(_context);
        var result = repository.PobierzPoId(999);

        result.Should().BeNull();
    }
    
    [Fact]
    public void ZlecenieUsun_Test()
    {
        var repository = new ZlecenieRepository(_context);
        repository.Usun(1);
        repository.Zapisz();
        var result = repository.PobierzPoId(1);

        result.Should().BeNull();
    }

    // [Fact]
    // public void ZlecenieAktualizuj_Test()
    // {
    //     var zlecenieNowe = new Zlecenie
    //     {
    //         ZlecenieId = 2,
    //         Opis = "Opis1234",
    //     };
    //     
    //     var repository = new ZlecenieRepository(_context);
    //
    //     repository.Aktualizuj(zlecenieNowe);
    //     repository.Zapisz();
    //     
    //     var result = repository.PobierzPoId(2);
    //     result.Opis.Should().Be("Opis1234");
    // }
}