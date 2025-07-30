using BLL;
using IDAL;
using Model;
using Moq;
using Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UnitTesting.ServiceTests
{
    public class WiadomosciServiceTests
    {
        private Mock<IWiadomoscRepository> mockRepo;
        private WiadomosciService wiadomosciService;

        public WiadomosciServiceTests()
        {
            mockRepo = new Mock<IWiadomoscRepository>();
            wiadomosciService = new WiadomosciService(mockRepo.Object);
        }

        [Fact]
        public async Task PobierzWszystkieWiadomosci()
        {
            var messages = new List<Wiadomosc>
            {
                new Wiadomosc { WiadomoscId = 1, DataWyslania = DateTime.Now.AddMinutes(-1) },
                new Wiadomosc { WiadomoscId = 2, DataWyslania = DateTime.Now }
            };

            mockRepo.Setup(repo => repo.PobierzWszystkie()).ReturnsAsync(messages.AsQueryable());

            var result = await wiadomosciService.PobierzWszystkieWiadomosci();

            Assert.Equal(2, result.Count());
            Assert.Equal(2, result.First().WiadomoscId);
        }

        [Fact]
        public async Task PobierzWiadomosciPoNadawcy()
        {
            int nadawcaId = 1;
            var messages = new List<Wiadomosc>
            {
                new Wiadomosc { WiadomoscId = 1, NadawcaId = nadawcaId, DataWyslania = DateTime.Now.AddHours(-2) },
                new Wiadomosc { WiadomoscId = 2, NadawcaId = nadawcaId, DataWyslania = DateTime.Now }
            };

            mockRepo.Setup(r => r.PobierzPoNadawcy(nadawcaId)).ReturnsAsync(messages.AsQueryable());

            var result = await wiadomosciService.PobierzWiadomosciPoNadawcy(nadawcaId);

            Assert.Equal(2, result.Count());
            Assert.Equal(2, result.First().WiadomoscId);
        }

        [Fact]
        public async Task PobierzWiadomoscPoId()
        {
            int id = 42;
            var message = new Wiadomosc { WiadomoscId = id };
            mockRepo.Setup(r => r.PobierzPoId(id)).ReturnsAsync(message);

            var result = await wiadomosciService.PobierzWiadomoscPoId(id);

            Assert.Equal(id, result.WiadomoscId);
        }

        [Fact]
        public async Task DodajWiadomoscCzyWyrzucaWyjatek()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(() => wiadomosciService.DodajWiadomosc(null));
        }

        [Fact]
        public async Task DodajWiadomosc()
        {
            Wiadomosc message = new Wiadomosc { Tresc = "text" };
            await wiadomosciService.DodajWiadomosc(message);
            mockRepo.Verify(r => r.Dodaj(It.Is<Wiadomosc>(w => w.Tresc == "text" && w.DataWyslania <= DateTime.Now)), Times.Once);
            mockRepo.Verify(r => r.Zapisz(), Times.Once);
        }

        [Fact]
        public async Task UsunWiadomosc()
        {
            int id = 3;
            await wiadomosciService.UsunWiadomosc(id);
            mockRepo.Verify(r => r.Usun(id), Times.Once);
            mockRepo.Verify(r => r.Zapisz(), Times.Once);
        }

        [Fact]
        public async Task WyslijWiadomoscCzyWyrzucaWyjatek()
        {
            await Assert.ThrowsAsync<ArgumentException>(() => wiadomosciService.WyslijWiadomosc(1, 2, 3, null));
            await Assert.ThrowsAsync<ArgumentException>(() => wiadomosciService.WyslijWiadomosc(1, 2, 3, ""));
        }

        [Fact]
        public async Task PoliczWiadomosci()
        {
            var messages = new List<Wiadomosc> { new Wiadomosc(), new Wiadomosc(), new Wiadomosc() };
            mockRepo.Setup(r => r.PobierzWszystkie()).ReturnsAsync(messages.AsQueryable());

            int count = await wiadomosciService.PoliczWiadomosci();

            Assert.Equal(3, count);
        }

        [Fact]
        public async Task PobierzWszystkieWiadomosci_PustaLista_ZwracaPustaListe()
        {
            var pustaLista = new List<Wiadomosc>();
            mockRepo.Setup(r => r.PobierzWszystkie()).ReturnsAsync(pustaLista.AsQueryable());

            var result = await wiadomosciService.PobierzWszystkieWiadomosci();

            Assert.Empty(result);
        }

        [Fact]
        public async Task PobierzWiadomosciPoNadawcy_NieistniejacyNadawca_ZwracaPustaListe()
        {
            int nieistniejacyId = 999;
            var messages = new List<Wiadomosc>();
            mockRepo.Setup(r => r.PobierzPoNadawcy(nieistniejacyId)).ReturnsAsync(messages.AsQueryable());

            var result = await wiadomosciService.PobierzWiadomosciPoNadawcy(nieistniejacyId);

            Assert.Empty(result);
        }

        [Fact]
        public async Task PobierzWiadomoscPoId_NieistniejaceId_ZwracaNull()
        {
            int nieistniejaceId = 999;
            mockRepo.Setup(r => r.PobierzPoId(nieistniejaceId)).ReturnsAsync((Wiadomosc)null);
            var result = await wiadomosciService.PobierzWiadomoscPoId(nieistniejaceId);

            Assert.Null(result);
        }
    }
}