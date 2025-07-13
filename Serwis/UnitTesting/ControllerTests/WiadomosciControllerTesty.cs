using API.Controllers;
using DAL.DTOs;
using IBLL;
using Microsoft.AspNetCore.Mvc;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace UnitTesting.ControllerTests;
//Fake
public class FakeWiadomosciWSerwisie : IWiadomosciService
{
    private readonly List<Wiadomosc> wiadomomosci = new List<Wiadomosc>
    {
        new Wiadomosc { WiadomoscId = 1, Tresc = "Wiadomosc testowa 1:  1->2", NadawcaId = 1,
            AdresatId = 2, ZlecenieId = 1, DataWyslania=new DateTime(2025, 5, 16, 14, 30, 0),
},
        new Wiadomosc { WiadomoscId = 2, Tresc = "Wiadomosc testwa 2:  2->1", NadawcaId = 2,
            AdresatId = 1, ZlecenieId = 1, DataWyslania= new DateTime(2025, 5, 16, 14, 35, 0)},

        new Wiadomosc { WiadomoscId = 3, Tresc = "Wiadomosc testwa 3:  2->1", NadawcaId = 2,
            AdresatId = 1, ZlecenieId = 1, DataWyslania= new DateTime(2025, 5, 16, 17, 35, 0) } 
    };

    public IEnumerable<Wiadomosc> PobierzWszystkieWiadomosci() => wiadomomosci;

    public IEnumerable<Wiadomosc> PobierzWiadomosciPoNadawcy(int nadawcaId)
        => wiadomomosci.Where(m => m.NadawcaId == nadawcaId);

    public IEnumerable<Wiadomosc> PobierzWiadomosciPoAdresacie(int adresatId)
        => wiadomomosci.Where(m => m.AdresatId == adresatId);

    public IEnumerable<Wiadomosc> PobierzWiadomosciPoZleceniu(int zlecenieId)
        => wiadomomosci.Where(m => m.ZlecenieId == zlecenieId);

    public Wiadomosc PobierzWiadomoscPoId(int id)
        => wiadomomosci.FirstOrDefault(m => m.WiadomoscId == id);

    public void DodajWiadomosc(Wiadomosc wiadomosc){
        wiadomosc.WiadomoscId = wiadomomosci.Max(m => m.WiadomoscId) + 1;
        wiadomomosci.Add(wiadomosc);}

    public void UsunWiadomosc(int id) {
        var m = wiadomomosci.FirstOrDefault(x => x.WiadomoscId == id);
        if (m != null) wiadomomosci.Remove(m);}

    public void AktualizujWiadomosc(Wiadomosc wiadomosc){
        var m = wiadomomosci.First(x => x.WiadomoscId == wiadomosc.WiadomoscId);
        m.Tresc = wiadomosc.Tresc;}
    public void WyslijWiadomosc(int nadawcaId, int adresatId, int zlecenieId, string tresc)
    {
        var newMsg = new Wiadomosc
        {
            NadawcaId = nadawcaId,
            AdresatId = adresatId,
            ZlecenieId = zlecenieId,
            Tresc = tresc,
            DataWyslania = new DateTime(2025, 5, 16, 17, 35, 0),
            WiadomoscId = wiadomomosci.Max(m => m.WiadomoscId) + 1
        };
        wiadomomosci.Add(newMsg);
    }
    public int PoliczWiadomosci() => wiadomomosci.Count;
}

public class FakeUzytkownicyService : IUzytkownicyService
{
    public void Aktualizuj(Uzytkownik uzytkownik)
    {
        throw new NotImplementedException();
    }

    public void Dodaj(Uzytkownik uzytkownik)
    {
        throw new NotImplementedException();
    }

    public Task<string> LoginAsync(LoginFormDTO loginFormDTO)
    {
        throw new NotImplementedException();
    }

    public Task<Uzytkownik?> PobierzPoId(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Uzytkownik>> PobierzPosortowanychUzytkownikow()
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Uzytkownik>> PobierzWszystkich()
    {
        throw new NotImplementedException();
    }

    public Task<int> PoliczUzytkownikow()
    {
        throw new NotImplementedException();
    }

    public Task<bool> SprawdzHaslo(int id, string haslo)
    {
        throw new NotImplementedException();
    }

    public void Usun(int id)
    {
        throw new NotImplementedException();
    }
}

public class FakeIZleceniaService : IZleceniaService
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


public class WiadomosciControllerTesty
    {
    [Fact]
    public void Pobieranie_wszystkich_wiadomosci()
    {
        var svc = new FakeWiadomosciWSerwisie();
        var uzytkownicySvc = new FakeUzytkownicyService();
        var zleceniaSvc = new FakeIZleceniaService();
        var ctrl = new WiadomosciController(svc, uzytkownicySvc, zleceniaSvc);

        var result = ctrl.GetWszystkie();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var list = Assert.IsAssignableFrom<IEnumerable<Wiadomosc>>(ok.Value);
        Assert.Equal(3, list.Count());
    }

    [Fact]
    public void Pobierz_wiadomosc_po_Id()
    {
        var svc = new FakeWiadomosciWSerwisie();
        var uzytkownicySvc = new FakeUzytkownicyService();
        var zleceniaSvc = new FakeIZleceniaService();
        var ctrl = new WiadomosciController(svc, uzytkownicySvc, zleceniaSvc);


        var result = ctrl.GetPoId(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var msg = Assert.IsType<Wiadomosc>(ok.Value);
        Assert.Equal(1, msg.WiadomoscId);
    }

    [Fact]
    public void Pobieranie_nie_istniejącej_wiadomosci_ID()
    {
        var svc = new FakeWiadomosciWSerwisie();
        var uzytkownicySvc = new FakeUzytkownicyService();
        var zleceniaSvc = new FakeIZleceniaService();
        var ctrl = new WiadomosciController(svc, uzytkownicySvc, zleceniaSvc);


        var result = ctrl.GetPoId(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public void Tworzenie_Nowej_Wiadomosci()
    {
        var svc = new FakeWiadomosciWSerwisie();
        var uzytkownicySvc = new FakeUzytkownicyService();
        var zleceniaSvc = new FakeIZleceniaService();
        var ctrl = new WiadomosciController(svc, uzytkownicySvc, zleceniaSvc);

        var newMsg = new Wiadomosc { Tresc = "Test", NadawcaId = 1, AdresatId = 2, ZlecenieId = 3, DataWyslania = DateTime.Today};

        var result = ctrl.Post(newMsg);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(WiadomosciController.GetPoId), created.ActionName);
        var returned = Assert.IsType<Wiadomosc>(created.Value);
        Assert.Equal(newMsg.Tresc, returned.Tresc);
        Assert.True(returned.WiadomoscId > 0);
    }

    [Fact]
    public void Aktualizacja_niepasujace_ID()
    {
        var svc = new FakeWiadomosciWSerwisie();
        var uzytkownicySvc = new FakeUzytkownicyService();
        var zleceniaSvc = new FakeIZleceniaService();
        var ctrl = new WiadomosciController(svc, uzytkownicySvc, zleceniaSvc);

        var msg = new Wiadomosc { WiadomoscId = 1 };

        var result = ctrl.Put(2, msg);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public void Poprawna_aktualizacja_wiadomosci()
    {
        var svc = new FakeWiadomosciWSerwisie();
        var uzytkownicySvc = new FakeUzytkownicyService();
        var zleceniaSvc = new FakeIZleceniaService();
        var ctrl = new WiadomosciController(svc, uzytkownicySvc, zleceniaSvc);

        var existing = svc.PobierzWszystkieWiadomosci().First();
        existing.Tresc = "Nowa tresc";

        var result = ctrl.Put(existing.WiadomoscId, existing);

        Assert.IsType<NoContentResult>(result);
        Assert.Equal("Nowa tresc", svc.PobierzWiadomoscPoId(existing.WiadomoscId).Tresc);
    }

    [Fact]
    public void Usuniecie_wiadomosci()
    {
        var svc = new FakeWiadomosciWSerwisie();
        var uzytkownicySvc = new FakeUzytkownicyService();
        var zleceniaSvc = new FakeIZleceniaService();
        var ctrl = new WiadomosciController(svc, uzytkownicySvc, zleceniaSvc);


        var result = ctrl.Delete(1);

        Assert.IsType<NoContentResult>(result);
        Assert.Null(svc.PobierzWiadomoscPoId(1));
    }

    [Fact]
    public void Wysylanie_wiadomosci()
    {
        var svc = new FakeWiadomosciWSerwisie();
        var uzytkownicySvc = new FakeUzytkownicyService();
        var zleceniaSvc = new FakeIZleceniaService();
        var ctrl = new WiadomosciController(svc, uzytkownicySvc, zleceniaSvc);


        var result = ctrl.Wyslij(1, 2, 3, "bajo jajo");

        Assert.IsType<OkResult>(result);
        Assert.Contains(svc.PobierzWszystkieWiadomosci(), m => m.Tresc == "bajo jajo");
    }

    [Fact]
    public void Wysylanie_pustej_wiadomosci()
    {
        var svc = new FakeWiadomosciWSerwisie();
        var uzytkownicySvc = new FakeUzytkownicyService();
        var zleceniaSvc = new FakeIZleceniaService();
        var ctrl = new WiadomosciController(svc, uzytkownicySvc, zleceniaSvc);


        var result = ctrl.Wyslij(1, 2, 3, "");

        var bad = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Treść wiadomości nie może być pusta.", bad.Value);
    }

    [Fact]
    public void Pobieranie_liczbty_wiadomosci()
    {
        var svc = new FakeWiadomosciWSerwisie();
        var uzytkownicySvc = new FakeUzytkownicyService();
        var zleceniaSvc = new FakeIZleceniaService();
        var ctrl = new WiadomosciController(svc, uzytkownicySvc, zleceniaSvc);


        var result = ctrl.GetLiczba();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(svc.PoliczWiadomosci(), ok.Value);
        Assert.Equal(ok.Value, 3);
    }
}

