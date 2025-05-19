using DAL;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace UnitTesting.RepositoryTests;

public class ZamowienieRepositoryTests : IDisposable
{
    private readonly DbContextOptions<DbSerwis> _options;
    private readonly DbSerwis _context;

    public ZamowienieRepositoryTests()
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
        var zamowienie1 = new Model.Zamowienie()
        {
            ZamowienieId = 1,
            Data = new DateTime(2024, 1, 1),
            
        };

        var zamowienie2 = new Model.Zamowienie()
        {
            ZamowienieId = 2,
            Data = new DateTime(2024, 2, 1),
        };

        _context.Zamowienia.AddRange(zamowienie1, zamowienie2);
        _context.SaveChanges();
    }
    
    [Fact]
    public void ZamowieniePobierzWszystkie_Test()
    {
        var repository = new ZamowienieRepository(_context);
        var result = repository.PobierzWszystkie().ToList();

        result.Should().HaveCount(2);
        result.Should().AllBeOfType<Model.Zamowienie>();
    }

    [Fact]
    public void ZamowieniePobierzPoId_Test()
    {
        var repository = new ZamowienieRepository(_context);
        var result = repository.PobierzPoId(1);

        result.Should().NotBeNull();
        result.Data.Should().Be(new DateTime(2024, 1, 1));
    }

    [Fact]
    public void ZamowieniePobierzPoId_ZamowienieNieIstnieje_Test()
    {
        var repository = new ZamowienieRepository(_context);
        var result = repository.PobierzPoId(int.MinValue);

        result.Should().BeNull();
    }
    
    [Fact]
    public void ZamowienieDodaj_Test()
    {
        var noweZamowienie = new Model.Zamowienie()
        {
            ZamowienieId = 3,
            Data = new DateTime(2024, 3, 1),
        };
        
        var repository = new ZamowienieRepository(_context);

        repository.Dodaj(noweZamowienie);
        repository.Zapisz();

        var result = repository.PobierzPoId(3);
        result.Should().NotBeNull();
        result.Data.Should().Be(new DateTime(2024, 3, 1));
    }

    [Fact]
    public void ZamowienieDodaj_PusteZamowienie_Test()
    {
        var repository = new ZamowienieRepository(_context);

        Action act = () =>
            repository.Dodaj(null);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void ZamowienieUsun_Test()
    {
        var repository = new ZamowienieRepository(_context);
        repository.Usun(1);
        repository.Zapisz();

        var result = repository.PobierzPoId(1);
        result.Should().BeNull();
    }

    [Fact]
    public void ZamowienieUsun_PusteZamowienie_Test()
    {
        var repository = new ZamowienieRepository(_context);
        int count = repository.PobierzWszystkie().Count();

        Action act = () =>
            repository.Usun(int.MinValue);

        act.Should().NotThrow<ArgumentNullException>();
        repository.PobierzWszystkie().Should().HaveCount(count);
    }

    [Fact]
    public void ZamowienieAktualizuj_Test()
    {
        var repository = new ZamowienieRepository(_context);
        var zamowienie = repository.PobierzPoId(2);
        zamowienie.Data = new DateTime(2025, 1, 1);

        repository.Aktualizuj(zamowienie);
        repository.Zapisz();

        var result = repository.PobierzPoId(2);
        result.Data.Should().Be(new DateTime(2025, 1, 1));
    }

    [Fact]
    public void ZamowienieAktualizuj_PusteZamowienie_Test()
    {
        var repository = new ZamowienieRepository(_context);

        Action act = () =>
            repository.Aktualizuj(null);

        act.Should().Throw<ArgumentNullException>();
    }
}