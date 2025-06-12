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
        public void WiadomoscPobierzWszystkie_Test()
        {
            var repo = new WiadomoscRepository(_context);
            var result = repo.PobierzWszystkie().ToList();

            result.Should().HaveCount(2);
            result.Should().AllBeOfType<Wiadomosc>();
        }

        [Fact]
        public void WiadomoscPobierzPoId_Test()
        {
            var repo = new WiadomoscRepository(_context);
            var result = repo.PobierzPoId(1);

            result.Should().NotBeNull();
            result.Tresc.Should().Be("Testowa wiadomość 1");
        }

        [Fact]
        public void WiadomoscPobierzPoId_WiadomoscNieIstnieje_Test()
        {
            var repo = new WiadomoscRepository(_context);
            var result = repo.PobierzPoId(int.MinValue);

            result.Should().BeNull();
        }

        [Fact]
        public void WiadomoscDodaj_Test()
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

            repo.Dodaj(nowa);
            repo.Zapisz();

            var result = repo.PobierzPoId(3);
            result.Should().NotBeNull();
            result.Tresc.Should().Be("Nowa wiadomość");
        }

        [Fact]
        public void WiadomoscDodaj_PustaWiadomosc_Test()
        {
            var repo = new WiadomoscRepository(_context);

            Action act = () =>
                repo.Dodaj(null);

            act.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public void WiadomoscUsun_Test()
        {
            var repo = new WiadomoscRepository(_context);
            repo.Usun(1);
            repo.Zapisz();

            var result = repo.PobierzPoId(1);
            result.Should().BeNull();
        }

        [Fact]
        public void WiadomoscUsun_PustaWiadomosc_Test()
        {
            var repo = new WiadomoscRepository(_context);
            int count = repo.PobierzWszystkie().Count();

            Action act = () =>
                repo.Usun(int.MinValue);

            act.Should().NotThrow<ArgumentNullException>();
            repo.PobierzWszystkie().Should().HaveCount(count);
        }

        [Fact]
        public void WiadomoscAktualizuj_Test()
        {
            var repo = new WiadomoscRepository(_context);
            var wiadomosc = repo.PobierzPoId(2);
            wiadomosc.Tresc = "Zmieniona treść";

            repo.Aktualizuj(wiadomosc);
            repo.Zapisz();

            var result = repo.PobierzPoId(2);
            result.Tresc.Should().Be("Zmieniona treść");
        }

        [Fact]
        public void WiadomoscAktualizuj_PustaWiadomosc_Test()
        {
            var repo = new WiadomoscRepository(_context);

            Action act = () =>
                repo.Aktualizuj(null);

            act.Should().Throw<ArgumentNullException>();
        }

        [Fact]
        public void WiadomoscPobierzPoNadawcy_Test()
        {
            var repo = new WiadomoscRepository(_context);
            var result = repo.PobierzPoNadawcy(1).ToList();

            result.Should().HaveCount(2);
            result.Should().AllSatisfy(w => w.NadawcaId.Should().Be(1));
        }

        [Fact]
        public void WiadomoscPobierzPoAdresacie_Test()
        {
            var repo = new WiadomoscRepository(_context);
            var result = repo.PobierzPoAdresacie(2).ToList();

            result.Should().HaveCount(2);
            result.Should().AllSatisfy(w => w.AdresatId.Should().Be(2));
        }

        [Fact]
        public void WiadomoscPobierzPoZleceniu_Test()
        {
            var repo = new WiadomoscRepository(_context);
            var result = repo.PobierzPoZleceniu(1).ToList();

            result.Should().HaveCount(2);
            result.Should().AllSatisfy(w => w.ZlecenieId.Should().Be(1));
        }
    }
}