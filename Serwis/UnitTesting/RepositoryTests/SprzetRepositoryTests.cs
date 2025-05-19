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
        public void SprzetPobierzWszystkie_Test()
        {
            var repository = new SprzetRepository(_context);
            var result = repository.PobierzWszystkie().ToList();

            result.Should().HaveCount(2);
            result.Should().AllBeOfType<Sprzet>();
        }

        [Fact]
        public void SprzetPobierzPoId_Test()
        {
            var repository = new SprzetRepository(_context);
            var result = repository.PobierzPoId(1);

            result.Should().NotBeNull();
            result.Nazwa.Should().Be("Laptop");
        }

        [Fact]
        public void SprzetPobierzPoId_NieIstnieje_Test()
        {
            var repository = new SprzetRepository(_context);
            var result = repository.PobierzPoId(int.MinValue);

            result.Should().BeNull();
        }

        [Fact]
        public void SprzetPobierzPoNrSeryjnym_Test()
        {
            var repository = new SprzetRepository(_context);
            var result = repository.PobierzPoNrSeryjnym("XYZ789");

            result.Should().NotBeNull();
            result.Nazwa.Should().Be("Monitor");
        }

        [Fact]
        public void SprzetPobierzPoNrSeryjnym_NieIstnieje_Test()
        {
            var repository = new SprzetRepository(_context);
            var result = repository.PobierzPoNrSeryjnym("");

            result.Should().BeNull();
        }

        [Fact]
        public void SprzetDodaj_Test()
        {
            var nowySprzet = new Sprzet
            {
                SprzetId = 3,
                Nazwa = "Projektor",
                NrSeryjny = "PROJ2025",
                Typ = "typ"
            };

            var repository = new SprzetRepository(_context);
            repository.Dodaj(nowySprzet);
            repository.Zapisz();

            var result = repository.PobierzPoId(3);
            result.Should().NotBeNull();
            result.Nazwa.Should().Be("Projektor");
        }

        [Fact]
        public void SprzetDodaj_PustySprzet_Test()
        {
            var repo = new SprzetRepository(_context);

            Action act = () =>
                repo.Dodaj(null);

            act.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public void SprzetUsun_Test()
        {
            var repository = new SprzetRepository(_context);
            repository.Usun(1);
            repository.Zapisz();

            var result = repository.PobierzPoId(1);
            result.Should().BeNull();
        }

        [Fact]
        public void SprzetUsun_PustySprzet_Test()
        {
            var repo = new SprzetRepository(_context);
            int count = repo.PobierzWszystkie().Count();

            Action act = () =>
                repo.Usun(int.MinValue);

            act.Should().NotThrow<ArgumentNullException>();
            repo.PobierzWszystkie().Should().HaveCount(count);
        }

        [Fact]
        public void SprzetAktualizuj_Test()
        {
            var repository = new SprzetRepository(_context);
            var sprzet = repository.PobierzPoId(2);
            sprzet.Nazwa = "Nowy Monitor";

            repository.Aktualizuj(sprzet);
            repository.Zapisz();

            var result = repository.PobierzPoId(2);
            result.Nazwa.Should().Be("Nowy Monitor");
        }

        [Fact]
        public void SprzetAktualizu_PustySprzet_Test()
        {
            var repo = new SprzetRepository(_context);

            Action act = () =>
                repo.Aktualizuj(null);

            act.Should().Throw<ArgumentNullException>();
        }
    }
}
