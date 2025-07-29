using System.Collections.Generic;
using System.Linq;
using Moq;
using Xunit;
using Model;
using IDAL;
using BLL;
using System.Threading.Tasks;

namespace UnitTesting.ServiceTests
{
    public class SprzetServiceTests
    {
        private readonly Mock<ISprzetRepository> mockRepo;

        public SprzetServiceTests()
        {
            mockRepo = new Mock<ISprzetRepository>();
        }

        [Fact]
        public async Task PobierzWszystkoPosortowane()
        {
            var testSprzety = new List<Sprzet>
            {
                new Sprzet { SprzetId = 1, Nazwa = "Monitor", Typ = "Elektronika", NrSeryjny = "MON123", ZlecenieId = 100 },
                new Sprzet { SprzetId = 2, Nazwa = "Klawiatura", Typ = "Akcesoria", NrSeryjny = "KLA456", ZlecenieId = 101 },
                new Sprzet { SprzetId = 3, Nazwa = "Mysz", Typ = "Akcesoria", NrSeryjny = "MYS789", ZlecenieId = 102 }
            };

            mockRepo.Setup(r => r.PobierzWszystkie())
                .ReturnsAsync(testSprzety.AsQueryable());

            var zarzadzanieSprzetem = new SprzetService(mockRepo.Object);
            var sortedEquipments = (await zarzadzanieSprzetem.PobierzPosortowaneSprzety()).ToList();

            Assert.Equal(3, sortedEquipments.Count);
            Assert.Equal("Klawiatura", sortedEquipments[0].Nazwa);
            Assert.Equal("Monitor", sortedEquipments[1].Nazwa);
            Assert.Equal("Mysz", sortedEquipments[2].Nazwa);

            bool isSorted = true;
            for (int i = 0; i < sortedEquipments.Count - 1; i++)
            {
                if (string.Compare(sortedEquipments[i].Nazwa, sortedEquipments[i + 1].Nazwa) > 0)
                {
                    isSorted = false;
                    break;
                }
            }
            Assert.True(isSorted, "Sprzęty nie są posortowane po nazwie");
        }

        [Fact]
        public async Task PoliczSprzety()
        {
            var testSprzety = new List<Sprzet>
            {
                new Sprzet { SprzetId = 1, Nazwa = "Monitor", Typ = "Elektronika", NrSeryjny = "MON123", ZlecenieId = 100 },
                new Sprzet { SprzetId = 2, Nazwa = "Klawiatura", Typ = "Akcesoria", NrSeryjny = "KLA456", ZlecenieId = 101 },
                new Sprzet { SprzetId = 3, Nazwa = "Mysz", Typ = "Akcesoria", NrSeryjny = "MYS789", ZlecenieId = 102 }
            };

            mockRepo.Setup(r => r.PobierzWszystkie())
                .ReturnsAsync(testSprzety.AsQueryable());

            var zarzadzanieSprzetem = new SprzetService(mockRepo.Object);
            int count = await zarzadzanieSprzetem.PoliczSprzety();
            Assert.Equal(3, count);

            mockRepo.Verify(r => r.PobierzWszystkie(), Times.Once);
        }

        [Fact]
        public async Task PobierzPosortowaneSprzety_PustaLista_ZwracaPustąListę()
        {
            mockRepo.Setup(r => r.PobierzWszystkie())
                .ReturnsAsync(new List<Sprzet>().AsQueryable());

            var zarzadzanieSprzetem = new SprzetService(mockRepo.Object);
            var sortedEquipments = (await zarzadzanieSprzetem.PobierzPosortowaneSprzety()).ToList();

            Assert.Empty(sortedEquipments);
        }

        [Fact]
        public async Task PoliczSprzety_PustaLista_ZwracaZero()
        {
            mockRepo.Setup(r => r.PobierzWszystkie())
                .ReturnsAsync(new List<Sprzet>().AsQueryable());

            var zarzadzanieSprzetem = new SprzetService(mockRepo.Object);
            int count = await zarzadzanieSprzetem.PoliczSprzety();

            Assert.Equal(0, count);
        }
    }
}