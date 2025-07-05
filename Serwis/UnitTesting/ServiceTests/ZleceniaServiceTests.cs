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
    public class ZleceniaServiceTests
    {
        private readonly Mock<IZlecenieRepository> _mockRepo;
        private readonly ZleceniaService _service;

        public ZleceniaServiceTests()
        {
            _mockRepo = new Mock<IZlecenieRepository>();
            _service = new ZleceniaService(_mockRepo.Object);
        }

        [Fact]
        public void PobierzWszystkiePosortowane_ZwracaZleceniaPosortowaneMalejaco()
        {
            //Każdy test ma mieć swoje własne odizolowane repozytorium danych
            var zlecenia = new List<Zlecenie>
            {
                new Zlecenie { ZlecenieId = 1 },
                new Zlecenie { ZlecenieId = 2 },
                new Zlecenie { ZlecenieId = 3 }
            };

            //W każdym teście repozytorium jest od nowa setupowane
            _mockRepo.Setup(r => r.PobierzWszystkie()).Returns(zlecenia.AsQueryable());

            var wynik = _service.PobierzPosortowaneZlecenia().ToList();

            Assert.Equal(3, wynik.Count);
            Assert.Equal(3, wynik[0].ZlecenieId);
            Assert.Equal(2, wynik[1].ZlecenieId);
            Assert.Equal(1, wynik[2].ZlecenieId);
        }

        [Fact]
        public void PobierzZleceniaWgStatusu_ZwracaTylkoZleceniaZOdpowiednimStatusem()
        {
            var zlecenia = new List<Zlecenie>
            {
                new Zlecenie { Status = StatusZlecenia.Nowe },
                new Zlecenie { Status = StatusZlecenia.WTrakcie },
                new Zlecenie { Status = StatusZlecenia.Zakonczone }
            };

            _mockRepo.Setup(r => r.PobierzWszystkie()).Returns(zlecenia.AsQueryable());

            var wynik = _service.PobierzZleceniaWgStatusu(StatusZlecenia.Nowe).ToList();

            Assert.Single(wynik);
            Assert.Equal(StatusZlecenia.Nowe, wynik[0].Status);
        }

        [Fact]
        public void PobierzZleceniaUzytkownika_JakoZleceniodawca_ZwracaZleceniaUzytkownika()
        {
            var zlecenia = new List<Zlecenie>
            {
                new Zlecenie { ZleceniodawcaId = 10 },
                new Zlecenie { ZleceniodawcaId = 10 },
                new Zlecenie { ZleceniodawcaId = 11 }
            };

            _mockRepo.Setup(r => r.PobierzWszystkie()).Returns(zlecenia.AsQueryable());

            var wynik = _service.PobierzZleceniaUzytkownika(10, true).ToList();

            Assert.Equal(2, wynik.Count);
            Assert.All(wynik, z => Assert.Equal(10, z.ZleceniodawcaId));
        }

        [Fact]
        public void PobierzZleceniaUzytkownika_JakoWykonawca_ZwracaZleceniaUzytkownika()
        {
            var zlecenia = new List<Zlecenie>
            {
                new Zlecenie { WykonawcaId = 20 },
                new Zlecenie { WykonawcaId = 21 },
                new Zlecenie { WykonawcaId = 20 }
            };

            _mockRepo.Setup(r => r.PobierzWszystkie()).Returns(zlecenia.AsQueryable());

            var wynik = _service.PobierzZleceniaUzytkownika(20, false).ToList();

            Assert.Equal(2, wynik.Count);
            Assert.All(wynik, z => Assert.Equal(20, z.WykonawcaId));
        }

        [Fact]
        public void PoliczZlecenia_ZwracaPoprawnaLiczbeZlecen()
        {
            var zlecenia = new List<Zlecenie>
            {
                new Zlecenie(),
                new Zlecenie(),
                new Zlecenie()
            };

            _mockRepo.Setup(r => r.PobierzWszystkie()).Returns(zlecenia.AsQueryable());


            var wynik = _service.PoliczZlecenia();

            Assert.Equal(3, wynik);
        }

        [Fact]
        public void PobierzWszystkiePosortowane_PustaLista_ZwracaPustaListe()
        {
            var pustaLista = new List<Zlecenie>();
            _mockRepo.Setup(r => r.PobierzWszystkie()).Returns(pustaLista.AsQueryable());

            var wynik = _service.PobierzPosortowaneZlecenia().ToList();

            Assert.Empty(wynik);
        }

        [Fact]
        public void PobierzZleceniaWgStatusu_NieistniejacyStatus_ZwracaPustaListe()
        {
            var zlecenia = new List<Zlecenie> { new Zlecenie { Status = StatusZlecenia.Nowe } };
            _mockRepo.Setup(r => r.PobierzWszystkie()).Returns(zlecenia.AsQueryable());

            var wynik = _service.PobierzZleceniaWgStatusu(StatusZlecenia.Zakonczone).ToList();

            Assert.Empty(wynik);
        }

        [Fact]
        public void PobierzZleceniaUzytkownika_NieistniejacyUzytkownik_ZwracaPustaListe()
        {
            var zlecenia = new List<Zlecenie> { new Zlecenie { ZleceniodawcaId = 10 } };
            _mockRepo.Setup(r => r.PobierzWszystkie()).Returns(zlecenia.AsQueryable());

            var wynik = _service.PobierzZleceniaUzytkownika(999, true).ToList();

            Assert.Empty(wynik);
        }
    }
}
