using DAL;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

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
    public async Task ZamowieniePobierzWszystkie_Test()
    {
        var repository = new ZamowienieRepository(_context);
        var result = (await repository.PobierzWszystkie()).ToList();

        result.Should().HaveCount(2);
        result.Should().AllBeOfType<Model.Zamowienie>();
    }

    [Fact]
    public async Task ZamowieniePobierzPoId_Test()
    {
        var repository = new ZamowienieRepository(_context);
        var result = await repository.PobierzPoId(1);

        result.Should().NotBeNull();
        result.Data.Should().Be(new DateTime(2024, 1, 1));
    }

    [Fact]
    public async Task ZamowieniePobierzPoId_ZamowienieNieIstnieje_Test()
    {
        var repository = new ZamowienieRepository(_context);
        var result = await repository.PobierzPoId(int.MinValue);

        result.Should().BeNull();
    }
    
    [Fact]
    public async Task ZamowienieDodaj_Test()
    {
        var noweZamowienie = new Model.Zamowienie()
        {
            ZamowienieId = 3,
            Data = new DateTime(2024, 3, 1),
        };
        
        var repository = new ZamowienieRepository(_context);

        await repository.Dodaj(noweZamowienie);
        await repository.Zapisz();

        var result = await repository.PobierzPoId(3);
        result.Should().NotBeNull();
        result.Data.Should().Be(new DateTime(2024, 3, 1));
    }

    [Fact]
    public async Task ZamowienieDodaj_PusteZamowienie_Test()
    {
        var repository = new ZamowienieRepository(_context);

        Func<Task> act = async () =>
            await repository.Dodaj(null);

        await act.Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact]
    public async Task ZamowienieUsun_Test()
    {
        var repository = new ZamowienieRepository(_context);
        await repository.Usun(1);
        await repository.Zapisz();

        var result = await repository.PobierzPoId(1);
        result.Should().BeNull();
    }

    [Fact]
    public async Task ZamowienieUsun_PusteZamowienie_Test()
    {
        var repository = new ZamowienieRepository(_context);
        int count = (await repository.PobierzWszystkie()).Count();

        Func<Task> act = async () =>
            await repository.Usun(int.MinValue);

        await act.Should().NotThrowAsync<ArgumentNullException>();
        (await repository.PobierzWszystkie()).Should().HaveCount(count);
    }

    [Fact]
    public async Task ZamowienieAktualizuj_Test()
    {
        var repository = new ZamowienieRepository(_context);
        var zamowienie = await repository.PobierzPoId(2);
        zamowienie.Should().NotBeNull();
        zamowienie.Data = new DateTime(2025, 1, 1);

        await repository.Aktualizuj(zamowienie);
        await repository.Zapisz();

        var result = await repository.PobierzPoId(2);
        result.Should().NotBeNull();
        result.Data.Should().Be(new DateTime(2025, 1, 1));
    }

    [Fact]
    public async Task ZamowienieAktualizuj_PusteZamowienie_Test()
    {
        var repository = new ZamowienieRepository(_context);

        Func<Task> act = async () =>
            await repository.Aktualizuj(null);

        await act.Should().ThrowAsync<ArgumentNullException>();
    }
}