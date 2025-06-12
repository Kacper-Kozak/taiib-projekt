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
    public class UzytkownikRepositoryTests : IDisposable
    {
        private readonly DbContextOptions<DbSerwis> _options;
        private readonly DbSerwis _context;

        public UzytkownikRepositoryTests()
        {
            _options = new DbContextOptionsBuilder<DbSerwis>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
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
            var u1 = new Uzytkownik
            {
                UzytkownikId = 1,
                Nazwa = "JanKowalski2003",
                Haslo = "haslo123", // Dodane hasło
                Rola = RolaUzytkownika.Klient
            };

            var u2 = new Uzytkownik
            {
                UzytkownikId = 2,
                Nazwa = "Szef2137",
                Haslo = "haslo456", // Dodane hasło
                Rola = RolaUzytkownika.Pracownik
            };

            _context.Uzytkownicy.AddRange(u1, u2);
            _context.SaveChanges();
        }

        [Fact]
        public void UzytkownikPobierzWszystkich_Test()
        {
            var repo = new UzytkownikRepository(_context);
            var result = repo.PobierzWszystkich().ToList();

            result.Should().HaveCount(2);
            result.Select(u => u.Nazwa).Should().Contain(new[] { "JanKowalski2003", "Szef2137" });
        }

        [Fact]
        public void UzytkownikPobierzPoId_Test()
        {
            var repo = new UzytkownikRepository(_context);
            var uzytkownik = repo.PobierzPoId(1);

            uzytkownik.Should().NotBeNull();
            uzytkownik.Nazwa.Should().Be("JanKowalski2003");
            uzytkownik.Rola.Should().Be(RolaUzytkownika.Klient);
        }

        [Fact]
        public void UzytkownikPobierzPoId_UzytkownikNieIstnieje_Test()
        {
            var repo = new UzytkownikRepository(_context);
            var uzytkownik = repo.PobierzPoId(int.MinValue);

            uzytkownik.Should().BeNull();
        }

        [Fact]
        public void UzytkownikDodaj_Test()
        {
            var repo = new UzytkownikRepository(_context);
            var nowy = new Uzytkownik
            {
                UzytkownikId = 3,
                Nazwa = "Nowy użytkownik",
                Haslo = "nowehaslo", // Dodane hasło
                Rola = RolaUzytkownika.Klient
            };

            repo.Dodaj(nowy);
            repo.Zapisz();

            var result = repo.PobierzPoId(3);
            result.Should().NotBeNull();
            result.Nazwa.Should().Be("Nowy użytkownik");
            repo.PobierzWszystkich().Should().HaveCount(3);
        }

        [Fact]
        public void UzytkownikDodaj_PustyUzytkownik_Test()
        {
            var repo = new UzytkownikRepository(_context);

            Action act = () =>
                repo.Dodaj(null);

            act.Should().Throw<ArgumentNullException>();
            repo.PobierzWszystkich().Should().HaveCount(2);
        }

        [Fact]
        public void UzytkownikUsun_Test()
        {
            var repo = new UzytkownikRepository(_context);
            repo.Usun(1);
            repo.Zapisz();

            var result = repo.PobierzPoId(1);

            result.Should().BeNull();
        }

        [Fact]
        public void UzytkownikUsun_PustyUzytkownik_Test()
        {
            var repo = new UzytkownikRepository(_context);
            int count = repo.PobierzWszystkich().Count();

            Action act = () =>
                repo.Usun(int.MinValue);

            act.Should().NotThrow<ArgumentNullException>();
            repo.PobierzWszystkich().Should().HaveCount(count);
        }

        [Fact]
        public void UzytkownikAktualizuj_Test()
        {
            var repo = new UzytkownikRepository(_context);
            var uzytkownik = repo.PobierzPoId(2);
            uzytkownik.Nazwa = "Zaktualizowany użytkownik";

            repo.Aktualizuj(uzytkownik);
            repo.Zapisz();

            var result = repo.PobierzPoId(2);
            result.Nazwa.Should().Be("Zaktualizowany użytkownik");
        }

        [Fact]
        public void UzytkownikAktualizuj_PustyUzytkownik_test()
        {
            var repo = new UzytkownikRepository(_context);

            Action act = () =>
                repo.Aktualizuj(null);

            act.Should().Throw<ArgumentNullException>();
        }
    }
}