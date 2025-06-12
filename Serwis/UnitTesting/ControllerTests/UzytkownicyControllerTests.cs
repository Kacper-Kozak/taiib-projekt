using System;
using System.Collections.Generic;
using System.Linq;
using API.Controllers;
using FluentAssertions;
using IBLL;
using Microsoft.AspNetCore.Mvc;
using Model;
using Xunit;
using API.DTO;

namespace UnitTesting.ControllerTests
{
    public class FakeUzytkownicyWSerwisieFull : IUzytkownicyWSerwisie
    {
        private List<Uzytkownik> uzytkownicy = new List<Uzytkownik>
        {
            new Uzytkownik{ UzytkownikId = 1, Nazwa = "Jan Poloniusz", Rola = RolaUzytkownika.Pracownik, Haslo = "haslo1" },
            new Uzytkownik{ UzytkownikId = 2, Nazwa = "Ewelina1999", Rola = RolaUzytkownika.Klient, Haslo = "haslo2" },
            new Uzytkownik{ UzytkownikId = 3, Nazwa = "Marcin Nowak", Rola = RolaUzytkownika.Klient, Haslo = "haslo3" }
        };

        public void Aktualizuj(Uzytkownik uzytkownik)
        {
            var istniejący = uzytkownicy.FirstOrDefault(u => u.UzytkownikId == uzytkownik.UzytkownikId);
            if (istniejący != null)
            {
                istniejący.Nazwa = uzytkownik.Nazwa;
                istniejący.Rola = uzytkownik.Rola;
                istniejący.Haslo = uzytkownik.Haslo;
            }
        }

        public void Dodaj(Uzytkownik uzytkownik)
        {
            uzytkownik.UzytkownikId = uzytkownicy.Max(u => u.UzytkownikId) + 1;
            uzytkownicy.Add(uzytkownik);
        }

        public int PoliczUzytkownikow()
        {
            return uzytkownicy.Count;
        }

        public void Usun(int id)
        {
            var user = uzytkownicy.FirstOrDefault(u => u.UzytkownikId == id);
            if (user != null)
            {
                uzytkownicy.Remove(user);
            }
        }

        public Uzytkownik PobierzPoId(int id)
        {
            return uzytkownicy.FirstOrDefault(u => u.UzytkownikId == id);
        }

        public IEnumerable<Uzytkownik> PobierzPosortowanychUzytkownikow()
        {
            return uzytkownicy.OrderBy(u => u.Nazwa).ToList();
        }

        public IEnumerable<Uzytkownik> PobierzWszystkich()
        {
            return uzytkownicy.ToList();
        }

        public bool SprawdzHaslo(int id, string haslo)
        {
            var user = uzytkownicy.FirstOrDefault(u => u.UzytkownikId == id);
            if (user == null) return false;
            return user.Haslo == haslo;
        }
    }

    public class UzytkownicyControllerTests
    {
        private readonly FakeUzytkownicyWSerwisieFull fakeService;
        private readonly UzytkownicyController controller;

        public UzytkownicyControllerTests()
        {
            fakeService = new FakeUzytkownicyWSerwisieFull();
            controller = new UzytkownicyController(fakeService);
        }

        [Fact]
        public void Pobieranie_wszystkich_uzytkownikow_posortowane()
        {
            var result = controller.GetWszyscy();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var uzytkownicy = Assert.IsAssignableFrom<IEnumerable<Uzytkownik>>(okResult.Value);

            Assert.Equal(3, uzytkownicy.Count());
            var sortedList = uzytkownicy.ToList();
            Assert.Equal("Ewelina1999", sortedList[0].Nazwa);
            Assert.Equal("Jan Poloniusz", sortedList[1].Nazwa);
            Assert.Equal("Marcin Nowak", sortedList[2].Nazwa);
        }

        [Fact]
        public void Pobieranie_liczby_uzytkownikow()
        {
            var result = controller.GetLiczbaUzytkownikow();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var liczba = Assert.IsType<int>(okResult.Value);

            Assert.Equal(3, liczba);
        }

        [Fact]
        public void Pobieranie_uzytkownika_po_id_istniejacy()
        {
            var result = controller.GetPoId(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var uzytkownik = Assert.IsType<Uzytkownik>(okResult.Value);

            Assert.Equal(1, uzytkownik.UzytkownikId);
            Assert.Equal("Jan Poloniusz", uzytkownik.Nazwa);
        }

        [Fact]
        public void Pobieranie_uzytkownika_po_id_brak()
        {
            var result = controller.GetPoId(999);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public void Dodanie_uzytkownika_zwraca_CreatedAtAction()
        {
            var nowy = new UzytkownikDto
            {
                Nazwa = "Nowy Uzytkownik",
                Rola = RolaUzytkownika.Klient,
                Haslo = "haslo10"
            };

            var result = controller.Dodaj(nowy);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var zwrocony = Assert.IsType<Uzytkownik>(createdResult.Value);

            Assert.Equal("Nowy Uzytkownik", zwrocony.Nazwa);
            Assert.Equal(4, fakeService.PoliczUzytkownikow());
        }

        [Fact]
        public void Usuniecie_uzytkownika_zwraca_NoContent()
        {
            var result = controller.Usun(1);

            Assert.IsType<NoContentResult>(result);

            var poUsunieciu = controller.GetPoId(1);
            Assert.IsType<NotFoundResult>(poUsunieciu.Result);
            Assert.Equal(2, fakeService.PoliczUzytkownikow());
        }

        [Fact]
        public void SprawdzHaslo_poprawne_zwraca_true()
        {
            var request = new SprawdzHasloRequest { Id = 1, Haslo = "haslo1" };

            var result = controller.SprawdzHaslo(request);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var wynik = Assert.IsType<bool>(okResult.Value);
            Assert.True(wynik);
        }

        [Fact]
        public void SprawdzHaslo_niepoprawne_zwraca_false()
        {
            var request = new SprawdzHasloRequest { Id = 1, Haslo = "zlehaslo" };

            var result = controller.SprawdzHaslo(request);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var wynik = Assert.IsType<bool>(okResult.Value);
            Assert.False(wynik);
        }

        [Fact]
        public void SprawdzHaslo_nieistniejacy_uzytkownik_zwraca_NotFound()
        {
            var request = new SprawdzHasloRequest { Id = 999, Haslo = "cokolwiek" };

            var result = controller.SprawdzHaslo(request);

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public void Aktualizacja_uzytkownika_istniejacego_zwraca_NoContent()
        {
            var uzytkownikDto = new UzytkownikDto
            {
                Nazwa = "ZmienionaNazwa",
                Haslo = "tajne1",
                Rola = RolaUzytkownika.Klient
            };

            var result = controller.Aktualizuj(1, uzytkownikDto);

            Assert.IsType<NoContentResult>(result);

            var zaktualizowany = fakeService.PobierzPoId(1);
            Assert.Equal("ZmienionaNazwa", zaktualizowany.Nazwa);
            Assert.Equal(RolaUzytkownika.Klient, zaktualizowany.Rola);
        }

        [Fact]
        public void Aktualizacja_uzytkownika_bez_hasla_nie_zmienia_hasla()
        {
            var originalUser = fakeService.PobierzPoId(1);
            var originalPassword = originalUser.Haslo;

            var uzytkownikDto = new UzytkownikDto
            {
                Nazwa = "ZmienionaNazwa",
                Rola = RolaUzytkownika.Klient
            };

            var result = controller.Aktualizuj(1, uzytkownikDto);

            Assert.IsType<NoContentResult>(result);

            var zaktualizowany = fakeService.PobierzPoId(1);
            Assert.Equal(originalPassword, zaktualizowany.Haslo);
        }

        [Fact]
        public void GetWszyscyBezSortowania_zwraca_wszystkich_uzytkownikow()
        {
            var result = controller.GetWszyscyBezSortowania();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var uzytkownicy = Assert.IsAssignableFrom<IEnumerable<Uzytkownik>>(okResult.Value);
            Assert.Equal(3, uzytkownicy.Count());
        }
    }
}