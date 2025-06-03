using DAL;
using FluentAssertions;
using IBLL;
using Microsoft.EntityFrameworkCore;
using Model;
using API;
using API.Controllers;
using Microsoft.AspNetCore.Mvc;
namespace UnitTesting.ControllerTests;

public class FakeZarzadzanieSprzetem : IZarzadzanieSprzetem
{
    private readonly List<Sprzet> sprzety = new()
           {
               new Sprzet { Nazwa = "Drukarka HP Elipson", NrSeryjny ="EF53452", SprzetId = 1, Typ="Drukarka", ZlecenieId=1},
               new Sprzet { Nazwa = "Myszka Logitech Vertical", NrSeryjny ="34092KD", SprzetId = 2, Typ="Mysz Komputerowa", ZlecenieId=2},
           };
    public IEnumerable<Sprzet> PobierzPosortowaneSprzety()
    {
        return sprzety.OrderBy(s => s.Nazwa);
    }
    public int PoliczSprzety()
    {
        return sprzety.Count;
    }
}

public class FakeZarzadzanieSprzetEmptyList : IZarzadzanieSprzetem
{
    private readonly List<Sprzet> sprzety = new();

    public IEnumerable<Sprzet> PobierzPosortowaneSprzety()
    {
        return sprzety.OrderBy(s => s.Nazwa);
    }
    public int PoliczSprzety()
    {
        return sprzety.Count;
    }
}

public class FakeZarzadzanieSprzetSingleItem : IZarzadzanieSprzetem
{
    private readonly List<Sprzet> sprzety = new()
   {
       new Sprzet { Nazwa = "Jedyny Sprzet", NrSeryjny ="SINGLE001", SprzetId = 1, Typ="Test", ZlecenieId=1}
   };

    public IEnumerable<Sprzet> PobierzPosortowaneSprzety()
    {
        return sprzety.OrderBy(s => s.Nazwa);
    }
    public int PoliczSprzety()
    {
        return sprzety.Count;
    }
}

public class FakeZarzadzanieSprzetNullValues : IZarzadzanieSprzetem
{
    private readonly List<Sprzet> sprzety = new()
   {
       new Sprzet { Nazwa = null, NrSeryjny = null, SprzetId = 1, Typ = null, ZlecenieId = 1},
       new Sprzet { Nazwa = "", NrSeryjny = "", SprzetId = 2, Typ = "", ZlecenieId = 2}
   };

    public IEnumerable<Sprzet> PobierzPosortowaneSprzety()
    {
        return sprzety.OrderBy(s => s.Nazwa);
    }
    public int PoliczSprzety()
    {
        return sprzety.Count;
    }
}

public class SprzetControllerTests
{
    [Fact]
    public void Pobranie_Wszystkiego()
    {
        var fakeService = new FakeZarzadzanieSprzetem();
        var controller = new SprzetController(fakeService);
        var result = controller.GetWszystko();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.NotNull(okResult.Value);
        var sprzety = Assert.IsAssignableFrom<IEnumerable<Sprzet>>(okResult.Value);
        Assert.Equal(2, sprzety.Count());
        Assert.Equal("Drukarka HP Elipson", sprzety.First().Nazwa);
    }

    [Fact]
    public void Pobranie_Liczby_Sprzetow()
    {
        var fakeService = new FakeZarzadzanieSprzetem();
        var controller = new SprzetController(fakeService);
        var result = controller.GetLiczbaSprzetow();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var count = Assert.IsType<int>(okResult.Value);
        Assert.Equal(2, count);
    }

    [Fact]
    public void Pobranie_Wszystkiego_Pusta_Lista()
    {
        var fakeService = new FakeZarzadzanieSprzetEmptyList();
        var controller = new SprzetController(fakeService);
        var result = controller.GetWszystko();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.NotNull(okResult.Value);
        var sprzety = Assert.IsAssignableFrom<IEnumerable<Sprzet>>(okResult.Value);
        Assert.Empty(sprzety);
    }

    [Fact]
    public void Pobranie_Liczby_Sprzetow_Pusta_Lista()
    {
        var fakeService = new FakeZarzadzanieSprzetEmptyList();
        var controller = new SprzetController(fakeService);
        var result = controller.GetLiczbaSprzetow();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var count = Assert.IsType<int>(okResult.Value);
        Assert.Equal(0, count);
    }

    [Fact]
    public void Pobranie_Wszystkiego_Jeden_Element()
    {
        var fakeService = new FakeZarzadzanieSprzetSingleItem();
        var controller = new SprzetController(fakeService);
        var result = controller.GetWszystko();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.NotNull(okResult.Value);
        var sprzety = Assert.IsAssignableFrom<IEnumerable<Sprzet>>(okResult.Value);
        Assert.Single(sprzety);
        Assert.Equal("Jedyny Sprzet", sprzety.First().Nazwa);
    }

    [Fact]
    public void Pobranie_Liczby_Sprzetow_Jeden_Element()
    {
        var fakeService = new FakeZarzadzanieSprzetSingleItem();
        var controller = new SprzetController(fakeService);
        var result = controller.GetLiczbaSprzetow();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var count = Assert.IsType<int>(okResult.Value);
        Assert.Equal(1, count);
    }

    [Fact]
    public void Pobranie_Wszystkiego_Null_I_Puste_Wartosci()
    {
        var fakeService = new FakeZarzadzanieSprzetNullValues();
        var controller = new SprzetController(fakeService);
        var result = controller.GetWszystko();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.NotNull(okResult.Value);
        var sprzety = Assert.IsAssignableFrom<IEnumerable<Sprzet>>(okResult.Value);
        Assert.Equal(2, sprzety.Count());
    }

    [Fact]
    public void Pobranie_Liczby_Sprzetow_Null_I_Puste_Wartosci()
    {
        var fakeService = new FakeZarzadzanieSprzetNullValues();
        var controller = new SprzetController(fakeService);
        var result = controller.GetLiczbaSprzetow();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var count = Assert.IsType<int>(okResult.Value);
        Assert.Equal(2, count);
    }


}