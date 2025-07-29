using DAL;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTesting.RepositoryTests
{
    public class SprzetRepositoryTests : IDisposable
    {
        private readonly DbContextOptions<DbSerwis> _options;
        private readonly DbSerwis _context;

        public SprzetRepositoryTests()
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
            var sprzet1 = new Sprzet
            {
                SprzetId = 1,
                Nazwa = "Laptop",
                NrSeryjny = "ABC123",
                Typ = "typ"
            };

            var sprzet2 = new Sprzet
            {
                SprzetId = 2,
                Nazwa = "Monitor",
                NrSeryjny = "XYZ789",
                Typ = "typ"
            };

            _context.Sprzety.AddRange(sprzet1, sprzet2);
            _context.SaveChanges();
        }

        [Fact]
        public async Task SprzetPobierzWszystkie_Test()
        {
            var repository = new SprzetRepository(_context);
            var result = (await repository.PobierzWszystkie()).ToList();

            result.Should().HaveCount(2);
            result.Should().AllBeOfType<Sprzet>();
        }

        [Fact]
        public async Task SprzetPobierzPoId_Test()
        {
            var repository = new SprzetRepository(_context);
            var result = await repository.PobierzPoId(1);

            result.Should().NotBeNull();
            result.Nazwa.Should().Be("Laptop");
        }

        [Fact]
        public async Task SprzetPobierzPoId_NieIstnieje_Test()
        {
            var repository = new SprzetRepository(_context);
            var result = await repository.PobierzPoId(int.MinValue);

            result.Should().BeNull();
        }

        [Fact]
        public async Task SprzetPobierzPoNrSeryjnym_Test()
        {
            var repository = new SprzetRepository(_context);
            var result = await repository.PobierzPoNrSeryjnym("XYZ789");

            result.Should().NotBeNull();
            result.Nazwa.Should().Be("Monitor");
        }

        [Fact]
        public async Task SprzetPobierzPoNrSeryjnym_NieIstnieje_Test()
        {
            var repository = new SprzetRepository(_context);
            var result = await repository.PobierzPoNrSeryjnym("");

            result.Should().BeNull();
        }

        [Fact]
        public async Task SprzetDodaj_Test()
        {
            var nowySprzet = new Sprzet
            {
                SprzetId = 3,
                Nazwa = "Projektor",
                NrSeryjny = "PROJ2025",
                Typ = "typ"
            };

            var repository = new SprzetRepository(_context);
            await repository.Dodaj(nowySprzet);
            await repository.Zapisz();

            var result = await repository.PobierzPoId(3);
            result.Should().NotBeNull();
            result.Nazwa.Should().Be("Projektor");
        }

        [Fact]
        public async Task SprzetDodaj_PustySprzet_Test()
        {
            var repo = new SprzetRepository(_context);

            Func<Task> act = async () =>
                await repo.Dodaj(null);

            await act.Should().ThrowAsync<ArgumentNullException>();
        }

        [Fact]
        public async Task SprzetUsun_Test()
        {
            var repository = new SprzetRepository(_context);
            await repository.Usun(1);
            await repository.Zapisz();

            var result = await repository.PobierzPoId(1);
            result.Should().BeNull();
        }

        [Fact]
        public async Task SprzetUsun_PustySprzet_Test()
        {
            var repo = new SprzetRepository(_context);
            int count = (await repo.PobierzWszystkie()).Count();

            Func<Task> act = async () =>
                await repo.Usun(int.MinValue);

            await act.Should().NotThrowAsync<ArgumentNullException>();
            (await repo.PobierzWszystkie()).Should().HaveCount(count);
        }

        [Fact]
        public async Task SprzetAktualizuj_Test()
        {
            var repository = new SprzetRepository(_context);
            var sprzet = await repository.PobierzPoId(2);
            sprzet.Should().NotBeNull();
            sprzet.Nazwa = "Nowy Monitor";

            await repository.Aktualizuj(sprzet);
            await repository.Zapisz();

            var result = await repository.PobierzPoId(2);
            result.Should().NotBeNull();
            result.Nazwa.Should().Be("Nowy Monitor");
        }

        [Fact]
        public async Task SprzetAktualizuj_PustySprzet_Test()
        {
            var repo = new SprzetRepository(_context);

            Func<Task> act = async () =>
                await repo.Aktualizuj(null);

            await act.Should().ThrowAsync<ArgumentNullException>();
        }
    }
}
