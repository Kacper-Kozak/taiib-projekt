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
    public class WiadomoscRepositoryTests : IDisposable
    {
        private readonly DbContextOptions<DbSerwis> _options;
        private readonly DbSerwis _context;

        public WiadomoscRepositoryTests()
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
            var nadawca = new Uzytkownik
            {
                UzytkownikId = 1,
                Nazwa = "Nadawca",
                Haslo = "haslo123", // Dodane hasło
                Rola = RolaUzytkownika.Klient // Dodana rola
            };

            var adresat = new Uzytkownik
            {
                UzytkownikId = 2,
                Nazwa = "Adresat",
                Haslo = "haslo456", // Dodane hasło
                Rola = RolaUzytkownika.Klient // Dodana rola
            };

            var zlecenie = new Zlecenie
            {
                ZlecenieId = 1,
                Opis = "Zlecenie 1"
            };

            var wiadomosc1 = new Wiadomosc
            {
                WiadomoscId = 1,
                Tresc = "Testowa wiadomość 1",
                NadawcaId = 1,
                AdresatId = 2,
                ZlecenieId = 1,
                Nadawca = nadawca,
                Adresat = adresat,
                Zlecenie = zlecenie
            };

            var wiadomosc2 = new Wiadomosc
            {
                WiadomoscId = 2,
                Tresc = "Testowa wiadomość 2",
                NadawcaId = 1,
                AdresatId = 2,
                ZlecenieId = 1,
                Nadawca = nadawca,
                Adresat = adresat,
                Zlecenie = zlecenie
            };

            _context.Uzytkownicy.AddRange(nadawca, adresat);
            _context.Zlecenia.Add(zlecenie);
            _context.Wiadomosci.AddRange(wiadomosc1, wiadomosc2);
            _context.SaveChanges();
        }

        [Fact]
        public async Task WiadomoscPobierzWszystkie_Test()
        {
            var repo = new WiadomoscRepository(_context);
            var result = (await repo.PobierzWszystkie()).ToList();

            result.Should().HaveCount(2);
            result.Should().AllBeOfType<Wiadomosc>();
        }

        [Fact]
        public async Task WiadomoscPobierzPoId_Test()
        {
            var repo = new WiadomoscRepository(_context);
            var result = await repo.PobierzPoId(1);

            result.Should().NotBeNull();
            result.Tresc.Should().Be("Testowa wiadomość 1");
        }

        [Fact]
        public async Task WiadomoscPobierzPoId_WiadomoscNieIstnieje_Test()
        {
            var repo = new WiadomoscRepository(_context);
            var result = await repo.PobierzPoId(int.MinValue);

            result.Should().BeNull();
        }

        [Fact]
        public async Task WiadomoscDodaj_Test()
        {
            var repo = new WiadomoscRepository(_context);

            var nowa = new Wiadomosc
            {
                WiadomoscId = 3,
                Tresc = "Nowa wiadomość",
                NadawcaId = 1,
                AdresatId = 2,
                ZlecenieId = 1
            };

            await repo.Dodaj(nowa);
            await repo.Zapisz();

            var result = await repo.PobierzPoId(3);
            result.Should().NotBeNull();
            result.Tresc.Should().Be("Nowa wiadomość");
        }

        [Fact]
        public async Task WiadomoscDodaj_PustaWiadomosc_Test()
        {
            var repo = new WiadomoscRepository(_context);

            Func<Task> act = async () =>
                await repo.Dodaj(null);

            await act.Should().ThrowAsync<ArgumentNullException>();
        }

        [Fact]
        public async Task WiadomoscUsun_Test()
        {
            var repo = new WiadomoscRepository(_context);
            await repo.Usun(1);
            await repo.Zapisz();

            var result = await repo.PobierzPoId(1);
            result.Should().BeNull();
        }

        [Fact]
        public async Task WiadomoscUsun_PustaWiadomosc_Test()
        {
            var repo = new WiadomoscRepository(_context);
            int count = (await repo.PobierzWszystkie()).Count();

            Func<Task> act = async () =>
                await repo.Usun(int.MinValue);

            await act.Should().NotThrowAsync<ArgumentNullException>();
            (await repo.PobierzWszystkie()).Should().HaveCount(count);
        }

        [Fact]
        public async Task WiadomoscAktualizuj_Test()
        {
            var repo = new WiadomoscRepository(_context);
            var wiadomosc = await repo.PobierzPoId(2);
            wiadomosc.Should().NotBeNull();
            wiadomosc.Tresc = "Zmieniona treść";

            await repo.Aktualizuj(wiadomosc);
            await repo.Zapisz();

            var result = await repo.PobierzPoId(2);
            result.Should().NotBeNull();
            result.Tresc.Should().Be("Zmieniona treść");
        }

        [Fact]
        public async Task WiadomoscAktualizuj_PustaWiadomosc_Test()
        {
            var repo = new WiadomoscRepository(_context);

            Func<Task> act = async () =>
                await repo.Aktualizuj(null);

            await act.Should().ThrowAsync<ArgumentNullException>();
        }

        [Fact]
        public async Task WiadomoscPobierzPoNadawcy_Test()
        {
            var repo = new WiadomoscRepository(_context);
            var result = (await repo.PobierzPoNadawcy(1)).ToList();

            result.Should().HaveCount(2);
            result.Should().AllSatisfy(w => w.NadawcaId.Should().Be(1));
        }

        [Fact]
        public async Task WiadomoscPobierzPoAdresacie_Test()
        {
            var repo = new WiadomoscRepository(_context);
            var result = (await repo.PobierzPoAdresacie(2)).ToList();

            result.Should().HaveCount(2);
            result.Should().AllSatisfy(w => w.AdresatId.Should().Be(2));
        }

        [Fact]
        public async Task WiadomoscPobierzPoZleceniu_Test()
        {
            var repo = new WiadomoscRepository(_context);
            var result = (await repo.PobierzPoZleceniu(1)).ToList();

            result.Should().HaveCount(2);
            result.Should().AllSatisfy(w => w.ZlecenieId.Should().Be(1));
        }
    }
}