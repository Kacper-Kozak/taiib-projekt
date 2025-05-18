using DAL;
using FluentAssertions;
using IBLL;
using Microsoft.EntityFrameworkCore;
using Model;
using API;
using API.Controllers;
using Microsoft.AspNetCore.Mvc;
namespace UnitTesting.ControllerTests;


public class FakeZarzadzanieZamowieniami : IZarzadzanieZamowieniami
{
    private readonly List<Zamowienie> zamowienia = new()
    {
            new Zamowienie { ZamowienieId = 1, Data = new DateTime(2024, 1, 1), PowiazaneZasoby = new List<ZamowienieZasob>()},
            new Zamowienie { ZamowienieId = 2, Data = new DateTime(2024, 2, 1), PowiazaneZasoby = new List<ZamowienieZasob>()}
    };

    public IEnumerable<Zamowienie> PobierzPosortowaneZamowienia() =>
        zamowienia.OrderByDescending(z => z.ZamowienieId);

    public IEnumerable<Zamowienie> PobierzZamowieniaSortPoDacieMal(DateTime data) =>
        zamowienia.OrderByDescending(z => z.Data);

    public IEnumerable<Zamowienie> PobierzZamowieniaSortPoDacieRos(DateTime data) =>
        zamowienia.OrderBy(z => z.Data);

    public IEnumerable<Zamowienie> PobierzZamowieniaWgDaty(DateTime data) =>
        zamowienia.Where(z => z.Data.Date == data.Date);

    public int PoliczZamowienia() => zamowienia.Count;
}

public class ZamowieniaControllerTests
    {
    [Fact]
    public void Pobieranie_wszystkich_zamowien()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var controller = new ZamowieniaController(fakeSerwis);

        var result = controller.GetWszystkie();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);
        Assert.Equal(2, zamowienia.Count());
    }

    [Fact]
    public void GetLiczbaZamowien_ZwracaPoprawnaLiczbe()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var controller = new ZamowieniaController(fakeSerwis);

        var result = controller.GetLiczbaZamowien();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var liczba = Assert.IsType<int>(okResult.Value);
        Assert.Equal(2, liczba);
    }
}
