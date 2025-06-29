using BLL;
using IDAL;
using Model;
using Moq;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace UnitTesting.ServiceTests
{
    public class UzytkownicyWSerwisieTests
    {
        private readonly Mock<IUzytkownikRepository> mockRepo;
        private readonly UzytkownicyWSerwisie uzytkownicyWSerwisie;
        private readonly Mock<IConfiguration> mockConfig;

        public UzytkownicyWSerwisieTests()
        {
            mockRepo = new Mock<IUzytkownikRepository>();
            mockConfig = new Mock<IConfiguration>();
            uzytkownicyWSerwisie = new UzytkownicyWSerwisie(mockRepo.Object, mockConfig.Object);
        }

        [Fact]
        public async void PobierzPosortowanychUzytkownikow()
        {
            var testUsers = new List<Uzytkownik>
            {
                new Uzytkownik { UzytkownikId = 1, Nazwa = "Zofia" },
                new Uzytkownik { UzytkownikId = 2, Nazwa = "Anna" },
                new Uzytkownik { UzytkownikId = 3, Nazwa = "Jan" }
            };
            mockRepo.Setup(r => r.PobierzWszystkich()).Returns(Task.FromResult(testUsers.AsEnumerable()));

            var sortedUsers = (await uzytkownicyWSerwisie.PobierzPosortowanychUzytkownikow()).ToList();

            Assert.Equal(3, sortedUsers.Count);
            Assert.Equal("Anna", sortedUsers[0].Nazwa);
            Assert.Equal("Jan", sortedUsers[1].Nazwa);
            Assert.Equal("Zofia", sortedUsers[2].Nazwa);
        }

        [Fact]
        public async void PoliczUzytkownikow_ZwrociPoprawnaLiczbe()
        {
            mockRepo.Setup(r => r.PobierzWszystkich()).Returns(Task.FromResult(new List<Uzytkownik>
            {
                new Uzytkownik { UzytkownikId = 1 },
                new Uzytkownik { UzytkownikId = 2 }
            }.AsEnumerable()));

            int count = await uzytkownicyWSerwisie.PoliczUzytkownikow();

            Assert.Equal(2, count);
        }

        [Fact]
        public async void PoliczUzytkownikow_PustaLista_ZwrociZero()
        {
            mockRepo.Setup(r => r.PobierzWszystkich()).Returns(Task.FromResult(new List<Uzytkownik>().AsEnumerable()));

            int count = await uzytkownicyWSerwisie.PoliczUzytkownikow();

            Assert.Equal(0, count);
        }

        [Fact]
        public async void PobierzPoId_ZwracaPoprawnegoUzytkownika()
        {
            var expected = new Uzytkownik { UzytkownikId = 1, Nazwa = "Anna" };
            mockRepo.Setup(r => r.PobierzPoId(1)).Returns(Task.FromResult(expected));

            var result = await uzytkownicyWSerwisie.PobierzPoId(1);

            Assert.Equal("Anna", result.Nazwa);
        }

        [Fact]
        public async void PobierzPoId_ZlyId_ZwracaNull()
        {
            mockRepo.Setup(r => r.PobierzPoId(999)).Returns(Task.FromResult((Uzytkownik)null));

            var result = await uzytkownicyWSerwisie.PobierzPoId(999);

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
        public async void SprawdzHaslo_PoprawneLubNie(int id, string haslo, bool expected)
        {
            var u = new Uzytkownik { UzytkownikId = id, Haslo = "tajne123" };
            mockRepo.Setup(r => r.PobierzPoId(id)).Returns(Task.FromResult(u));

            var result = await uzytkownicyWSerwisie.SprawdzHaslo(id, haslo);

            Assert.Equal(expected, result);
        }

        [Fact]
        public async void SprawdzHaslo_UzytkownikNieIstnieje_ZwracaFalse()
        {
            mockRepo.Setup(r => r.PobierzPoId(999)).Returns(Task.FromResult((Uzytkownik)null));

            var result = await uzytkownicyWSerwisie.SprawdzHaslo(999, "cokolwiek");

            Assert.False(result);
        }

        [Fact]
        public async void PobierzPosortowanychUzytkownikow_PustaLista_ZwracaPustaListe()
        {
            mockRepo.Setup(r => r.PobierzWszystkich()).Returns(Task.FromResult(new List<Uzytkownik>().AsEnumerable()));

            var wynik = (await uzytkownicyWSerwisie.PobierzPosortowanychUzytkownikow()).ToList();

            Assert.Empty(wynik);
        }

        [Fact]
        public async void PobierzPosortowanychUzytkownikow_DuplikatyNazw()
        {
            var testUsers = new List<Uzytkownik>
            {
                new Uzytkownik { Nazwa = "Anna" },
                new Uzytkownik { Nazwa = "Anna" }
            };

            mockRepo.Setup(r => r.PobierzWszystkich()).Returns(Task.FromResult(testUsers.AsEnumerable()));

            var wynik = (await uzytkownicyWSerwisie.PobierzPosortowanychUzytkownikow()).ToList();

            Assert.Equal(2, wynik.Count);
            Assert.All(wynik, u => Assert.Equal("Anna", u.Nazwa));
        }

        [Fact]
        public async void SprawdzHaslo_HasloJestPuste_ZwrociFalse()
        {
            var u = new Uzytkownik { UzytkownikId = 1, Haslo = "" };
            mockRepo.Setup(r => r.PobierzPoId(1)).Returns(Task.FromResult(u));

            var result = await uzytkownicyWSerwisie.SprawdzHaslo(1, "jakiekolwiek");

            Assert.False(result);
        }
    }
}
