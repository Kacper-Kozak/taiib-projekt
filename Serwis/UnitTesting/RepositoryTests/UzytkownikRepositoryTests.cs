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
        public async void UzytkownikPobierzWszystkich_Test()
        {
            var repo = new UzytkownikRepository(_context);
            var result = (await repo.PobierzWszystkich()).ToList();

            result.Should().HaveCount(2);
            result.Select(u => u.Nazwa).Should().Contain(["JanKowalski2003", "Szef2137"]);
        }

        [Fact]
        public async void UzytkownikPobierzPoId_Test()
        {
            var repo = new UzytkownikRepository(_context);
            var uzytkownik = await repo.PobierzPoId(1);

            uzytkownik.Should().NotBeNull();
            uzytkownik.Nazwa.Should().Be("JanKowalski2003");
            uzytkownik.Rola.Should().Be(RolaUzytkownika.Klient);
        }

        [Fact]
        public async void UzytkownikPobierzPoId_UzytkownikNieIstnieje_Test()
        {
            var repo = new UzytkownikRepository(_context);
            var uzytkownik = await repo.PobierzPoId(int.MinValue);

            uzytkownik.Should().BeNull();
        }

        [Fact]
        public async void UzytkownikDodaj_Test()
        {
            var repo = new UzytkownikRepository(_context);
            var nowy = new Uzytkownik
            {
                UzytkownikId = 3,
                Nazwa = "Nowy użytkownik",
                Haslo = "nowehaslo", // Dodane hasło
                Rola = RolaUzytkownika.Klient
            };

            await repo.Dodaj(nowy);
            await repo.Zapisz();

            var result = await repo.PobierzPoId(3);
            result.Should().NotBeNull();
            result.Nazwa.Should().Be("Nowy użytkownik");
            var uzytkownicy = await repo.PobierzWszystkich();
            uzytkownicy.Should().HaveCount(3);
        }

        [Fact]
        public async void UzytkownikDodaj_PustyUzytkownik_Test()
        {
            var repo = new UzytkownikRepository(_context);

            Func<Task> act = async () =>
                await repo.Dodaj(null);

            await act.Should().ThrowAsync<ArgumentNullException>();
            var uzytkownicy = await repo.PobierzWszystkich();
            uzytkownicy.Should().HaveCount(2);
        }

        [Fact]
        public async void UzytkownikUsun_Test()
        {
            var repo = new UzytkownikRepository(_context);
            await repo.Usun(1);
            await repo.Zapisz();

            var result = await repo.PobierzPoId(1);

            result.Should().BeNull();
        }

        [Fact]
        public async void UzytkownikUsun_PustyUzytkownik_Test()
        {
            var repo = new UzytkownikRepository(_context);
            int count = (await repo.PobierzWszystkich()).Count();

            Func<Task> act = async () =>
                await repo.Usun(int.MinValue);

            await act.Should().NotThrowAsync<ArgumentNullException>();
            var uzytkownicy = await repo.PobierzWszystkich();
            uzytkownicy.Should().HaveCount(count);
        }

        [Fact]
        public async void UzytkownikAktualizuj_Test()
        {
            var repo = new UzytkownikRepository(_context);
            var uzytkownik = await repo.PobierzPoId(2);
            uzytkownik.Should().NotBeNull();
            uzytkownik.Nazwa = "Zaktualizowany użytkownik";

            await repo.Aktualizuj(uzytkownik);
            await repo.Zapisz();

            var result = await repo.PobierzPoId(2);
            result.Should().NotBeNull();
            result.Nazwa.Should().Be("Zaktualizowany użytkownik");
        }

        [Fact]
        public async void UzytkownikAktualizuj_PustyUzytkownik_test()
        {
            var repo = new UzytkownikRepository(_context);

            Func<Task> act = async () =>
                await repo.Aktualizuj(null);

            await act.Should().ThrowAsync<ArgumentNullException>();
        }
    }
}