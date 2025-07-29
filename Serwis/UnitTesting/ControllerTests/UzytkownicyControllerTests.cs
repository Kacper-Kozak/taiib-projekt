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
using DAL.DTOs;

namespace UnitTesting.ControllerTests
{
    public class FakeUzytkownicyWSerwisieFull : IUzytkownicyService
    {
        private List<Uzytkownik> uzytkownicy = new List<Uzytkownik>
    {
        new Uzytkownik{ UzytkownikId = 1, Nazwa = "Jan Poloniusz", Rola = RolaUzytkownika.Pracownik, Haslo = "haslo1" },
        new Uzytkownik{ UzytkownikId = 2, Nazwa = "Ewelina1999", Rola = RolaUzytkownika.Klient, Haslo = "haslo2" },
        new Uzytkownik{ UzytkownikId = 3, Nazwa = "Marcin Nowak", Rola = RolaUzytkownika.Klient, Haslo = "haslo3" }
    };
        public async Task Aktualizuj(Uzytkownik uzytkownik)
        {
            var istniejący = uzytkownicy.FirstOrDefault(u => u.UzytkownikId == uzytkownik.UzytkownikId);
            if (istniejący != null)
            {
                istniejący.Nazwa = uzytkownik.Nazwa;
                istniejący.Rola = uzytkownik.Rola;
                istniejący.Haslo = uzytkownik.Haslo;
            }
            await Task.CompletedTask;
        }
        public async Task Dodaj(Uzytkownik uzytkownik)
        {
            uzytkownik.UzytkownikId = uzytkownicy.Max(u => u.UzytkownikId) + 1;
            uzytkownicy.Add(uzytkownik);
            await Task.CompletedTask;
        }
        public Task<int> PoliczUzytkownikow()
        {
            return Task.FromResult(uzytkownicy.Count);
        }

        public async Task Usun(int id)
        {
            var user = uzytkownicy.FirstOrDefault(u => u.UzytkownikId == id);
            if (user != null)
            {
                uzytkownicy.Remove(user);
            }
            await Task.CompletedTask;
        }
        public Task<Uzytkownik?> PobierzPoId(int id)
        {
            return Task.FromResult(uzytkownicy.FirstOrDefault(u => u.UzytkownikId == id));
        }
        public Task<IEnumerable<Uzytkownik>> PobierzPosortowanychUzytkownikow()
        {
            return Task.FromResult<IEnumerable<Uzytkownik>>(uzytkownicy.OrderBy(u => u.Nazwa).ToList());
        }
        public Task<IEnumerable<Uzytkownik>> PobierzWszystkich()
        {
            return Task.FromResult<IEnumerable<Uzytkownik>>(uzytkownicy.ToList());
        }

        public Task<bool> SprawdzHaslo(int id, string haslo)
        {
            var user = uzytkownicy.FirstOrDefault(u => u.UzytkownikId == id);
            if (user == null) return Task.FromResult(false);
            return Task.FromResult(user.Haslo == haslo);
        }
        public Task<string> LoginAsync(LoginFormDTO loginFormDTO)
        {
            throw new NotImplementedException();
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
        public async Task Pobieranie_wszystkich_uzytkownikow_posortowane()
        {
            var result = await controller.GetWszyscy();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var uzytkownicy = Assert.IsAssignableFrom<IEnumerable<Uzytkownik>>(okResult.Value);
            Assert.Equal(3, uzytkownicy.Count());
            var sortedList = uzytkownicy.ToList();
            Assert.Equal("Ewelina1999", sortedList[0].Nazwa);
            Assert.Equal("Jan Poloniusz", sortedList[1].Nazwa);
            Assert.Equal("Marcin Nowak", sortedList[2].Nazwa);
        }
        [Fact]
        public async Task Pobieranie_liczby_uzytkownikow()
        {
            var result = await controller.GetLiczbaUzytkownikow();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var liczba = Assert.IsType<int>(okResult.Value);
            Assert.Equal(3, liczba);
        }

        [Fact]
        public async Task Pobieranie_uzytkownika_po_id_istniejacy()
        {
            var result = await controller.GetPoId(1);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var uzytkownik = Assert.IsType<Uzytkownik>(okResult.Value);
            Assert.Equal(1, uzytkownik.UzytkownikId);
            Assert.Equal("Jan Poloniusz", uzytkownik.Nazwa);
        }
        [Fact]
        public async Task Pobieranie_uzytkownika_po_id_brak()
        {
            var result = await controller.GetPoId(999);
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Dodanie_uzytkownika_zwraca_CreatedAtAction()
        {
            var nowy = new UzytkownikDTO
            {
                Nazwa = "Nowy Uzytkownik",
                Rola = RolaUzytkownika.Klient,
                Haslo = "haslo10"
            };
            var result = await controller.Dodaj(nowy);
            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var zwrocony = Assert.IsType<Uzytkownik>(createdResult.Value);
            Assert.Equal("Nowy Uzytkownik", zwrocony.Nazwa);
            Assert.Equal(4, await fakeService.PoliczUzytkownikow());
        }
        [Fact]
        public async Task Usuniecie_uzytkownika_zwraca_NoContent()
        {
            var result = await controller.Usun(1);
            Assert.IsType<NoContentResult>(result);
            var poUsunieciu = await controller.GetPoId(1);
            Assert.IsType<NotFoundResult>(poUsunieciu.Result);
            Assert.Equal(2, await fakeService.PoliczUzytkownikow());
        }

        [Fact]
        public async Task SprawdzHaslo_poprawne_zwraca_true()
        {
            var request = new SprawdzHasloRequest { Id = 1, Haslo = "haslo1" };
            var result = await controller.SprawdzHaslo(request);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var wynik = Assert.IsType<bool>(okResult.Value);
            Assert.True(wynik);
        }
        [Fact]
        public async Task SprawdzHaslo_niepoprawne_zwraca_false()
        {
            var request = new SprawdzHasloRequest { Id = 1, Haslo = "zlehaslo" };
            var result = await controller.SprawdzHaslo(request);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var wynik = Assert.IsType<bool>(okResult.Value);
            Assert.False(wynik);
        }

        [Fact]
        public async Task SprawdzHaslo_nieistniejacy_uzytkownik_zwraca_NotFound()
        {
            var request = new SprawdzHasloRequest { Id = 999, Haslo = "cokolwiek" };
            var result = await controller.SprawdzHaslo(request);
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }
        [Fact]
        public async Task Aktualizacja_uzytkownika_istniejacego_zwraca_NoContent()
        {
            var uzytkownikDto = new UzytkownikDTO
            {
                Nazwa = "ZmienionaNazwa",
                Haslo = "tajne1",
                Rola = RolaUzytkownika.Klient
            };
            var result = await controller.Aktualizuj(1, uzytkownikDto);
            Assert.IsType<NoContentResult>(result);
            var zaktualizowany = await fakeService.PobierzPoId(1);
            Assert.Equal("ZmienionaNazwa", zaktualizowany.Nazwa);
            Assert.Equal(RolaUzytkownika.Klient, zaktualizowany.Rola);
        }

        [Fact]
        public async Task Aktualizacja_uzytkownika_bez_hasla_nie_zmienia_hasla()
        {
            var originalUser = await fakeService.PobierzPoId(1);
            var originalPassword = originalUser.Haslo;
            var uzytkownikDto = new UzytkownikDTO
            {
                Nazwa = "ZmienionaNazwa",
                Rola = RolaUzytkownika.Klient
            };
            var result = await controller.Aktualizuj(1, uzytkownikDto);
            Assert.IsType<NoContentResult>(result);
            var zaktualizowany = await fakeService.PobierzPoId(1);
            Assert.Equal(originalPassword, zaktualizowany.Haslo);
        }
        [Fact]
        public async Task GetWszyscyBezSortowania_zwraca_wszystkich_uzytkownikow()
        {
            var result = await controller.GetWszyscyBezSortowania();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var uzytkownicy = Assert.IsAssignableFrom<IEnumerable<Uzytkownik>>(okResult.Value);
            Assert.Equal(3, uzytkownicy.Count());
        }
    }
}