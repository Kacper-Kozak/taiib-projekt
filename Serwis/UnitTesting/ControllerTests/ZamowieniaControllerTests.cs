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

public class FakeZarzadzanieZamowieniamiEmptyList : IZarzadzanieZamowieniami
{
    private readonly List<Zamowienie> zamowienia = new();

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

public class FakeZarzadzanieZamowieniamiSingleItem : IZarzadzanieZamowieniami
{
    private readonly List<Zamowienie> zamowienia = new()
   {
       new Zamowienie { ZamowienieId = 1, Data = new DateTime(2024, 3, 15), PowiazaneZasoby = new List<ZamowienieZasob>()}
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

public class FakeZarzadzanieZamowieniamiNullValues : IZarzadzanieZamowieniami
{
    private readonly List<Zamowienie> zamowienia = new()
   {
       new Zamowienie { ZamowienieId = 1, Data = DateTime.MinValue, PowiazaneZasoby = null},
       new Zamowienie { ZamowienieId = 2, Data = DateTime.MaxValue, PowiazaneZasoby = new List<ZamowienieZasob>()}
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

    [Fact]
    public void Pobieranie_wszystkich_zamowien_pusta_lista()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniamiEmptyList();
        var controller = new ZamowieniaController(fakeSerwis);
        var result = controller.GetWszystkie();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);
        Assert.Empty(zamowienia);
    }

    [Fact]
    public void GetLiczbaZamowien_pusta_lista()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniamiEmptyList();
        var controller = new ZamowieniaController(fakeSerwis);
        var result = controller.GetLiczbaZamowien();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var liczba = Assert.IsType<int>(okResult.Value);
        Assert.Equal(0, liczba);
    }

    [Fact]
    public void Pobieranie_wszystkich_zamowien_jeden_element()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniamiSingleItem();
        var controller = new ZamowieniaController(fakeSerwis);
        var result = controller.GetWszystkie();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);
        Assert.Single(zamowienia);
        Assert.Equal(1, zamowienia.First().ZamowienieId);
    }

    [Fact]
    public void GetLiczbaZamowien_jeden_element()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniamiSingleItem();
        var controller = new ZamowieniaController(fakeSerwis);
        var result = controller.GetLiczbaZamowien();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var liczba = Assert.IsType<int>(okResult.Value);
        Assert.Equal(1, liczba);
    }

    [Fact]
    public void GetSortPoDacieMalejaco_zwraca_posortowane_zamowienia()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var controller = new ZamowieniaController(fakeSerwis);
        var result = controller.GetSortPoDacieMalejaco(DateTime.Now);
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);
        Assert.Equal(2, zamowienia.Count());
    }

    [Fact]
    public void GetSortPoDacieRosnaco_zwraca_posortowane_zamowienia()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var controller = new ZamowieniaController(fakeSerwis);
        var result = controller.GetSortPoDacieRosnaco(DateTime.Now);
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);
        Assert.Equal(2, zamowienia.Count());
    }

    [Fact]
    public void GetWgDaty_zwraca_zamowienia_z_konkretnej_daty()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var controller = new ZamowieniaController(fakeSerwis);
        var result = controller.GetWgDaty(new DateTime(2024, 1, 1));
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);
        Assert.Single(zamowienia);
    }

    [Fact]
    public void GetWgDaty_brak_zamowien_z_konkretnej_daty()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var controller = new ZamowieniaController(fakeSerwis);
        var result = controller.GetWgDaty(new DateTime(2025, 1, 1));
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);
        Assert.Empty(zamowienia);
    }

    [Fact]
    public void Pobieranie_wszystkich_zamowien_ekstremalne_wartosci()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniamiNullValues();
        var controller = new ZamowieniaController(fakeSerwis);
        var result = controller.GetWszystkie();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);
        Assert.Equal(2, zamowienia.Count());
    }

    [Fact]
    public void GetLiczbaZamowien_ekstremalne_wartosci()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniamiNullValues();
        var controller = new ZamowieniaController(fakeSerwis);
        var result = controller.GetLiczbaZamowien();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var liczba = Assert.IsType<int>(okResult.Value);
        Assert.Equal(2, liczba);
    }
}