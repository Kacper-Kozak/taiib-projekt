using DAL;
using FluentAssertions;
using IBLL;
using Microsoft.EntityFrameworkCore;
using Model;
using API;
using API.Controllers;
using Microsoft.AspNetCore.Mvc;
namespace UnitTesting.Repository;

public class SprzetControllerTests
{
    // Fake Serwis
    private class FakeZarzadzanieSprzetem : IZarzadzanieSprzetem
    {
        private readonly List<Sprzet> sprzety = new()
            {
                new Sprzet { Nazwa = "Drukarka HP Elipson", NrSeryjny ="EF53452", SprzetId = 1, Typ="Drukarka", ZlecenieId=1},
                new Sprzet { Nazwa = "Myszka Logitech Vertical", NrSeryjny ="34092KD", SprzetId = 2, Typ="Mysz Komputerowa", ZlecenieId=2},
            };

        public IEnumerable<Sprzet> PobierzWszystkoPosortowane()
        {
            return sprzety.OrderBy(s => s.Nazwa);
        }

        public int PoliczSprzety()
        {
            return sprzety.Count;
        }
    }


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

}