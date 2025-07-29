using API.Controllers;
using API.DTO;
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
            AdresatId = 2, ZlecenieId = 1, DataWyslania=new DateTime(2025, 5, 16, 14, 30, 0)},
        new Wiadomosc { WiadomoscId = 2, Tresc = "Wiadomosc testwa 2:  2->1", NadawcaId = 2,
            AdresatId = 1, ZlecenieId = 1, DataWyslania= new DateTime(2025, 5, 16, 14, 35, 0)},
        new Wiadomosc { WiadomoscId = 3, Tresc = "Wiadomosc testwa 3:  2->1", NadawcaId = 2,
            AdresatId = 1, ZlecenieId = 1, DataWyslania= new DateTime(2025, 5, 16, 17, 35, 0) }
    };

    public Task<IEnumerable<Wiadomosc>> PobierzWszystkieWiadomosci() => Task.FromResult(wiadomomosci.AsEnumerable());

    public Task<IEnumerable<Wiadomosc>> PobierzWiadomosciPoNadawcy(int nadawcaId)
        => Task.FromResult(wiadomomosci.Where(m => m.NadawcaId == nadawcaId).AsEnumerable());

    public Task<IEnumerable<Wiadomosc>> PobierzWiadomosciPoAdresacie(int adresatId)
        => Task.FromResult(wiadomomosci.Where(m => m.AdresatId == adresatId).AsEnumerable());

    public Task<IEnumerable<Wiadomosc>> PobierzWiadomosciPoZleceniu(int zlecenieId)
        => Task.FromResult(wiadomomosci.Where(m => m.ZlecenieId == zlecenieId).AsEnumerable());

    public Task<Wiadomosc?> PobierzWiadomoscPoId(int id)
        => Task.FromResult(wiadomomosci.FirstOrDefault(m => m.WiadomoscId == id));

    public Task DodajWiadomosc(Wiadomosc wiadomosc)
    {
        wiadomosc.WiadomoscId = wiadomomosci.Max(m => m.WiadomoscId) + 1;
        wiadomomosci.Add(wiadomosc);
        return Task.CompletedTask;
    }

    public Task UsunWiadomosc(int id)
    {
        var m = wiadomomosci.FirstOrDefault(x => x.WiadomoscId == id);
        if (m != null) wiadomomosci.Remove(m);
        return Task.CompletedTask;
    }

    public Task AktualizujWiadomosc(Wiadomosc wiadomosc)
    {
        var m = wiadomomosci.First(x => x.WiadomoscId == wiadomosc.WiadomoscId);
        m.Tresc = wiadomosc.Tresc;
        return Task.CompletedTask;
    }

    public Task WyslijWiadomosc(int nadawcaId, int adresatId, int zlecenieId, string tresc)
    {
        var newMsg = new Wiadomosc
        {
            NadawcaId = nadawcaId,
            AdresatId = adresatId,
            ZlecenieId = zlecenieId,
            Tresc = tresc,
            DataWyslania = DateTime.Now,
            WiadomoscId = wiadomomosci.Max(m => m.WiadomoscId) + 1
        };
        wiadomomosci.Add(newMsg);
        return Task.CompletedTask;
    }

    public Task<int> PoliczWiadomosci() => Task.FromResult(wiadomomosci.Count);
}


public class FakeUzytkownicyService : IUzytkownicyService
{
    private readonly List<Uzytkownik> uzytkownicy = new List<Uzytkownik>
    {
        new Uzytkownik
        {
            UzytkownikId = 1,
            Nazwa = "admin",
            Haslo = "admin123",
            Rola = RolaUzytkownika.Pracownik,
            Zamowienia = new List<Zamowienie>(),
            ZleceniaZleceniodawcy = new List<Zlecenie>(),
            ZleceniaWykonawcy = new List<Zlecenie>()
        },
        new Uzytkownik
        {
            UzytkownikId = 2,
            Nazwa = "client1",
            Haslo = "client123",
            Rola = RolaUzytkownika.Klient,
            Zamowienia = new List<Zamowienie>(),
            ZleceniaZleceniodawcy = new List<Zlecenie>(),
            ZleceniaWykonawcy = new List<Zlecenie>()
        },
        new Uzytkownik
        {
            UzytkownikId = 3,
            Nazwa = "worker1",
            Haslo = "worker123",
            Rola = RolaUzytkownika.Pracownik,
            Zamowienia = new List<Zamowienie>(),
            ZleceniaZleceniodawcy = new List<Zlecenie>(),
            ZleceniaWykonawcy = new List<Zlecenie>()
        }
    };

    public Task<int> PoliczUzytkownikow()
        => Task.FromResult(uzytkownicy.Count);

    public Task<IEnumerable<Uzytkownik>> PobierzPosortowanychUzytkownikow()
        => Task.FromResult(uzytkownicy.OrderBy(u => u.Nazwa).AsEnumerable());

    public Task<IEnumerable<Uzytkownik>> PobierzWszystkich()
        => Task.FromResult(uzytkownicy.AsEnumerable());

    public Task<Uzytkownik?> PobierzPoId(int id)
        => Task.FromResult(uzytkownicy.FirstOrDefault(u => u.UzytkownikId == id));

    public Task Dodaj(Uzytkownik uzytkownik)
    {
        uzytkownik.Zamowienia ??= new List<Zamowienie>();
        uzytkownik.ZleceniaZleceniodawcy ??= new List<Zlecenie>();
        uzytkownik.ZleceniaWykonawcy ??= new List<Zlecenie>();

        uzytkownik.UzytkownikId = uzytkownicy.Max(u => u.UzytkownikId) + 1;
        uzytkownicy.Add(uzytkownik);
        return Task.CompletedTask;
    }

    public Task Usun(int id)
    {
        var user = uzytkownicy.FirstOrDefault(u => u.UzytkownikId == id);
        if (user != null)
        {
            uzytkownicy.Remove(user);
        }
        return Task.CompletedTask;
    }

    public Task Aktualizuj(Uzytkownik uzytkownik)
    {
        var existing = uzytkownicy.FirstOrDefault(u => u.UzytkownikId == uzytkownik.UzytkownikId);
        if (existing != null)
        {
            existing.Nazwa = uzytkownik.Nazwa;
            existing.Haslo = uzytkownik.Haslo;
            existing.Rola = uzytkownik.Rola;

            if (uzytkownik.Zamowienia != null)
                existing.Zamowienia = uzytkownik.Zamowienia;
            if (uzytkownik.ZleceniaZleceniodawcy != null)
                existing.ZleceniaZleceniodawcy = uzytkownik.ZleceniaZleceniodawcy;
            if (uzytkownik.ZleceniaWykonawcy != null)
                existing.ZleceniaWykonawcy = uzytkownik.ZleceniaWykonawcy;
        }
        return Task.CompletedTask;
    }

    public Task<bool> SprawdzHaslo(int id, string haslo)
    {
        var user = uzytkownicy.FirstOrDefault(u => u.UzytkownikId == id);
        return Task.FromResult(user != null && user.Haslo == haslo);
    }

    public Task<string> LoginAsync(LoginFormDTO loginForm)
    {
        var user = uzytkownicy.FirstOrDefault(u =>
            u.Nazwa == loginForm.Nazwa &&
            u.Haslo == loginForm.Haslo);

        if (user == null)
        {
            return Task.FromResult("Invalid credentials");
        }

        return Task.FromResult($"Logged in as {user.Nazwa} ({user.Rola})");
    }
}



public class FakeIZleceniaService : IZleceniaService
{
    private readonly List<Zlecenie> zlecenia = new List<Zlecenie>
    {
        new Zlecenie { ZlecenieId = 1, Opis = "Zlecenie 1", Status = StatusZlecenia.WTrakcie },
        new Zlecenie { ZlecenieId = 2, Opis = "Zlecenie 2", Status = StatusZlecenia.Nowe },
        new Zlecenie { ZlecenieId = 3, Opis = "Zlecenie 3", Status = StatusZlecenia.Anulowane }
    };

    public Task<int> PoliczZlecenia() => Task.FromResult(zlecenia.Count);

    public Task Dodaj(Zlecenie zlecenie)
    {
        zlecenie.ZlecenieId = zlecenia.Max(z => z.ZlecenieId) + 1;
        zlecenia.Add(zlecenie);
        return Task.CompletedTask;
    }

    public Task Usun(int id)
    {
        var zlecenie = zlecenia.FirstOrDefault(z => z.ZlecenieId == id);
        if (zlecenie != null)
        {
            zlecenia.Remove(zlecenie);
        }
        return Task.CompletedTask;
    }

    public Task Aktualizuj(Zlecenie zlecenie)
    {
        var existing = zlecenia.FirstOrDefault(z => z.ZlecenieId == zlecenie.ZlecenieId);
        if (existing != null)
        {
            existing.Opis = zlecenie.Opis;
            existing.Status = zlecenie.Status;
        }
        return Task.CompletedTask;
    }

    public Task<Zlecenie?> PobierzZleceniePoId(int id)
    {
        var zlecenie = zlecenia.FirstOrDefault(z => z.ZlecenieId == id);
        return Task.FromResult(zlecenie);
    }

    public Task<IEnumerable<Zlecenie>> PobierzZleceniaUzytkownika(int uzytkownikId, bool jakoZleceniodawca)
    {
        return Task.FromResult(zlecenia.AsEnumerable());
    }

    public Task<IEnumerable<Zlecenie>> PobierzZleceniaWgStatusu(StatusZlecenia status)
    {
        var filteredZlecenia = zlecenia.Where(z => z.Status == status);
        return Task.FromResult(filteredZlecenia.AsEnumerable());
    }

    public Task<IEnumerable<Zlecenie>> PobierzPosortowaneZlecenia()
    {
        var sortedZlecenia = zlecenia.OrderBy(z => z.Opis);
        return Task.FromResult(sortedZlecenia.AsEnumerable());
    }
}
public class WiadomosciControllerTesty
{
    [Fact]
    public async Task Pobieranie_wszystkich_wiadomosci()
    {
        var svc = new FakeWiadomosciWSerwisie();
        var uzytkownicySvc = new FakeUzytkownicyService();
        var zleceniaSvc = new FakeIZleceniaService();
        var ctrl = new WiadomosciController(svc, uzytkownicySvc, zleceniaSvc);

        var result = await ctrl.GetWszystkieAsync();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var list = Assert.IsAssignableFrom<IEnumerable<Wiadomosc>>(ok.Value);
        Assert.Equal(3, list.Count());
    }

    [Fact]
    public async Task Pobierz_wiadomosc_po_Id()
    {
        var svc = new FakeWiadomosciWSerwisie();
        var uzytkownicySvc = new FakeUzytkownicyService();
        var zleceniaSvc = new FakeIZleceniaService();
        var ctrl = new WiadomosciController(svc, uzytkownicySvc, zleceniaSvc);

        var result = await ctrl.GetPoId(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var msg = Assert.IsType<Wiadomosc>(ok.Value);
        Assert.Equal(1, msg.WiadomoscId);
    }

    [Fact]
    public async Task Pobieranie_nie_istniejącej_wiadomosci_ID()
    {
        var svc = new FakeWiadomosciWSerwisie();
        var uzytkownicySvc = new FakeUzytkownicyService();
        var zleceniaSvc = new FakeIZleceniaService();
        var ctrl = new WiadomosciController(svc, uzytkownicySvc, zleceniaSvc);

        var result = await ctrl.GetPoId(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Tworzenie_Nowej_Wiadomosci()
    {
        var svc = new FakeWiadomosciWSerwisie();
        var uzytkownicySvc = new FakeUzytkownicyService();
        var zleceniaSvc = new FakeIZleceniaService();
        var ctrl = new WiadomosciController(svc, uzytkownicySvc, zleceniaSvc);

        var newMsg = new WiadomoscDTO { Tresc = "Test", NadawcaId = 1, AdresatId = 2, ZlecenieId = 3, DataWyslania = DateTime.Today };

        var result = await ctrl.Post(newMsg);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(WiadomosciController.GetPoId), created.ActionName);
        var returned = Assert.IsType<Wiadomosc>(created.Value);
        Assert.Equal(newMsg.Tresc, returned.Tresc);
        Assert.True(returned.WiadomoscId > 0);
    }

    [Fact]
    public async Task Aktualizacja_niepasujace_ID()
    {
        var svc = new FakeWiadomosciWSerwisie();
        var uzytkownicySvc = new FakeUzytkownicyService();
        var zleceniaSvc = new FakeIZleceniaService();
        var ctrl = new WiadomosciController(svc, uzytkownicySvc, zleceniaSvc);

        var wiadomoscDTO = new WiadomoscDTO
        {
            Tresc = "Testowa wiadomość",
            NadawcaId = 1,
            AdresatId = 2,
            ZlecenieId = 1,
            DataWyslania = DateTime.Now
        };

        var result = await ctrl.Put(999, wiadomoscDTO);

        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Wiadomość o takim id nie istnieje", notFoundResult.Value);
    }

    [Fact]
    public async Task Poprawna_aktualizacja_wiadomosci()
    {
        var svc = new FakeWiadomosciWSerwisie();
        var uzytkownicySvc = new FakeUzytkownicyService();
        var zleceniaSvc = new FakeIZleceniaService();
        var ctrl = new WiadomosciController(svc, uzytkownicySvc, zleceniaSvc);

        int istniejąceId = 1;

        var wiadomoscDTO = new WiadomoscDTO
        {
            Tresc = "Zaktualizowana treść",
            NadawcaId = 1,
            AdresatId = 2,
            ZlecenieId = 1,
            DataWyslania = DateTime.Now
        };

        var result = await ctrl.Put(istniejąceId, wiadomoscDTO);

        var noContentResult = Assert.IsType<NoContentResult>(result);
    }


    [Fact]
    public async Task Usuniecie_wiadomosci()
    {
        var svc = new FakeWiadomosciWSerwisie();
        var uzytkownicySvc = new FakeUzytkownicyService();
        var zleceniaSvc = new FakeIZleceniaService();
        var ctrl = new WiadomosciController(svc, uzytkownicySvc, zleceniaSvc);

        var result = await ctrl.Delete(1);

        Assert.IsType<NoContentResult>(result);
        Assert.Null(await svc.PobierzWiadomoscPoId(1));
    }

    [Fact]
    public async Task Wysylanie_wiadomosci()
    {
        var svc = new FakeWiadomosciWSerwisie();
        var uzytkownicySvc = new FakeUzytkownicyService();
        var zleceniaSvc = new FakeIZleceniaService();
        var ctrl = new WiadomosciController(svc, uzytkownicySvc, zleceniaSvc);

        var result = await ctrl.Wyslij(1, 2, 3, "bajo jajo");

        Assert.IsType<OkResult>(result);
        Assert.Contains(await svc.PobierzWszystkieWiadomosci(), m => m.Tresc == "bajo jajo");
    }

    [Fact]
    public async Task Wysylanie_pustej_wiadomosci()
    {
        var svc = new FakeWiadomosciWSerwisie();
        var uzytkownicySvc = new FakeUzytkownicyService();
        var zleceniaSvc = new FakeIZleceniaService();
        var ctrl = new WiadomosciController(svc, uzytkownicySvc, zleceniaSvc);

        var result = await ctrl.Wyslij(1, 2, 3, "");

        var bad = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Treść wiadomości nie może być pusta.", bad.Value);
    }

    [Fact]
    public async Task Pobieranie_liczbty_wiadomosci()
    {
        var svc = new FakeWiadomosciWSerwisie();
        var uzytkownicySvc = new FakeUzytkownicyService();
        var zleceniaSvc = new FakeIZleceniaService();
        var ctrl = new WiadomosciController(svc, uzytkownicySvc, zleceniaSvc);

        var result = await ctrl.GetLiczba();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(await svc.PoliczWiadomosci(), ok.Value);
        Assert.Equal(ok.Value, 3);
    }
}