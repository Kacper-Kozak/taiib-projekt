using DAL;
using FluentAssertions;
using IBLL;
using Microsoft.EntityFrameworkCore;
using Model;
using API;
using API.Controllers;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
namespace UnitTesting.ControllerTests;

public class FakeZarzadzanieZamowieniami : IZamowieniaService
{
    private readonly List<Zamowienie> zamowienia = new()
    {
        new Zamowienie { ZamowienieId = 1, Data = new DateTime(2024, 1, 1), PowiazaneZasoby = new List<ZamowienieZasob>()},
        new Zamowienie { ZamowienieId = 2, Data = new DateTime(2024, 2, 1), PowiazaneZasoby = new List<ZamowienieZasob>()}
    };

    public Task Aktualizuj(Zamowienie zamowienie)
    {
        throw new NotImplementedException();
    }

    public Task Dodaj(Zamowienie zamowienie)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Zamowienie>> PobierzPosortowaneZamowienia() =>
        Task.FromResult(zamowienia.OrderByDescending(z => z.ZamowienieId).AsEnumerable());

    public Task<IEnumerable<Zamowienie>> PobierzZamowieniaSortPoDacieMal(DateTime data) =>
        Task.FromResult(zamowienia.OrderByDescending(z => z.Data).AsEnumerable());

    public Task<IEnumerable<Zamowienie>> PobierzZamowieniaSortPoDacieRos(DateTime data) =>
        Task.FromResult(zamowienia.OrderBy(z => z.Data).AsEnumerable());

    public Task<IEnumerable<Zamowienie>> PobierzZamowieniaWgDaty(DateTime data) =>
        Task.FromResult(zamowienia.Where(z => z.Data.Date == data.Date).AsEnumerable());

    public Task<Zamowienie?> PobierzZamowieniePoId(int id)
    {
        throw new NotImplementedException();
    }

    public Task<int> PoliczZamowienia() => Task.FromResult(zamowienia.Count);

    public Task Usun(int id)
    {
        throw new NotImplementedException();
    }
}

public class FakeZarzadzanieZamowieniamiEmptyList : IZamowieniaService
{
    private readonly List<Zamowienie> zamowienia = new();

    public Task Aktualizuj(Zamowienie zamowienie)
    {
        throw new NotImplementedException();
    }

    public Task Dodaj(Zamowienie zamowienie)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Zamowienie>> PobierzPosortowaneZamowienia() =>
        Task.FromResult(zamowienia.OrderByDescending(z => z.ZamowienieId).AsEnumerable());

    public Task<IEnumerable<Zamowienie>> PobierzZamowieniaSortPoDacieMal(DateTime data) =>
        Task.FromResult(zamowienia.OrderByDescending(z => z.Data).AsEnumerable());

    public Task<IEnumerable<Zamowienie>> PobierzZamowieniaSortPoDacieRos(DateTime data) =>
        Task.FromResult(zamowienia.OrderBy(z => z.Data).AsEnumerable());

    public Task<IEnumerable<Zamowienie>> PobierzZamowieniaWgDaty(DateTime data) =>
        Task.FromResult(zamowienia.Where(z => z.Data.Date == data.Date).AsEnumerable());

    public Task<Zamowienie?> PobierzZamowieniePoId(int id)
    {
        throw new NotImplementedException();
    }

    public Task<int> PoliczZamowienia() => Task.FromResult(zamowienia.Count);

    public Task Usun(int id)
    {
        throw new NotImplementedException();
    }
}

public class FakeZarzadzanieZamowieniamiSingleItem : IZamowieniaService
{
    private readonly List<Zamowienie> zamowienia = new()
    {
        new Zamowienie { ZamowienieId = 1, Data = new DateTime(2024, 3, 15), PowiazaneZasoby = new List<ZamowienieZasob>()}
    };

    public Task Aktualizuj(Zamowienie zamowienie)
    {
        throw new NotImplementedException();
    }

    public Task Dodaj(Zamowienie zamowienie)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Zamowienie>> PobierzPosortowaneZamowienia() =>
        Task.FromResult(zamowienia.OrderByDescending(z => z.ZamowienieId).AsEnumerable());

    public Task<IEnumerable<Zamowienie>> PobierzZamowieniaSortPoDacieMal(DateTime data) =>
        Task.FromResult(zamowienia.OrderByDescending(z => z.Data).AsEnumerable());

    public Task<IEnumerable<Zamowienie>> PobierzZamowieniaSortPoDacieRos(DateTime data) =>
        Task.FromResult(zamowienia.OrderBy(z => z.Data).AsEnumerable());

    public Task<IEnumerable<Zamowienie>> PobierzZamowieniaWgDaty(DateTime data) =>
        Task.FromResult(zamowienia.Where(z => z.Data.Date == data.Date).AsEnumerable());

    public Task<Zamowienie?> PobierzZamowieniePoId(int id)
    {
        throw new NotImplementedException();
    }

    public Task<int> PoliczZamowienia() => Task.FromResult(zamowienia.Count);

    public Task Usun(int id)
    {
        throw new NotImplementedException();
    }
}

public class FakeZarzadzanieZamowieniamiNullValues : IZamowieniaService
{
    private readonly List<Zamowienie> zamowienia = new()
    {
        new Zamowienie { ZamowienieId = 1, Data = DateTime.MinValue, PowiazaneZasoby = null},
        new Zamowienie { ZamowienieId = 2, Data = DateTime.MaxValue, PowiazaneZasoby = new List<ZamowienieZasob>()}
    };

    public Task Aktualizuj(Zamowienie zamowienie)
    {
        throw new NotImplementedException();
    }

    public Task Dodaj(Zamowienie zamowienie)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Zamowienie>> PobierzPosortowaneZamowienia() =>
        Task.FromResult(zamowienia.OrderByDescending(z => z.ZamowienieId).AsEnumerable());

    public Task<IEnumerable<Zamowienie>> PobierzZamowieniaSortPoDacieMal(DateTime data) =>
        Task.FromResult(zamowienia.OrderByDescending(z => z.Data).AsEnumerable());

    public Task<IEnumerable<Zamowienie>> PobierzZamowieniaSortPoDacieRos(DateTime data) =>
        Task.FromResult(zamowienia.OrderBy(z => z.Data).AsEnumerable());

    public Task<IEnumerable<Zamowienie>> PobierzZamowieniaWgDaty(DateTime data) =>
        Task.FromResult(zamowienia.Where(z => z.Data.Date == data.Date).AsEnumerable());

    public Task<Zamowienie?> PobierzZamowieniePoId(int id)
    {
        throw new NotImplementedException();
    }

    public Task<int> PoliczZamowienia() => Task.FromResult(zamowienia.Count);

    public Task Usun(int id)
    {
        throw new NotImplementedException();
    }
}

public class FakeZasobyService : IZasobyService
{
    public Task Aktualizuj(Zasob zasob)
    {
        throw new NotImplementedException();
    }

    public Task Dodaj(Zasob zasob)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Zasob>> PobierzPosortowaneZasoby()
    {
        throw new NotImplementedException();
    }

    public Task<Zasob?> PobierzZasobPoId(int zasobId)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Zasob>> PobierzZasobyPonizejStanu(int minimalnyStanMagazynowy)
    {
        throw new NotImplementedException();
    }

    public Task<int> PoliczZasoby()
    {
        throw new NotImplementedException();
    }

    public Task<int> SumarycznaIloscZasobow()
    {
        throw new NotImplementedException();
    }

    public Task Usun(int id)
    {
        throw new NotImplementedException();
    }
}

public class ZamowieniaControllerTests
{
    private readonly FakeZasobyService fakeZasobyService = new();

    [Fact]
    public async Task Pobieranie_wszystkich_zamowien()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);

        var result = await controller.GetWszystkie();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);

        Assert.Equal(2, zamowienia.Count());
    }

    [Fact]
    public async Task Pobieranie_wszystkich_zamowien_pusta_lista()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniamiEmptyList();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);

        var result = await controller.GetWszystkie();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);

        Assert.Empty(zamowienia);
    }

    [Fact]
    public async Task Pobieranie_wszystkich_zamowien_jeden_element()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniamiSingleItem();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);

        var result = await controller.GetWszystkie();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);

        Assert.Single(zamowienia);
        Assert.Equal(1, zamowienia.First().ZamowienieId);
    }

    [Fact]
    public async Task GetLiczbaZamowien_ZwracaPoprawnaLiczbe()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);

        var result = await controller.GetLiczbaZamowien();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var liczba = Assert.IsType<int>(okResult.Value);

        Assert.Equal(2, liczba);
    }

    [Fact]
    public async Task GetLiczbaZamowien_pusta_lista()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniamiEmptyList();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);

        var result = await controller.GetLiczbaZamowien();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var liczba = Assert.IsType<int>(okResult.Value);

        Assert.Equal(0, liczba);
    }

    [Fact]
    public async Task GetLiczbaZamowien_jeden_element()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniamiSingleItem();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);

        var result = await controller.GetLiczbaZamowien();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var liczba = Assert.IsType<int>(okResult.Value);

        Assert.Equal(1, liczba);
    }

    [Fact]
    public async Task GetSortPoDacieMalejaco_zwraca_posortowane_zamowienia()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);

        var result = await controller.GetSortPoDacieMalejaco(DateTime.Now);
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);

        Assert.Equal(2, zamowienia.Count());
        Assert.True(zamowienia.First().Data >= zamowienia.Last().Data);
    }

    [Fact]
    public async Task GetSortPoDacieRosnaco_zwraca_posortowane_zamowienia()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);

        var result = await controller.GetSortPoDacieRosnaco(DateTime.Now);
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);

        Assert.Equal(2, zamowienia.Count());
        Assert.True(zamowienia.First().Data <= zamowienia.Last().Data);
    }

    [Fact]
    public async Task GetWgDaty_zwraca_zamowienia_z_konkretnej_daty()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);

        var result = await controller.GetWgDaty(new DateTime(2024, 1, 1));
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);

        Assert.Single(zamowienia);
        Assert.Equal(new DateTime(2024, 1, 1), zamowienia.First().Data);
    }

    [Fact]
    public async Task GetWgDaty_brak_zamowien_z_konkretnej_daty()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);

        var result = await controller.GetWgDaty(new DateTime(2030, 1, 1));
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);

        Assert.Empty(zamowienia);
    }

    [Fact]
    public async Task Pobieranie_wszystkich_zamowien_ekstremalne_wartosci()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniamiNullValues();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);

        var result = await controller.GetWszystkie();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);

        Assert.Equal(2, zamowienia.Count());
        Assert.Contains(zamowienia, z => z.Data == DateTime.MinValue);
        Assert.Contains(zamowienia, z => z.Data == DateTime.MaxValue);
    }

    [Fact]
    public async Task GetLiczbaZamowien_ekstremalne_wartosci()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniamiNullValues();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);

        var result = await controller.GetLiczbaZamowien();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var liczba = Assert.IsType<int>(okResult.Value);

        Assert.Equal(2, liczba);
    }
}