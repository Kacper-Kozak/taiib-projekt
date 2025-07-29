using BLL;
using IDAL;
using Model;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace UnitTesting.ServiceTests
{
    public class ZasobyServiceTests
    {
        private readonly Mock<IZasobRepository> _mockRepo;
        private readonly ZasobyService _service;

        public ZasobyServiceTests()
        {
            _mockRepo = new Mock<IZasobRepository>();
            _service = new ZasobyService(_mockRepo.Object);
        }

        [Fact]
        public async Task PobierzWszystkiePosortowane_ZwracaPosortowanaListePoNazwie()
        {
            var zasoby = new List<Zasob>
            {
                new Zasob { Nazwa = "C" },
                new Zasob { Nazwa = "A" },
                new Zasob { Nazwa = "B" }
            };

            _mockRepo.Setup(r => r.PobierzWszystkie()).ReturnsAsync(zasoby);

            var wynik = await _service.PobierzPosortowaneZasoby();

            Assert.Equal(3, wynik.Count());
            Assert.Equal("A", wynik.ElementAt(0).Nazwa);
            Assert.Equal("B", wynik.ElementAt(1).Nazwa);
            Assert.Equal("C", wynik.ElementAt(2).Nazwa);
        }

        [Fact]
        public async Task PobierzZasobyPonizejStanu_ZwracaZasobyZIlosciaPonizejMin()
        {
            var zasoby = new List<Zasob>
            {
                new Zasob { Nazwa = "X", Ilosc = 5 },
                new Zasob { Nazwa = "Y", Ilosc = 2 },
                new Zasob { Nazwa = "Z", Ilosc = 10 }
            };

            _mockRepo.Setup(r => r.PobierzWszystkie()).ReturnsAsync(zasoby);

            var wynik = await _service.PobierzZasobyPonizejStanu(6);

            Assert.Equal(2, wynik.Count());
            Assert.Contains(wynik, z => z.Nazwa == "X");
            Assert.Contains(wynik, z => z.Nazwa == "Y");
            Assert.DoesNotContain(wynik, z => z.Nazwa == "Z");
        }

        [Fact]
        public async Task PobierzZasobPoId_ZwracaZasobODanymId()
        {
            var zasob = new Zasob
            {
                ZasobId = 123,
                Nazwa = "Produkt123"
            };

            _mockRepo.Setup(r => r.PobierzPoId(123)).ReturnsAsync(zasob);

            var wynik = await _service.PobierzZasobPoId(123);

            Assert.NotNull(wynik);
            Assert.Equal(123, wynik.ZasobId);
            Assert.Equal("Produkt123", wynik.Nazwa);
        }

        [Fact]
        public async Task PoliczZasoby_ZwracaLiczbeZasobow()
        {
            var zasoby = new List<Zasob>
            {
                new Zasob(),
                new Zasob(),
                new Zasob()
            };

            _mockRepo.Setup(r => r.PobierzWszystkie()).ReturnsAsync(zasoby);

            var liczba = await _service.PoliczZasoby();

            Assert.Equal(3, liczba);
        }

        [Fact]
        public async Task SumarycznaIloscZasobow_ZwracaPoprawnaSumeIlosci()
        {
            var zasoby = new List<Zasob>
            {
                new Zasob { Ilosc = 4 },
                new Zasob { Ilosc = 6 },
                new Zasob { Ilosc = 10 }
            };

            _mockRepo.Setup(r => r.PobierzWszystkie()).ReturnsAsync(zasoby);

            var suma = await _service.SumarycznaIloscZasobow();

            Assert.Equal(20, suma);
        }

        [Fact]
        public async Task PobierzPosortowaneZasoby_PustaLista_ZwracaPustaListe()
        {
            var pustaLista = new List<Zasob>();
            _mockRepo.Setup(r => r.PobierzWszystkie()).ReturnsAsync(pustaLista);
            var wynik = await _service.PobierzPosortowaneZasoby();

            Assert.Empty(wynik);
        }

        [Fact]
        public async Task PobierzZasobPoId_NieistniejaceId_ZwracaNull()
        {
            _mockRepo.Setup(r => r.PobierzPoId(999)).ReturnsAsync((Zasob)null);

            var wynik = await _service.PobierzZasobPoId(999);

            Assert.Null(wynik);
        }

        [Fact]
        public async Task PobierzZasobyPonizejStanu_UjemnyMin_ZwracaPustaListe()
        {
            var zasoby = new List<Zasob> { new Zasob { Ilosc = 5 } };
            _mockRepo.Setup(r => r.PobierzWszystkie()).ReturnsAsync(zasoby);

            var wynik = await _service.PobierzZasobyPonizejStanu(-1);

            Assert.Empty(wynik);
        }
    }
}