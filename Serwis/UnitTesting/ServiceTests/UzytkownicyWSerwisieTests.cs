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

            mockRepo.Setup(r => r.PobierzWszystkich()).Returns(testUsers.AsQueryable());

            var sortedUsers = uzytkownicyWSerwisie.PobierzPosortowanychUzytkownikow().ToList();

            Assert.Equal(3, sortedUsers.Count);
            Assert.Equal("Anna", sortedUsers[0].Nazwa);
            Assert.Equal("Jan", sortedUsers[1].Nazwa);
            Assert.Equal("Zofia", sortedUsers[2].Nazwa);
        }

        [Fact]
        public void PoliczUzytkownikow()
        {
            mockRepo.Setup(r => r.PobierzWszystkich()).Returns(new List<Uzytkownik>
            {
                new Uzytkownik { UzytkownikId = 1, Nazwa = "Anna" },
                new Uzytkownik { UzytkownikId = 2, Nazwa = "Jan" },
                new Uzytkownik { UzytkownikId = 3, Nazwa = "Zofia" }
            }.AsQueryable());

            int count = uzytkownicyWSerwisie.PoliczUzytkownikow();

            Assert.Equal(3, count);

        }

        [Fact]
        public void PobierzPosortowanychUzytkownikow_PustaLista_ZwracaPustaListe()
        {
            var pustaLista = new List<Uzytkownik>();
            mockRepo.Setup(r => r.PobierzWszystkich()).Returns(pustaLista.AsQueryable());
            var wynik = uzytkownicyWSerwisie.PobierzPosortowanychUzytkownikow().ToList();

            
            Assert.Empty(wynik);
        }

        [Fact]
        public void PobierzPosortowanychUzytkownikow_DuplikatyNazw_ZachowujeKolejnosc()
        {
           
            var testUsers = new List<Uzytkownik>
            {
                 new Uzytkownik { Nazwa = "Anna" },
                 new Uzytkownik { Nazwa = "Anna" }
            };
            mockRepo.Setup(r => r.PobierzWszystkich()).Returns(testUsers.AsQueryable());

            
            var wynik = uzytkownicyWSerwisie.PobierzPosortowanychUzytkownikow().ToList();

            Assert.Equal(2, wynik.Count);
            Assert.Equal("Anna", wynik[0].Nazwa);
            Assert.Equal("Anna", wynik[1].Nazwa);
        }
    }
}