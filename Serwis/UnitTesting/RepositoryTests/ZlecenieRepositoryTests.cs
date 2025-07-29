using DAL;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace UnitTesting.RepositoryTests
{
    public class ZlecenieRepositoryTests : IDisposable
    {
        private readonly DbContextOptions<DbSerwis> _options;
        private readonly DbSerwis _context;

        public ZlecenieRepositoryTests()
        {
            _options = new DbContextOptionsBuilder<DbSerwis>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            _context = new DbSerwis(_options);
            WygenerujDane();
        }

        public void Dispose() => _context.Dispose();

        private void WygenerujDane()
        {
            var zlecenie1 = new Zlecenie
            {
                ZlecenieId = 1,
                Opis = "Opis11",
                Zleceniodawca = new Uzytkownik { Nazwa = "User 1", Haslo = "haslo1", Rola = RolaUzytkownika.Klient },
                Wykonawca = new Uzytkownik { Nazwa = "User 2", Haslo = "haslo2", Rola = RolaUzytkownika.Pracownik },
                Sprzety = new List<Sprzet>
                {
                    new Sprzet { SprzetId = 1, Nazwa = "Sprzet 1", NrSeryjny = "123", Typ = "Typ 1" }
                }
            };

            var zlecenie2 = new Zlecenie
            {
                ZlecenieId = 2,
                Opis = "Opis22",
                Zleceniodawca = new Uzytkownik { Nazwa = "User 3", Haslo = "haslo3", Rola = RolaUzytkownika.Klient },
                Wykonawca = new Uzytkownik { Nazwa = "User 4", Haslo = "haslo4", Rola = RolaUzytkownika.Pracownik },
                Sprzety = new List<Sprzet>
                {
                    new Sprzet { SprzetId = 2, Nazwa = "Sprzet 2", NrSeryjny = "12456", Typ = "Typ 2" }
                }
            };

            _context.Zlecenia.AddRange(zlecenie1, zlecenie2);
            _context.SaveChanges();
        }

        [Fact]
        public async Task ZleceniePobierzWszystkie_Test()
        {
            var repository = new ZlecenieRepository(_context);
            var result = await repository.PobierzWszystkie();

            result.Should().HaveCount(2);
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task ZleceniePobierzPoId_Test()
        {
            var repository = new ZlecenieRepository(_context);
            var result = await repository.PobierzPoId(1);

            result.Should().NotBeNull();
            result.Opis.Should().Be("Opis11");
        }

        [Fact]
        public async Task ZleceniePobierzPoId_ZlecenieNieIstnieje_Test()
        {
            var repository = new ZlecenieRepository(_context);
            var result = await repository.PobierzPoId(int.MinValue);

            result.Should().BeNull();
        }

        [Fact]
        public async Task ZlecenieDodaj_Test()
        {
            var repository = new ZlecenieRepository(_context);

            var nowe = new Zlecenie
            {
                ZlecenieId = 3,
                Opis = "Dodane zlecenie",
                Zleceniodawca = new Uzytkownik { Nazwa = "Dodany u¿ytkownik 1", Haslo = "haslo5", Rola = RolaUzytkownika.Klient },
                Wykonawca = new Uzytkownik { Nazwa = "Dodany u¿ytkownik 2", Haslo = "haslo6", Rola = RolaUzytkownika.Pracownik },
                Sprzety = new List<Sprzet>
                {
                    new Sprzet { SprzetId = 3, Nazwa = "Sprzet 3", NrSeryjny = "124563233", Typ = "Typ 77" }
                }
            };

            await repository.Dodaj(nowe);
            await repository.Zapisz();

            var result = await repository.PobierzPoId(3);

            result.Should().NotBeNull();
            result.Opis.Should().Be("Dodane zlecenie");

            var all = await repository.PobierzWszystkie();
            all.Should().HaveCount(3);
        }

        [Fact]
        public async Task ZlecenieDodaj_PusteZlecenie_Test()
        {
            var repository = new ZlecenieRepository(_context);

            Func<Task> act = async () => await repository.Dodaj(null);

            await act.Should().ThrowAsync<ArgumentNullException>();

            var all = await repository.PobierzWszystkie();
            all.Should().HaveCount(2);
        }

        [Fact]
        public async Task ZlecenieUsun_Test()
        {
            var repository = new ZlecenieRepository(_context);
            await repository.Usun(1);
            await repository.Zapisz();

            var result = await repository.PobierzPoId(1);
            result.Should().BeNull();

            var all = await repository.PobierzWszystkie();
            all.Should().HaveCount(1);
        }

        [Fact]
        public async Task ZlecenieUsun_PusteZlecenie_Test()
        {
            var repository = new ZlecenieRepository(_context);
            var count = (await repository.PobierzWszystkie()).Count();

            Func<Task> act = async () => await repository.Usun(int.MinValue);

            await act.Should().NotThrowAsync<ArgumentNullException>();

            var all = await repository.PobierzWszystkie();
            all.Should().HaveCount(count);
        }

        [Fact]
        public async Task ZlecenieAktualizuj_Test()
        {
            var repository = new ZlecenieRepository(_context);
            var zlecenie = await repository.PobierzPoId(2);
            zlecenie.Should().NotBeNull();
            zlecenie.Opis = "Opis1234";

            await repository.Aktualizuj(zlecenie);
            await repository.Zapisz();

            var result = await repository.PobierzPoId(2);
            result.Should().NotBeNull();
            result.Opis.Should().Be("Opis1234");
        }

        [Fact]
        public async Task ZlecenieAktualizuj_PusteZlecenie_Test()
        {
            var repository = new ZlecenieRepository(_context);

            Func<Task> act = async () => await repository.Aktualizuj(null);

            await act.Should().ThrowAsync<ArgumentNullException>();
        }
    }
}
