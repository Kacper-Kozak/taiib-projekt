using System.Collections.Generic;
using System.Linq;
using Moq;
using Xunit;
using Model;

namespace UnitTesting.ServiceTests
{
    public interface ISprzetRepository
    {
        IEnumerable<Sprzet> PobierzWszystkieSprzety();
    }

    public class ZarzadzanieSprzetem
    {
        private readonly ISprzetRepository _repository;

        public ZarzadzanieSprzetem(ISprzetRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Sprzet> PobierzWszystkoPosortowane()
        {
            return _repository.PobierzWszystkieSprzety().OrderBy(s => s.Nazwa);
        }

        public int PoliczSprzety()
        {
            return _repository.PobierzWszystkieSprzety().Count();
        }
    }
    public class ZarzadzanieSprzetemTests
    {
        [Fact]
        public void PobierzWszystkoPosortowane()
        {
            var mockRepo = new Mock<ISprzetRepository>();
            mockRepo.Setup(r => r.PobierzWszystkieSprzety()).Returns(new List<Sprzet>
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
            var mockRepo = new Mock<ISprzetRepository>();
            mockRepo.Setup(r => r.PobierzWszystkieSprzety()).Returns(new List<Sprzet>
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
