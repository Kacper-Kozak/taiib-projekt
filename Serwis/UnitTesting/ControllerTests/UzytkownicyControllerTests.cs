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
    public IEnumerable<Uzytkownik> PobierzPosortowanychUzytkownikow()
    {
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

public class FakeUzytkownicyWSerwisieEmptyList : IUzytkownicyWSerwisie
{
    public IEnumerable<Uzytkownik> PobierzPosortowanychUzytkownikow()
    {
        return new List<Uzytkownik>();
    }
    public int PoliczUzytkownikow()
    {
        return 0;
    }
}

public class FakeUzytkownicyWSerwisieSingleUser : IUzytkownicyWSerwisie
{
    public IEnumerable<Uzytkownik> PobierzPosortowanychUzytkownikow()
    {
        return new List<Uzytkownik>{
           new Uzytkownik{UzytkownikId = 1, Nazwa = "Jedyny Uzytkownik", Rola=RolaUzytkownika.Klient,
               Zamowienia = new List<Zamowienie>(),
               ZleceniaZleceniodawcy = new List<Zlecenie>(),
               ZleceniaWykonawcy = new List<Zlecenie>()}
       };
    }
    public int PoliczUzytkownikow()
    {
        return 1;
    }
}

public class FakeUzytkownicyWSerwisieNullValues : IUzytkownicyWSerwisie
{
    public IEnumerable<Uzytkownik> PobierzPosortowanychUzytkownikow()
    {
        return new List<Uzytkownik>{
           new Uzytkownik{UzytkownikId = 1, Nazwa = null, Rola=RolaUzytkownika.Klient,
               Zamowienia = null,
               ZleceniaZleceniodawcy = null,
               ZleceniaWykonawcy = null},
           new Uzytkownik{UzytkownikId = 2, Nazwa = "", Rola=RolaUzytkownika.Pracownik,
               Zamowienia = new List<Zamowienie>(),
               ZleceniaZleceniodawcy = new List<Zlecenie>(),
               ZleceniaWykonawcy = new List<Zlecenie>()}
       };
    }
    public int PoliczUzytkownikow()
    {
        return 2;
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

    [Fact]
    public void Pobieranie_wszystkich_uzytkownikow_pusta_lista()
    {
        var fakeService = new FakeUzytkownicyWSerwisieEmptyList();
        var controller = new UzytkownicyController(fakeService);
        var result = controller.GetWszyscy();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var uzytkownicy = Assert.IsAssignableFrom<IEnumerable<Uzytkownik>>(okResult.Value);
        Assert.Empty(uzytkownicy);
    }

    [Fact]
    public void Pobieranie_liczby_uzytkownikow_pusta_lista()
    {
        var fakeService = new FakeUzytkownicyWSerwisieEmptyList();
        var controller = new UzytkownicyController(fakeService);
        var result = controller.GetLiczbaUzytkownikow();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var liczba = Assert.IsType<int>(okResult.Value);
        Assert.Equal(0, liczba);
    }

    [Fact]
    public void Pobieranie_wszystkich_uzytkownikow_jeden_element()
    {
        var fakeService = new FakeUzytkownicyWSerwisieSingleUser();
        var controller = new UzytkownicyController(fakeService);
        var result = controller.GetWszyscy();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var uzytkownicy = Assert.IsAssignableFrom<IEnumerable<Uzytkownik>>(okResult.Value);
        Assert.Single(uzytkownicy);
        Assert.Equal("Jedyny Uzytkownik", uzytkownicy.First().Nazwa);
    }

    [Fact]
    public void Pobieranie_liczby_uzytkownikow_jeden_element()
    {
        var fakeService = new FakeUzytkownicyWSerwisieSingleUser();
        var controller = new UzytkownicyController(fakeService);
        var result = controller.GetLiczbaUzytkownikow();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var liczba = Assert.IsType<int>(okResult.Value);
        Assert.Equal(1, liczba);
    }

    [Fact]
    public void Pobieranie_wszystkich_uzytkownikow_null_i_puste_wartosci()
    {
        var fakeService = new FakeUzytkownicyWSerwisieNullValues();
        var controller = new UzytkownicyController(fakeService);
        var result = controller.GetWszyscy();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var uzytkownicy = Assert.IsAssignableFrom<IEnumerable<Uzytkownik>>(okResult.Value);
        Assert.Equal(2, ((List<Uzytkownik>)uzytkownicy).Count);
    }

    [Fact]
    public void Pobieranie_liczby_uzytkownikow_null_i_puste_wartosci()
    {
        var fakeService = new FakeUzytkownicyWSerwisieNullValues();
        var controller = new UzytkownicyController(fakeService);
        var result = controller.GetLiczbaUzytkownikow();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var liczba = Assert.IsType<int>(okResult.Value);
        Assert.Equal(2, liczba);
    }

}