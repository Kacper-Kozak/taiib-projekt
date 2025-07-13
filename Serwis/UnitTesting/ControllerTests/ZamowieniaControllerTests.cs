using DAL;
using FluentAssertions;
using IBLL;
using Microsoft.EntityFrameworkCore;
using Model;
using API;
using API.Controllers;
using Microsoft.AspNetCore.Mvc;
namespace UnitTesting.ControllerTests;

public class FakeZarzadzanieZamowieniami : IZamowieniaService
{
    private readonly List<Zamowienie> zamowienia = new()
   {
           new Zamowienie { ZamowienieId = 1, Data = new DateTime(2024, 1, 1), PowiazaneZasoby = new List<ZamowienieZasob>()},
           new Zamowienie { ZamowienieId = 2, Data = new DateTime(2024, 2, 1), PowiazaneZasoby = new List<ZamowienieZasob>()}
   };

    public void Aktualizuj(Zamowienie zamowienie)
    {
        throw new NotImplementedException();
    }

    public void Dodaj(Zamowienie zamowienie)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Zamowienie> PobierzPosortowaneZamowienia() =>
        zamowienia.OrderByDescending(z => z.ZamowienieId);
    public IEnumerable<Zamowienie> PobierzZamowieniaSortPoDacieMal(DateTime data) =>
        zamowienia.OrderByDescending(z => z.Data);
    public IEnumerable<Zamowienie> PobierzZamowieniaSortPoDacieRos(DateTime data) =>
        zamowienia.OrderBy(z => z.Data);
    public IEnumerable<Zamowienie> PobierzZamowieniaWgDaty(DateTime data) =>
        zamowienia.Where(z => z.Data.Date == data.Date);

    public Zamowienie PobierzZamowieniePoId(int id)
    {
        throw new NotImplementedException();
    }

    public int PoliczZamowienia() => zamowienia.Count;

    public void Usun(int id)
    {
        throw new NotImplementedException();
    }
}

public class FakeZarzadzanieZamowieniamiEmptyList : IZamowieniaService
{
    private readonly List<Zamowienie> zamowienia = new();

    public void Aktualizuj(Zamowienie zamowienie)
    {
        throw new NotImplementedException();
    }

    public void Dodaj(Zamowienie zamowienie)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Zamowienie> PobierzPosortowaneZamowienia() =>
        zamowienia.OrderByDescending(z => z.ZamowienieId);
    public IEnumerable<Zamowienie> PobierzZamowieniaSortPoDacieMal(DateTime data) =>
        zamowienia.OrderByDescending(z => z.Data);
    public IEnumerable<Zamowienie> PobierzZamowieniaSortPoDacieRos(DateTime data) =>
        zamowienia.OrderBy(z => z.Data);
    public IEnumerable<Zamowienie> PobierzZamowieniaWgDaty(DateTime data) =>
        zamowienia.Where(z => z.Data.Date == data.Date);

    public Zamowienie PobierzZamowieniePoId(int id)
    {
        throw new NotImplementedException();
    }

    public int PoliczZamowienia() => zamowienia.Count;

    public void Usun(int id)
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

    public void Aktualizuj(Zamowienie zamowienie)
    {
        throw new NotImplementedException();
    }

    public void Dodaj(Zamowienie zamowienie)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Zamowienie> PobierzPosortowaneZamowienia() =>
        zamowienia.OrderByDescending(z => z.ZamowienieId);
    public IEnumerable<Zamowienie> PobierzZamowieniaSortPoDacieMal(DateTime data) =>
        zamowienia.OrderByDescending(z => z.Data);
    public IEnumerable<Zamowienie> PobierzZamowieniaSortPoDacieRos(DateTime data) =>
        zamowienia.OrderBy(z => z.Data);
    public IEnumerable<Zamowienie> PobierzZamowieniaWgDaty(DateTime data) =>
        zamowienia.Where(z => z.Data.Date == data.Date);

    public Zamowienie PobierzZamowieniePoId(int id)
    {
        throw new NotImplementedException();
    }

    public int PoliczZamowienia() => zamowienia.Count;

    public void Usun(int id)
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

    public void Aktualizuj(Zamowienie zamowienie)
    {
        throw new NotImplementedException();
    }

    public void Dodaj(Zamowienie zamowienie)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Zamowienie> PobierzPosortowaneZamowienia() =>
        zamowienia.OrderByDescending(z => z.ZamowienieId);
    public IEnumerable<Zamowienie> PobierzZamowieniaSortPoDacieMal(DateTime data) =>
        zamowienia.OrderByDescending(z => z.Data);
    public IEnumerable<Zamowienie> PobierzZamowieniaSortPoDacieRos(DateTime data) =>
        zamowienia.OrderBy(z => z.Data);
    public IEnumerable<Zamowienie> PobierzZamowieniaWgDaty(DateTime data) =>
        zamowienia.Where(z => z.Data.Date == data.Date);

    public Zamowienie PobierzZamowieniePoId(int id)
    {
        throw new NotImplementedException();
    }

    public int PoliczZamowienia() => zamowienia.Count;

    public void Usun(int id)
    {
        throw new NotImplementedException();
    }
}
public class FakeZasobyService : IZasobyService
{
    public void Aktualizuj(Zasob zasob)
    {
        throw new NotImplementedException();
    }

    public void Dodaj(Zasob zasob)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Zasob> PobierzPosortowaneZasoby()
    {
        throw new NotImplementedException();
    }

    public Zasob PobierzZasobPoId(int zasobId)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Zasob> PobierzZasobyPonizejStanu(int minimalnyStanMagazynowy)
    {
        throw new NotImplementedException();
    }

    public int PoliczZasoby()
    {
        throw new NotImplementedException();
    }

    public int SumarycznaIloscZasobow()
    {
        throw new NotImplementedException();
    }

    public void Usun(int id)
    {
        throw new NotImplementedException();
    }
}

public class ZamowieniaControllerTests
{
    [Fact]
    public void Pobieranie_wszystkich_zamowien()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var fakeZasobyService = new FakeZasobyService();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);
        var result = controller.GetWszystkie();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);
        Assert.Equal(2, zamowienia.Count());
    }

    [Fact]
    public void GetLiczbaZamowien_ZwracaPoprawnaLiczbe()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var fakeZasobyService = new FakeZasobyService();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);
        var result = controller.GetLiczbaZamowien();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var liczba = Assert.IsType<int>(okResult.Value);
        Assert.Equal(2, liczba);
    }

    [Fact]
    public void Pobieranie_wszystkich_zamowien_pusta_lista()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var fakeZasobyService = new FakeZasobyService();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);
        var result = controller.GetWszystkie();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);
        Assert.Empty(zamowienia);
    }

    [Fact]
    public void GetLiczbaZamowien_pusta_lista()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var fakeZasobyService = new FakeZasobyService();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);
        var result = controller.GetLiczbaZamowien();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var liczba = Assert.IsType<int>(okResult.Value);
        Assert.Equal(0, liczba);
    }

    [Fact]
    public void Pobieranie_wszystkich_zamowien_jeden_element()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var fakeZasobyService = new FakeZasobyService();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);
        var result = controller.GetWszystkie();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);
        Assert.Single(zamowienia);
        Assert.Equal(1, zamowienia.First().ZamowienieId);
    }

    [Fact]
    public void GetLiczbaZamowien_jeden_element()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var fakeZasobyService = new FakeZasobyService();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);
        var result = controller.GetLiczbaZamowien();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var liczba = Assert.IsType<int>(okResult.Value);
        Assert.Equal(1, liczba);
    }

    [Fact]
    public void GetSortPoDacieMalejaco_zwraca_posortowane_zamowienia()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var fakeZasobyService = new FakeZasobyService();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);
        var result = controller.GetSortPoDacieMalejaco(DateTime.Now);
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);
        Assert.Equal(2, zamowienia.Count());
    }

    [Fact]
    public void GetSortPoDacieRosnaco_zwraca_posortowane_zamowienia()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var fakeZasobyService = new FakeZasobyService();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);
        var result = controller.GetSortPoDacieRosnaco(DateTime.Now);
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);
        Assert.Equal(2, zamowienia.Count());
    }

    [Fact]
    public void GetWgDaty_zwraca_zamowienia_z_konkretnej_daty()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var fakeZasobyService = new FakeZasobyService();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);
        var result = controller.GetWgDaty(new DateTime(2024, 1, 1));
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);
        Assert.Single(zamowienia);
    }

    [Fact]
    public void GetWgDaty_brak_zamowien_z_konkretnej_daty()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var fakeZasobyService = new FakeZasobyService();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);
        var result = controller.GetWgDaty(new DateTime(2025, 1, 1));
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);
        Assert.Empty(zamowienia);
    }

    [Fact]
    public void Pobieranie_wszystkich_zamowien_ekstremalne_wartosci()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var fakeZasobyService = new FakeZasobyService();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);
        var result = controller.GetWszystkie();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var zamowienia = Assert.IsAssignableFrom<IEnumerable<Zamowienie>>(okResult.Value);
        Assert.Equal(2, zamowienia.Count());
    }

    [Fact]
    public void GetLiczbaZamowien_ekstremalne_wartosci()
    {
        var fakeSerwis = new FakeZarzadzanieZamowieniami();
        var fakeZasobyService = new FakeZasobyService();
        var controller = new ZamowieniaController(fakeSerwis, fakeZasobyService);
        var result = controller.GetLiczbaZamowien();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var liczba = Assert.IsType<int>(okResult.Value);
        Assert.Equal(2, liczba);
    }
}