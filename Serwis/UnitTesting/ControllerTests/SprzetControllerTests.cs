using DAL;
using FluentAssertions;
using IBLL;
using Microsoft.EntityFrameworkCore;
using Model;
using API;
using API.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace UnitTesting.ControllerTests;

public class FakeZarzadzanieSprzetem : ISprzetService
{
    private readonly List<Sprzet> sprzety = new()
           {
               new Sprzet { Nazwa = "Drukarka HP Elipson", NrSeryjny ="EF53452", SprzetId = 1, Typ="Drukarka", ZlecenieId=1},
               new Sprzet { Nazwa = "Myszka Logitech Vertical", NrSeryjny ="34092KD", SprzetId = 2, Typ="Mysz Komputerowa", ZlecenieId=2},
           };

    public void Aktualizuj(Sprzet sprzet)
    {
        throw new NotImplementedException();
    }

    public void Dodaj(Sprzet sprzet)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Sprzet> PobierzPosortowaneSprzety()
    {
        return sprzety.OrderBy(s => s.Nazwa);
    }

    public Sprzet PobierzSprzetPoId(int id)
    {
        throw new NotImplementedException();
    }

    public int PoliczSprzety()
    {
        return sprzety.Count;
    }

    public void Usun(int id)
    {
        throw new NotImplementedException();
    }
}

public class FakeZarzadzanieSprzetEmptyList : ISprzetService
{
    private readonly List<Sprzet> sprzety = new();

    public void Aktualizuj(Sprzet sprzet)
    {
        throw new NotImplementedException();
    }

    public void Dodaj(Sprzet sprzet)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Sprzet> PobierzPosortowaneSprzety()
    {
        return sprzety.OrderBy(s => s.Nazwa);
    }

    public Sprzet PobierzSprzetPoId(int id)
    {
        throw new NotImplementedException();
    }

    public int PoliczSprzety()
    {
        return sprzety.Count;
    }

    public void Usun(int id)
    {
        throw new NotImplementedException();
    }
}

public class FakeZarzadzanieSprzetSingleItem : ISprzetService
{
    private readonly List<Sprzet> sprzety = new()
   {
       new Sprzet { Nazwa = "Jedyny Sprzet", NrSeryjny ="SINGLE001", SprzetId = 1, Typ="Test", ZlecenieId=1}
   };

    public void Aktualizuj(Sprzet sprzet)
    {
        throw new NotImplementedException();
    }

    public void Dodaj(Sprzet sprzet)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Sprzet> PobierzPosortowaneSprzety()
    {
        return sprzety.OrderBy(s => s.Nazwa);
    }

    public Sprzet PobierzSprzetPoId(int id)
    {
        throw new NotImplementedException();
    }

    public int PoliczSprzety()
    {
        return sprzety.Count;
    }

    public void Usun(int id)
    {
        throw new NotImplementedException();
    }
}

public class FakeZarzadzanieSprzetNullValues : ISprzetService
{
    private readonly List<Sprzet> sprzety = new()
   {
       new Sprzet { Nazwa = null, NrSeryjny = null, SprzetId = 1, Typ = null, ZlecenieId = 1},
       new Sprzet { Nazwa = "", NrSeryjny = "", SprzetId = 2, Typ = "", ZlecenieId = 2}
   };

    public void Aktualizuj(Sprzet sprzet)
    {
        throw new NotImplementedException();
    }

    public void Dodaj(Sprzet sprzet)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Sprzet> PobierzPosortowaneSprzety()
    {
        return sprzety.OrderBy(s => s.Nazwa);
    }

    public Sprzet PobierzSprzetPoId(int id)
    {
        throw new NotImplementedException();
    }

    public int PoliczSprzety()
    {
        return sprzety.Count;
    }

    public void Usun(int id)
    {
        throw new NotImplementedException();
    }
}

public class FakeZleceniaService : IZleceniaService
{
    public Task Aktualizuj(Zlecenie zlecenie)
    {
        throw new NotImplementedException();
    }

    public Task Dodaj(Zlecenie zlecenie)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Zlecenie>> PobierzPosortowaneZlecenia()
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Zlecenie>> PobierzZleceniaUzytkownika(int uzytkownikId, bool jakoZleceniodawca)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Zlecenie>> PobierzZleceniaWgStatusu(StatusZlecenia status)
    {
        throw new NotImplementedException();
    }

    public Task<Zlecenie> PobierzZleceniePoId(int id)
    {
        throw new NotImplementedException();
    }

    public Task<int> PoliczZlecenia()
    {
        throw new NotImplementedException();
    }

    public Task Usun(int id)
    {
        throw new NotImplementedException();
    }
}

public class SprzetControllerTests
{
    [Fact]
    public void Pobranie_Wszystkiego()
    {
        var zlecenie = new FakeZleceniaService();
        var fakeService = new FakeZarzadzanieSprzetem();
        var controller = new SprzetController(fakeService, zlecenie);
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
        var zlecenie = new FakeZleceniaService();
        var fakeService = new FakeZarzadzanieSprzetem();
        var controller = new SprzetController(fakeService, zlecenie);
        var result = controller.GetLiczbaSprzetow();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var count = Assert.IsType<int>(okResult.Value);
        Assert.Equal(2, count);
    }

    [Fact]
    public void Pobranie_Wszystkiego_Pusta_Lista()
    {
        var zlecenie = new FakeZleceniaService();
        var fakeService = new FakeZarzadzanieSprzetem();
        var controller = new SprzetController(fakeService, zlecenie);
        var result = controller.GetWszystko();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.NotNull(okResult.Value);
        var sprzety = Assert.IsAssignableFrom<IEnumerable<Sprzet>>(okResult.Value);
        Assert.Empty(sprzety);
    }

    [Fact]
    public void Pobranie_Liczby_Sprzetow_Pusta_Lista()
    {
        var zlecenie = new FakeZleceniaService();
        var fakeService = new FakeZarzadzanieSprzetem();
        var controller = new SprzetController(fakeService, zlecenie);
        var result = controller.GetLiczbaSprzetow();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var count = Assert.IsType<int>(okResult.Value);
        Assert.Equal(0, count);
    }

    [Fact]
    public void Pobranie_Wszystkiego_Jeden_Element()
    {
        var zlecenie = new FakeZleceniaService();
        var fakeService = new FakeZarzadzanieSprzetem();
        var controller = new SprzetController(fakeService, zlecenie);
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
        var zlecenie = new FakeZleceniaService();
        var fakeService = new FakeZarzadzanieSprzetem();
        var controller = new SprzetController(fakeService, zlecenie);
        var result = controller.GetLiczbaSprzetow();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var count = Assert.IsType<int>(okResult.Value);
        Assert.Equal(1, count);
    }

    [Fact]
    public void Pobranie_Wszystkiego_Null_I_Puste_Wartosci()
    {
        var zlecenie = new FakeZleceniaService();
        var fakeService = new FakeZarzadzanieSprzetem();
        var controller = new SprzetController(fakeService, zlecenie);
        var result = controller.GetWszystko();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.NotNull(okResult.Value);
        var sprzety = Assert.IsAssignableFrom<IEnumerable<Sprzet>>(okResult.Value);
        Assert.Equal(2, sprzety.Count());
    }

    [Fact]
    public void Pobranie_Liczby_Sprzetow_Null_I_Puste_Wartosci()
    {
        var zlecenie = new FakeZleceniaService();
        var fakeService = new FakeZarzadzanieSprzetem();
        var controller = new SprzetController(fakeService, zlecenie);
        var result = controller.GetLiczbaSprzetow();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var count = Assert.IsType<int>(okResult.Value);
        Assert.Equal(2, count);
    }


}