using BLL;
using IDAL;
using Model;
using Moq;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace UnitTesting.ServiceTests
{    
    public class UzytkownicyWSerwisieTests
    {
        private Mock<IUzytkownikRepository> mockRepo;
        private UzytkownicyWSerwisie uzytkownicyWSerwisie;

        public UzytkownicyWSerwisieTests()
        {
            mockRepo = new Mock<IUzytkownikRepository>();
            uzytkownicyWSerwisie = new UzytkownicyWSerwisie(mockRepo.Object);
        }

        [Fact]
        public void PobierzPosortowanychUzytkownikow()
        {
            var testUsers = new List<Uzytkownik>
            {
                new Uzytkownik { UzytkownikId = 1, Nazwa = "Zofia" },
                new Uzytkownik { UzytkownikId = 2, Nazwa = "Anna" },
                new Uzytkownik { UzytkownikId = 3, Nazwa = "Jan" }
            };

            mockRepo.Setup(r => r.PobierzUzytkownikow()).Returns((IQueryable<Uzytkownik>)testUsers);

            var sortedUsers = uzytkownicyWSerwisie.PobierzPosortowanychUzytkownikow().ToList();

            Assert.Equal(3, sortedUsers.Count);
            Assert.Equal("Anna", sortedUsers[0].Nazwa);
            Assert.Equal("Jan", sortedUsers[1].Nazwa);
            Assert.Equal("Zofia", sortedUsers[2].Nazwa);
        }

        [Fact]
        public void PoliczUzytkownikow()
        {
            mockRepo.Setup(r => r.PobierzUzytkownikow()).Returns((IQueryable<Uzytkownik>) new List<Uzytkownik>
            {
                new Uzytkownik { UzytkownikId = 1, Nazwa = "Anna" },
                new Uzytkownik { UzytkownikId = 2, Nazwa = "Jan" },
                new Uzytkownik { UzytkownikId = 3, Nazwa = "Zofia" }
            });

            var service = new UzytkownicyWSerwisie(mockRepo.Object);
            int count = service.PoliczUzytkownikow();

            Assert.Equal(3, count);
        }        
    }
}