using DAL;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Model;

namespace UnitTesting.RepositoryTests;

public class ZasobRepositoryTests : IDisposable
{
    private readonly DbContextOptions<DbSerwis> _options;
    private readonly DbSerwis _context;

    public ZasobRepositoryTests()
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
        var zasob1 = new Zasob
        {
            ZasobId = 1,
            Nazwa = "Zasob 1",
            Ilosc = 10,
            PowiazaneZamowienia = new List<ZamowienieZasob>()
        };

        var zasob2 = new Zasob
        {
            ZasobId = 2,
            Nazwa = "Zasob 2",
            Ilosc = 5,
            PowiazaneZamowienia = new List<ZamowienieZasob>()
        };

        _context.Zasoby.AddRange(zasob1, zasob2);
        _context.SaveChanges();
    }
    
    [Fact]
    public void ZasobPobierzWszystkie_Test()
    {
        var repository = new ZasobRepository(_context);
        var result = repository.PobierzWszystkie().ToList();

        result.Should().HaveCount(2);
        result.Should().AllBeOfType<Zasob>();
    }

    [Fact]
    public void ZasobPobierzPoId_Test()
    {
        var repository = new ZasobRepository(_context);
        var result = repository.PobierzPoId(1);

        result.Should().NotBeNull();
        result.Nazwa.Should().Be("Zasob 1");
    }

    [Fact]
    public void ZasobPobierzPoId_ZasobNieIstnieje_Test()
    {
        var repository = new ZasobRepository(_context);
        var result = repository.PobierzPoId(int.MinValue);

        result.Should().BeNull();
    }
    
    [Fact]
    public void ZasobDodaj_Test()
    {
        var nowyZasob = new Zasob
        {
            ZasobId = 3,
            Nazwa = "Zasob 3",
            Ilosc = 15,
            PowiazaneZamowienia = new List<ZamowienieZasob>()
        };
        
        var repository = new ZasobRepository(_context);

        repository.Dodaj(nowyZasob);
        repository.Zapisz();

        var result = repository.PobierzPoId(3);
        result.Should().NotBeNull();
        result.Nazwa.Should().Be("Zasob 3");
    }

    [Fact]
    public void ZasobDodaj_PustyZasob_Test()
    {
        var repository = new ZasobRepository(_context);

        Action act = () =>
            repository.Dodaj(null);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void ZasobUsun_Test()
    {
        var repository = new ZasobRepository(_context);
        repository.Usun(1);
        repository.Zapisz();

        var result = repository.PobierzPoId(1);
        result.Should().BeNull();
    }

    [Fact]
    public void ZasobUsun_PustyZasob_Test()
    {
        var repository = new ZasobRepository(_context);
        int count = repository.PobierzWszystkie().Count();

        Action act = () =>
            repository.Usun(int.MinValue);

        act.Should().NotThrow<ArgumentNullException>();
        repository.PobierzWszystkie().Should().HaveCount(count);
    }

    [Fact]
    public void ZasobAktualizuj_Test()
    {
        var repository = new ZasobRepository(_context);
        var zasob = repository.PobierzPoId(2);
        zasob.Nazwa = "Zasob 2 nowy";

        repository.Aktualizuj(zasob);
        repository.Zapisz();

        var result = repository.PobierzPoId(2);
        result.Nazwa.Should().Be("Zasob 2 nowy");
    }

    [Fact]
    public void ZasobAktualizuj_PustyZasob_Test()
    {
        var repository = new ZasobRepository(_context);

        Action act = () =>
            repository.Aktualizuj(null);

        act.Should().Throw<ArgumentNullException>();
    }
}