using DAL;
using FluentAssertions;
using IBLL;
using Microsoft.EntityFrameworkCore;
using Model;
using API;
using API.Controllers;
using Microsoft.AspNetCore.Mvc;
namespace UnitTesting.ControllerTests;

public class FakeUzytkownicyWSerwisie : IUzytkownicyWSerwisie
    {
        public IEnumerable<Uzytkownik> PobierzPosortowanychUzytkownikow(){
            return new List<Uzytkownik>{

                    new Uzytkownik{UzytkownikId = 2, Nazwa = "Ewelina1999", Rola=RolaUzytkownika.Klient,
                        Zamowienia = new List<Zamowienie>(),
                        ZleceniaZleceniodawcy = new List<Zlecenie>(),
                        ZleceniaWykonawcy = new List<Zlecenie>()},

                    new Uzytkownik{UzytkownikId = 1, Nazwa = "Jan Poloniusz", Rola=RolaUzytkownika.Pracownik,
                        Zamowienia = new List<Zamowienie>(),
                        ZleceniaZleceniodawcy = new List<Zlecenie>(),
                        ZleceniaWykonawcy = new List<Zlecenie>()},

                    new Uzytkownik{UzytkownikId = 1, Nazwa = "Marcin Nowak", Rola=RolaUzytkownika.Klient,
                        Zamowienia = new List<Zamowienie>(),
                        ZleceniaZleceniodawcy = new List<Zlecenie>(),
                        ZleceniaWykonawcy = new List<Zlecenie>()}
            };
        }
        public int PoliczUzytkownikow()
        {
            return 3;
        }
    }

    public class UzytkownicyControllerTests
    {
        [Fact]
        public void Pobieranie_wszystkich_uzytkownikow_posortowane()
        {
            var fakeService = new FakeUzytkownicyWSerwisie();
            var controller = new UzytkownicyController(fakeService);

            var result = controller.GetWszyscy();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var uzytkownicy = Assert.IsAssignableFrom<IEnumerable<Uzytkownik>>(okResult.Value);
            Assert.Equal(3, ((List<Uzytkownik>)uzytkownicy).Count);
        }

        [Fact]
        public void Pobieranie_liczby_uzytkowikow()
        {
            var fakeService = new FakeUzytkownicyWSerwisie();
            var controller = new UzytkownicyController(fakeService);

            var result = controller.GetLiczbaUzytkownikow();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var liczba = Assert.IsType<int>(okResult.Value);
            Assert.Equal(3, liczba);
        }
    }
