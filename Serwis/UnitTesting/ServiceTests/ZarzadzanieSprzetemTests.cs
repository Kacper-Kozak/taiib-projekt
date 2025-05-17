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

        public ZarzadzanieSprzetemTests(ISprzetRepository repository)
        {
            mockRepo = new Mock<ISprzetRepository>();
        }

        [Fact]
        public void PobierzWszystkoPosortowane()
        {
            mockRepo.Setup(r => r.PobierzWszystkie()).Returns((IQueryable<Sprzet>) new List<Sprzet>
            {
                new Sprzet { SprzetId = 1, Nazwa = "Monitor", Typ = "Elektronika", NrSeryjny = "MON123", ZlecenieId = 100 },
                new Sprzet { SprzetId = 2, Nazwa = "Klawiatura", Typ = "Akcesoria", NrSeryjny = "KLA456", ZlecenieId = 101 },
                new Sprzet { SprzetId = 3, Nazwa = "Mysz", Typ = "Akcesoria", NrSeryjny = "MYS789", ZlecenieId = 102 }
            });

            var zarzadzanieSprzetem = new ZarzadzanieSprzetem(mockRepo.Object);
            var sortedEquipments = zarzadzanieSprzetem.PobierzWszystkoPosortowane().ToList();

            Assert.Equal(3, sortedEquipments.Count);
            Assert.Equal("Klawiatura", sortedEquipments[0].Nazwa);
            Assert.Equal("Monitor", sortedEquipments[1].Nazwa);
            Assert.Equal("Mysz", sortedEquipments[2].Nazwa);
        }

        [Fact]
        public void PoliczSprzety()
        {
            mockRepo.Setup(r => r.PobierzWszystkie()).Returns((IQueryable<Sprzet>)new List<Sprzet>
            {
                new Sprzet { SprzetId = 1, Nazwa = "Monitor", Typ = "Elektronika", NrSeryjny = "MON123", ZlecenieId = 100 },
                new Sprzet { SprzetId = 2, Nazwa = "Klawiatura", Typ = "Akcesoria", NrSeryjny = "KLA456", ZlecenieId = 101 },
                new Sprzet { SprzetId = 3, Nazwa = "Mysz", Typ = "Akcesoria", NrSeryjny = "MYS789", ZlecenieId = 102 }
            });
            var zarzadzanieSprzetem = new ZarzadzanieSprzetem(mockRepo.Object);
            int count = zarzadzanieSprzetem.PoliczSprzety();
            Assert.Equal(3, count);
        }
    }
}
