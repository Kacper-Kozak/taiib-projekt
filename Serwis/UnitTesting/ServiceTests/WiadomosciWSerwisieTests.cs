using BLL;
using IDAL;
using Model;
using Moq;
using Xunit;
using System;
using System.Collections.Generic;
using System.Linq;

namespace UnitTesting.ServiceTests
{
    public class WiadomosciWSerwisieTests
    {
        private Mock<IWiadomoscRepository> mockRepo;
        private WiadomosciWSerwisie wiadomosciWSerwisie;

        public WiadomosciWSerwisieTests()
        {
            mockRepo = new Mock<IWiadomoscRepository>();
            wiadomosciWSerwisie = new WiadomosciWSerwisie(mockRepo.Object);
        }

        [Fact]
        public void PobierzWszystkieWiadomosci()
        {
            var messages = new List<Wiadomosc>
            {
                new Wiadomosc { WiadomoscId = 1, DataWyslania = DateTime.Now.AddMinutes(-1) },
                new Wiadomosc { WiadomoscId = 2, DataWyslania = DateTime.Now }
            };

            mockRepo.Setup(repo => repo.PobierzWszystkie()).Returns((IQueryable<Wiadomosc>)messages);

            var result = wiadomosciWSerwisie.PobierzWszystkieWiadomosci().ToList();

            Assert.Equal(2, result.Count);
            Assert.Equal(2, result[0].WiadomoscId);
        }

        [Fact]
        public void PobierzWiadomosciPoNadawcy()
        {
            int nadawcaId = 1;
            var messages = new List<Wiadomosc>
            {
                new Wiadomosc { WiadomoscId = 1, NadawcaId = nadawcaId, DataWyslania = DateTime.Now.AddHours(-2) },
                new Wiadomosc { WiadomoscId = 2, NadawcaId = nadawcaId, DataWyslania = DateTime.Now }
            };

            mockRepo.Setup(r => r.PobierzWiadomosciPoNadawcy(nadawcaId)).Returns((IQueryable<Wiadomosc>)messages);

            var result = wiadomosciWSerwisie.PobierzWiadomosciPoNadawcy(nadawcaId).ToList();

            Assert.Equal(2, result.Count);
            Assert.Equal(2, result[0].WiadomoscId);
        }

        [Fact]
        public void PobierzWiadomoscPoId()
        {
            int id = 42;
            var message = new Wiadomosc { WiadomoscId = id };
            mockRepo.Setup(r => r.PobierzPoId(id)).Returns(message);

            var result = wiadomosciWSerwisie.PobierzWiadomoscPoId(id);

            Assert.Equal(id, result.WiadomoscId);
        }

        [Fact]
        public void DodajWiadomoscCzyWyrzucaWyjatek()
        {
            Assert.Throws<ArgumentNullException>(() => wiadomosciWSerwisie.DodajWiadomosc(null));
        }

        [Fact]
        public void DodajWiadomosc()
        {
            Wiadomosc message = new Wiadomosc { Tresc = "text" };
            wiadomosciWSerwisie.DodajWiadomosc(message);
            mockRepo.Verify(r => r.Dodaj(It.Is<Wiadomosc>(w => w.Tresc == "text" && w.DataWyslania <= DateTime.Now)), Times.Once);
            mockRepo.Verify(r => r.Zapisz(), Times.Once);
        }

        [Fact]
        public void UsunWiadomosc()
        {
            int id = 3;
            wiadomosciWSerwisie.UsunWiadomosc(id);
            mockRepo.Verify(r => r.Usun(id), Times.Once);
            mockRepo.Verify(r => r.Zapisz(), Times.Once);
        }

        [Fact]
        public void WyslijWiadomoscCzyWyrzucaWyjatek()
        {
            Assert.Throws<ArgumentException>(() => wiadomosciWSerwisie.WyslijWiadomosc(1, 2, 3, null));
            Assert.Throws<ArgumentException>(() => wiadomosciWSerwisie.WyslijWiadomosc(1, 2, 3, ""));
        }

        [Fact]
        public void PoliczWiadomosci()
        {
            var messages = new List<Wiadomosc> { new Wiadomosc(), new Wiadomosc(), new Wiadomosc() };
            mockRepo.Setup(r => r.PobierzWszystkie()).Returns((IQueryable<Wiadomosc>)messages);

            int count = wiadomosciWSerwisie.PoliczWiadomosci();

            Assert.Equal(3, count);
        }
    }
}