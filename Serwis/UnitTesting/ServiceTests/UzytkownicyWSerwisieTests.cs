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
        private readonly Mock<IUzytkownikRepository> mockRepo;
        private readonly UzytkownicyWSerwisie uzytkownicyWSerwisie;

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
        public void PoliczUzytkownikow_ZwrociPoprawnaLiczbe()
        {
            mockRepo.Setup(r => r.PobierzWszystkich()).Returns(new List<Uzytkownik>
            {
                new Uzytkownik { UzytkownikId = 1 },
                new Uzytkownik { UzytkownikId = 2 }
            }.AsQueryable());

            int count = uzytkownicyWSerwisie.PoliczUzytkownikow();

            Assert.Equal(2, count);
        }

        [Fact]
        public void PoliczUzytkownikow_PustaLista_ZwrociZero()
        {
            mockRepo.Setup(r => r.PobierzWszystkich()).Returns(new List<Uzytkownik>().AsQueryable());

            int count = uzytkownicyWSerwisie.PoliczUzytkownikow();

            Assert.Equal(0, count);
        }

        [Fact]
        public void PobierzPoId_ZwracaPoprawnegoUzytkownika()
        {
            var expected = new Uzytkownik { UzytkownikId = 1, Nazwa = "Anna" };
            mockRepo.Setup(r => r.PobierzPoId(1)).Returns(expected);

            var result = uzytkownicyWSerwisie.PobierzPoId(1);

            Assert.Equal("Anna", result.Nazwa);
        }

        [Fact]
        public void PobierzPoId_ZlyId_ZwracaNull()
        {
            mockRepo.Setup(r => r.PobierzPoId(999)).Returns((Uzytkownik)null);

            var result = uzytkownicyWSerwisie.PobierzPoId(999);

            Assert.Null(result);
        }

        [Fact]
        public void Dodaj_Uzytkownika_WywolujeRepozytorium()
        {
            var nowy = new Uzytkownik { Nazwa = "Nowy" };

            uzytkownicyWSerwisie.Dodaj(nowy);

            mockRepo.Verify(r => r.Dodaj(nowy), Times.Once);
            mockRepo.Verify(r => r.Zapisz(), Times.Once);
        }

        [Fact]
        public void Usun_Uzytkownika_WywolujeRepozytorium()
        {
            uzytkownicyWSerwisie.Usun(5);

            mockRepo.Verify(r => r.Usun(5), Times.Once);
            mockRepo.Verify(r => r.Zapisz(), Times.Once);
        }

        [Fact]
        public void Aktualizuj_Uzytkownika_WywolujeRepozytorium()
        {
            var u = new Uzytkownik { UzytkownikId = 3 };

            uzytkownicyWSerwisie.Aktualizuj(u);

            mockRepo.Verify(r => r.Aktualizuj(u), Times.Once);
            mockRepo.Verify(r => r.Zapisz(), Times.Once);
        }

        [Theory]
        [InlineData(1, "tajne123", true)]
        [InlineData(1, "bledneHaslo", false)]
        public void SprawdzHaslo_PoprawneLubNie(int id, string haslo, bool expected)
        {
            var u = new Uzytkownik { UzytkownikId = id, Haslo = "tajne123" };
            mockRepo.Setup(r => r.PobierzPoId(id)).Returns(u);

            var result = uzytkownicyWSerwisie.SprawdzHaslo(id, haslo);

            Assert.Equal(expected, result);
        }

        [Fact]
        public void SprawdzHaslo_UzytkownikNieIstnieje_ZwracaFalse()
        {
            mockRepo.Setup(r => r.PobierzPoId(999)).Returns((Uzytkownik)null);

            var result = uzytkownicyWSerwisie.SprawdzHaslo(999, "cokolwiek");

            Assert.False(result);
        }

        [Fact]
        public void PobierzPosortowanychUzytkownikow_PustaLista_ZwracaPustaListe()
        {
            mockRepo.Setup(r => r.PobierzWszystkich()).Returns(new List<Uzytkownik>().AsQueryable());

            var wynik = uzytkownicyWSerwisie.PobierzPosortowanychUzytkownikow().ToList();

            Assert.Empty(wynik);
        }

        [Fact]
        public void PobierzPosortowanychUzytkownikow_DuplikatyNazw()
        {
            var testUsers = new List<Uzytkownik>
            {
                new Uzytkownik { Nazwa = "Anna" },
                new Uzytkownik { Nazwa = "Anna" }
            };

            mockRepo.Setup(r => r.PobierzWszystkich()).Returns(testUsers.AsQueryable());

            var wynik = uzytkownicyWSerwisie.PobierzPosortowanychUzytkownikow().ToList();

            Assert.Equal(2, wynik.Count);
            Assert.All(wynik, u => Assert.Equal("Anna", u.Nazwa));
        }

        [Fact]
        public void SprawdzHaslo_HasloJestPuste_ZwrociFalse()
        {
            var u = new Uzytkownik { UzytkownikId = 1, Haslo = "" };
            mockRepo.Setup(r => r.PobierzPoId(1)).Returns(u);

            var result = uzytkownicyWSerwisie.SprawdzHaslo(1, "jakiekolwiek");

            Assert.False(result);
        }
    }
}
