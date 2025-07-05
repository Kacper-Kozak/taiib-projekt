using BLL;
using IDAL;
using Model;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public void PobierzWszystkiePosortowane_ZwracaPosortowanaListePoNazwie()
        {
            //Każdy test ma mieć swoje własne odizolowane repozytorium danych
            var zasoby = new List<Zasob>
            {
                new Zasob { Nazwa = "C" },
                new Zasob { Nazwa = "A" },
                new Zasob { Nazwa = "B" }
            };

            _mockRepo.Setup(r => r.PobierzWszystkie()).Returns(zasoby.AsQueryable());

            var wynik = _service.PobierzPosortowaneZasoby().ToList();

            Assert.Equal(3, wynik.Count);
            Assert.Equal("A", wynik[0].Nazwa);
            Assert.Equal("B", wynik[1].Nazwa);
            Assert.Equal("C", wynik[2].Nazwa);
        }

        [Fact]
        public void PobierzZasobyPonizejStanu_ZwracaZasobyZIlosciaPonizejMin()
        {
            var zasoby = new List<Zasob>
            {
                new Zasob { Nazwa = "X", Ilosc = 5 },
                new Zasob { Nazwa = "Y", Ilosc = 2 },
                new Zasob { Nazwa = "Z", Ilosc = 10 }
            };

            _mockRepo.Setup(r => r.PobierzWszystkie()).Returns(zasoby.AsQueryable());

            var wynik = _service.PobierzZasobyPonizejStanu(6).ToList();

            Assert.Equal(2, wynik.Count);
            Assert.Contains(wynik, z => z.Nazwa == "X");
            Assert.Contains(wynik, z => z.Nazwa == "Y");
            Assert.DoesNotContain(wynik, z => z.Nazwa == "Z");
        }

        [Fact]
        public void PobierzZasobPoId_ZwracaZasobODanymId()
        {
            var zasob = new Zasob 
            { 
                ZasobId = 123, 
                Nazwa = "Produkt123" 
            };

            _mockRepo.Setup(r => r.PobierzPoId(123)).Returns(zasob);

            var wynik = _service.PobierzZasobPoId(123);

            Assert.NotNull(wynik);
            Assert.Equal(123, wynik.ZasobId);
            Assert.Equal("Produkt123", wynik.Nazwa);
        }

        [Fact]
        public void PoliczZasoby_ZwracaLiczbeZasobow()
        {
            var zasoby = new List<Zasob>
            {
                new Zasob(), 
                new Zasob(), 
                new Zasob()
            };

            _mockRepo.Setup(r => r.PobierzWszystkie()).Returns(zasoby.AsQueryable()); ;

            var liczba = _service.PoliczZasoby();

            Assert.Equal(3, liczba);
        }

        [Fact]
        public void SumarycznaIloscZasobow_ZwracaPoprawnaSumeIlosci()
        {
            var zasoby = new List<Zasob>
            {
                new Zasob { Ilosc = 4 },
                new Zasob { Ilosc = 6 },
                new Zasob { Ilosc = 10 }
            };

            _mockRepo.Setup(r => r.PobierzWszystkie()).Returns(zasoby.AsQueryable());

            var suma = _service.SumarycznaIloscZasobow();

            Assert.Equal(20, suma);
        }

        [Fact]
        public void PobierzPosortowaneZasoby_PustaLista_ZwracaPustaListe()
        {
            
            var pustaLista = new List<Zasob>();
            _mockRepo.Setup(r => r.PobierzWszystkie()).Returns(pustaLista.AsQueryable());
            var wynik = _service.PobierzPosortowaneZasoby().ToList();

            Assert.Empty(wynik);
        }

        [Fact]
        public void PobierzZasobPoId_NieistniejaceId_ZwracaNull()
        {
            _mockRepo.Setup(r => r.PobierzPoId(999)).Returns((Zasob)null);

            var wynik = _service.PobierzZasobPoId(999);

            Assert.Null(wynik);
        }

        [Fact]
        public void PobierzZasobyPonizejStanu_UjemnyMin_ZwracaPustaListe()
        {
            var zasoby = new List<Zasob> { new Zasob { Ilosc = 5 } };
            _mockRepo.Setup(r => r.PobierzWszystkie()).Returns(zasoby.AsQueryable());

            var wynik = _service.PobierzZasobyPonizejStanu(-1).ToList();

            Assert.Empty(wynik);
        }
    }
}
