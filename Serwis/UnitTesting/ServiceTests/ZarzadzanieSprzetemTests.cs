using System.Collections.Generic;
using System.Linq;
using Moq;
using Xunit;
using Model;
using IDAL;
using BLL;

namespace UnitTesting.ServiceTests
{
    public class ZarzadzanieSprzetemTests
    {
        private readonly Mock<ISprzetRepository> mockRepo;

        public ZarzadzanieSprzetemTests()
        {
            mockRepo = new Mock<ISprzetRepository>();
        }

        [Fact]
        public void PobierzWszystkoPosortowane()
        {
            var testSprzety = new List<Sprzet>
            {
                new Sprzet { SprzetId = 1, Nazwa = "Monitor", Typ = "Elektronika", NrSeryjny = "MON123", ZlecenieId = 100 },
                new Sprzet { SprzetId = 2, Nazwa = "Klawiatura", Typ = "Akcesoria", NrSeryjny = "KLA456", ZlecenieId = 101 },
                new Sprzet { SprzetId = 3, Nazwa = "Mysz", Typ = "Akcesoria", NrSeryjny = "MYS789", ZlecenieId = 102 }
            };

            mockRepo.Setup(r => r.PobierzWszystkie())
        .Returns(testSprzety.AsQueryable());

            var zarzadzanieSprzetem = new ZarzadzanieSprzetem(mockRepo.Object);
            var sortedEquipments = zarzadzanieSprzetem.PobierzPosortowaneSprzety().ToList();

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
        public void PoliczSprzety()
        {
            var testSprzety = new List<Sprzet>
            {
                new Sprzet { SprzetId = 1, Nazwa = "Monitor", Typ = "Elektronika", NrSeryjny = "MON123", ZlecenieId = 100 },
                new Sprzet { SprzetId = 2, Nazwa = "Klawiatura", Typ = "Akcesoria", NrSeryjny = "KLA456", ZlecenieId = 101 },
                new Sprzet { SprzetId = 3, Nazwa = "Mysz", Typ = "Akcesoria", NrSeryjny = "MYS789", ZlecenieId = 102 }
            };

            mockRepo.Setup(r => r.PobierzWszystkie())
                .Returns(testSprzety.AsQueryable());


            var zarzadzanieSprzetem = new ZarzadzanieSprzetem(mockRepo.Object);
            int count = zarzadzanieSprzetem.PoliczSprzety();
            Assert.Equal(3, count);

            mockRepo.Verify(r => r.PobierzWszystkie(), Times.Once);
        }

        [Fact]
        public void PobierzPosortowaneSprzety_PustaLista_ZwracaPustąListę()
        {
            mockRepo.Setup(r => r.PobierzWszystkie())
                .Returns(new List<Sprzet>().AsQueryable());

            var zarzadzanieSprzetem = new ZarzadzanieSprzetem(mockRepo.Object);
            var sortedEquipments = zarzadzanieSprzetem.PobierzPosortowaneSprzety().ToList();

            Assert.Empty(sortedEquipments);
        }

        [Fact]
        public void PoliczSprzety_PustaLista_ZwracaZero()
        {
            mockRepo.Setup(r => r.PobierzWszystkie())
                .Returns(new List<Sprzet>().AsQueryable());

            var zarzadzanieSprzetem = new ZarzadzanieSprzetem(mockRepo.Object);
            int count = zarzadzanieSprzetem.PoliczSprzety();

            Assert.Equal(0, count);
        }
    }
}
