using DAL;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Model;
using System.Threading.Tasks;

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
    public async Task ZasobPobierzWszystkie_Test()
    {
        var repository = new ZasobRepository(_context);
        var result = (await repository.PobierzWszystkie()).ToList();

        result.Should().HaveCount(2);
        result.Should().AllBeOfType<Zasob>();
    }

    [Fact]
    public async Task ZasobPobierzPoId_Test()
    {
        var repository = new ZasobRepository(_context);
        var result = await repository.PobierzPoId(1);

        result.Should().NotBeNull();
        result.Nazwa.Should().Be("Zasob 1");
    }

    [Fact]
    public async Task ZasobPobierzPoId_ZasobNieIstnieje_Test()
    {
        var repository = new ZasobRepository(_context);
        var result = await repository.PobierzPoId(int.MinValue);

        result.Should().BeNull();
    }
    
    [Fact]
    public async Task ZasobDodaj_Test()
    {
        var nowyZasob = new Zasob
        {
            ZasobId = 3,
            Nazwa = "Zasob 3",
            Ilosc = 15,
            PowiazaneZamowienia = new List<ZamowienieZasob>()
        };
        
        var repository = new ZasobRepository(_context);

        await repository.Dodaj(nowyZasob);
        await repository.Zapisz();

        var result = await repository.PobierzPoId(3);
        result.Should().NotBeNull();
        result.Nazwa.Should().Be("Zasob 3");
    }

    [Fact]
    public async Task ZasobDodaj_PustyZasob_Test()
    {
        var repository = new ZasobRepository(_context);

        Func<Task> act = async () =>
            await repository.Dodaj(null);

        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact]
    public async Task ZasobUsun_Test()
    {
        var repository = new ZasobRepository(_context);
        
        await repository.Usun(1);
        await repository.Zapisz();

        var result = await repository.PobierzPoId(1);
        result.Should().BeNull();
    }

    [Fact]
    public async Task ZasobUsun_PustyZasob_Test()
    {
        var repository = new ZasobRepository(_context);
        int count = (await repository.PobierzWszystkie()).Count();

        Func<Task> act = async () =>
            await repository.Usun(int.MinValue);

        await act.Should().NotThrowAsync<ArgumentNullException>();
        (await repository.PobierzWszystkie()).Should().HaveCount(count);
    }

    [Fact]
    public async Task ZasobAktualizuj_Test()
    {
        var repository = new ZasobRepository(_context);
        var zasob = await repository.PobierzPoId(2);
        zasob.Should().NotBeNull();
        zasob.Nazwa = "Zasob 2 nowy";

        await repository.Aktualizuj(zasob);
        await repository.Zapisz();

        var result = await repository.PobierzPoId(2);
        result.Should().NotBeNull();
        result.Nazwa.Should().Be("Zasob 2 nowy");
    }

    [Fact]
    public async Task ZasobAktualizuj_PustyZasob_Test()
    {
        var repository = new ZasobRepository(_context);

        Func<Task> act = async () =>
            await repository.Aktualizuj(null);

        await act.Should().ThrowAsync<ArgumentNullException>();
    }
}