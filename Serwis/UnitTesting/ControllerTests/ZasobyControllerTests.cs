using API.Controllers;
using IBLL;
using Microsoft.AspNetCore.Mvc;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace UnitTesting.ControllerTests
{
    public class FakeZarzadzanieZasobami : IZasobyService
    {
        public List<Zasob> zasoby = new List<Zasob>
       {
           new Zasob { ZasobId = 1, Nazwa = "Taśma", Ilosc = 5},
           new Zasob { ZasobId = 2, Nazwa = "Klej", Ilosc = 2}
       };

        public async Task<IEnumerable<Zasob>> PobierzPosortowaneZasoby()
        {
            return await Task.FromResult(zasoby.OrderBy(z => z.Nazwa));
        }

        public async Task<IEnumerable<Zasob>> PobierzZasobyPonizejStanu(int minimalnyStan)
        {
            return await Task.FromResult(zasoby.Where(z => z.Ilosc < minimalnyStan));
        }

        public async Task<Zasob?> PobierzZasobPoId(int id)
        {
            return await Task.FromResult(zasoby.FirstOrDefault(z => z.ZasobId == id));
        }

        public async Task<int> PoliczZasoby()
        {
            return await Task.FromResult(zasoby.Count);
        }

        public async Task<int> SumarycznaIloscZasobow()
        {
            return await Task.FromResult(zasoby.Sum(z => z.Ilosc));
        }

        public Task Dodaj(Zasob zasob)
        {
            throw new NotImplementedException();
        }

        public Task Usun(int id)
        {
            throw new NotImplementedException();
        }

        public Task Aktualizuj(Zasob zasob)
        {
            throw new NotImplementedException();
        }
    }

    public class FakeZarzadzanieZasobamiEmptyList : IZasobyService
    {
        public List<Zasob> zasoby = new List<Zasob>();

        public async Task<IEnumerable<Zasob>> PobierzPosortowaneZasoby()
        {
            return await Task.FromResult(zasoby.OrderBy(z => z.Nazwa));
        }

        public async Task<IEnumerable<Zasob>> PobierzZasobyPonizejStanu(int minimalnyStan)
        {
            return await Task.FromResult(zasoby.Where(z => z.Ilosc < minimalnyStan));
        }

        public async Task<Zasob?> PobierzZasobPoId(int id)
        {
            return await Task.FromResult(zasoby.FirstOrDefault(z => z.ZasobId == id));
        }

        public async Task<int> PoliczZasoby()
        {
            return await Task.FromResult(zasoby.Count);
        }

        public async Task<int> SumarycznaIloscZasobow()
        {
            return await Task.FromResult(zasoby.Sum(z => z.Ilosc));
        }

        public Task Dodaj(Zasob zasob)
        {
            throw new NotImplementedException();
        }

        public Task Usun(int id)
        {
            throw new NotImplementedException();
        }

        public Task Aktualizuj(Zasob zasob)
        {
            throw new NotImplementedException();
        }
    }

    public class FakeZarzadzanieZasobamiSingleItem : IZasobyService
    {
        public List<Zasob> zasoby = new List<Zasob>
       {
           new Zasob { ZasobId = 1, Nazwa = "Jedyny Zasob", Ilosc = 10}
       };

        public async Task<IEnumerable<Zasob>> PobierzPosortowaneZasoby()
        {
            return await Task.FromResult(zasoby.OrderBy(z => z.Nazwa));
        }

        public async Task<IEnumerable<Zasob>> PobierzZasobyPonizejStanu(int minimalnyStan)
        {
            return await Task.FromResult(zasoby.Where(z => z.Ilosc < minimalnyStan));
        }

        public async Task<Zasob?> PobierzZasobPoId(int id)
        {
            return await Task.FromResult(zasoby.FirstOrDefault(z => z.ZasobId == id));
        }

        public async Task<int> PoliczZasoby()
        {
            return await Task.FromResult(zasoby.Count);
        }

        public async Task<int> SumarycznaIloscZasobow()
        {
            return await Task.FromResult(zasoby.Sum(z => z.Ilosc));
        }

        public Task Dodaj(Zasob zasob)
        {
            throw new NotImplementedException();
        }

        public Task Usun(int id)
        {
            throw new NotImplementedException();
        }

        public Task Aktualizuj(Zasob zasob)
        {
            throw new NotImplementedException();
        }
    }

    public class FakeZarzadzanieZasobamiZeroQuantity : IZasobyService
    {
        public List<Zasob> zasoby = new List<Zasob>
       {
           new Zasob { ZasobId = 1, Nazwa = "Pusty Zasob", Ilosc = 0},
           new Zasob { ZasobId = 2, Nazwa = "Inny Pusty", Ilosc = 0}
       };

        public async Task<IEnumerable<Zasob>> PobierzPosortowaneZasoby()
        {
            return await Task.FromResult(zasoby.OrderBy(z => z.Nazwa));
        }

        public async Task<IEnumerable<Zasob>> PobierzZasobyPonizejStanu(int minimalnyStan)
        {
            return await Task.FromResult(zasoby.Where(z => z.Ilosc < minimalnyStan));
        }

        public async Task<Zasob?> PobierzZasobPoId(int id)
        {
            return await Task.FromResult(zasoby.FirstOrDefault(z => z.ZasobId == id));
        }

        public async Task<int> PoliczZasoby()
        {
            return await Task.FromResult(zasoby.Count);
        }

        public async Task<int> SumarycznaIloscZasobow()
        {
            return await Task.FromResult(zasoby.Sum(z => z.Ilosc));
        }

        public Task Dodaj(Zasob zasob)
        {
            throw new NotImplementedException();
        }

        public Task Usun(int id)
        {
            throw new NotImplementedException();
        }

        public Task Aktualizuj(Zasob zasob)
        {
            throw new NotImplementedException();
        }
    }

    public class FakeZarzadzanieZasobamiNullValues : IZasobyService
    {
        public List<Zasob> zasoby = new List<Zasob>
       {
           new Zasob { ZasobId = 1, Nazwa = null, Ilosc = 5},
           new Zasob { ZasobId = 2, Nazwa = "", Ilosc = -1}
       };

        public async Task<IEnumerable<Zasob>> PobierzPosortowaneZasoby()
        {
            return await Task.FromResult(zasoby.OrderBy(z => z.Nazwa));
        }

        public async Task<IEnumerable<Zasob>> PobierzZasobyPonizejStanu(int minimalnyStan)
        {
            return await Task.FromResult(zasoby.Where(z => z.Ilosc < minimalnyStan));
        }

        public async Task<Zasob?> PobierzZasobPoId(int id)
        {
            return await Task.FromResult(zasoby.FirstOrDefault(z => z.ZasobId == id));
        }

        public async Task<int> PoliczZasoby()
        {
            return await Task.FromResult(zasoby.Count);
        }

        public async Task<int> SumarycznaIloscZasobow()
        {
            return await Task.FromResult(zasoby.Sum(z => z.Ilosc));
        }

        public Task Dodaj(Zasob zasob)
        {
            throw new NotImplementedException();
        }

        public Task Usun(int id)
        {
            throw new NotImplementedException();
        }

        public Task Aktualizuj(Zasob zasob)
        {
            throw new NotImplementedException();
        }
    }

    public class ZasobyControllerTests
    {
        [Fact]
        public async Task Pobieranie_Wszystkich_Zasobow()
        {
            var svc = new FakeZarzadzanieZasobami();
            var ctrl = new ZasobyController(svc);
            var result = await ctrl.GetWszystkie();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var zasoby = Assert.IsAssignableFrom<IEnumerable<Zasob>>(ok.Value);
            Assert.Equal(svc.zasoby.Count, zasoby.Count());
        }

        [Fact]
        public async Task Pobieranie_Zasobow_Ponizej_Stanu()
        {
            var svc = new FakeZarzadzanieZasobami();
            var ctrl = new ZasobyController(svc);
            var result = await ctrl.GetPonizejStanu(4);
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var zasoby = Assert.IsAssignableFrom<IEnumerable<Zasob>>(ok.Value);
            Assert.All(zasoby, z => Assert.True(z.Ilosc < 4));
        }

        [Fact]
        public async Task Pobieranie_zasobu_po_ID()
        {
            var svc = new FakeZarzadzanieZasobami();
            var ctrl = new ZasobyController(svc);
            var result = await ctrl.GetZasob(1);
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var zasob = Assert.IsType<Zasob>(ok.Value);
            Assert.Equal(1, zasob.ZasobId);
            var notFoundResult = await ctrl.GetZasob(999);
            Assert.IsType<NotFoundResult>(notFoundResult.Result);
        }

        [Fact]
        public async Task Pobieranie_liczby_typow_zasobow()
        {
            var svc = new FakeZarzadzanieZasobami();
            var ctrl = new ZasobyController(svc);
            var result = await ctrl.GetLiczbaZasobow();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(svc.zasoby.Count, ok.Value);
        }

        [Fact]
        public async Task Pobieranie_sumy_zasobow()
        {
            var svc = new FakeZarzadzanieZasobami();
            var ctrl = new ZasobyController(svc);
            var result = await ctrl.GetSumarycznaIlosc();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(svc.zasoby.Sum(z => z.Ilosc), ok.Value);
        }

        [Fact]
        public async Task Pobieranie_Wszystkich_Zasobow_Pusta_Lista()
        {
            var svc = new FakeZarzadzanieZasobamiEmptyList();
            var ctrl = new ZasobyController(svc);
            var result = await ctrl.GetWszystkie();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var zasoby = Assert.IsAssignableFrom<IEnumerable<Zasob>>(ok.Value);
            Assert.Empty(zasoby);
        }

        [Fact]
        public async Task Pobieranie_liczby_typow_zasobow_pusta_lista()
        {
            var svc = new FakeZarzadzanieZasobamiEmptyList();
            var ctrl = new ZasobyController(svc);
            var result = await ctrl.GetLiczbaZasobow();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(0, ok.Value);
        }

        [Fact]
        public async Task Pobieranie_sumy_zasobow_pusta_lista()
        {
            var svc = new FakeZarzadzanieZasobamiEmptyList();
            var ctrl = new ZasobyController(svc);
            var result = await ctrl.GetSumarycznaIlosc();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(0, ok.Value);
        }

        [Fact]
        public async Task Pobieranie_Wszystkich_Zasobow_Jeden_Element()
        {
            var svc = new FakeZarzadzanieZasobamiSingleItem();
            var ctrl = new ZasobyController(svc);
            var result = await ctrl.GetWszystkie();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var zasoby = Assert.IsAssignableFrom<IEnumerable<Zasob>>(ok.Value);
            Assert.Single(zasoby);
            Assert.Equal("Jedyny Zasob", zasoby.First().Nazwa);
        }

        [Fact]
        public async Task Pobieranie_liczby_typow_zasobow_jeden_element()
        {
            var svc = new FakeZarzadzanieZasobamiSingleItem();
            var ctrl = new ZasobyController(svc);
            var result = await ctrl.GetLiczbaZasobow();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(1, ok.Value);
        }

        [Fact]
        public async Task Pobieranie_sumy_zasobow_jeden_element()
        {
            var svc = new FakeZarzadzanieZasobamiSingleItem();
            var ctrl = new ZasobyController(svc);
            var result = await ctrl.GetSumarycznaIlosc();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(10, ok.Value);
        }

        [Fact]
        public async Task Pobieranie_Zasobow_Ponizej_Stanu_Wszystkie_Zasoby_Spelniaja_Warunek()
        {
            var svc = new FakeZarzadzanieZasobamiZeroQuantity();
            var ctrl = new ZasobyController(svc);
            var result = await ctrl.GetPonizejStanu(1);
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var zasoby = Assert.IsAssignableFrom<IEnumerable<Zasob>>(ok.Value);
            Assert.Equal(2, zasoby.Count());
            Assert.All(zasoby, z => Assert.True(z.Ilosc < 1));
        }

        [Fact]
        public async Task Pobieranie_Zasobow_Ponizej_Stanu_Zadne_Zasoby_Nie_Spelniaja_Warunku()
        {
            var svc = new FakeZarzadzanieZasobami();
            var ctrl = new ZasobyController(svc);
            var result = await ctrl.GetPonizejStanu(0);
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var zasoby = Assert.IsAssignableFrom<IEnumerable<Zasob>>(ok.Value);
            Assert.Empty(zasoby);
        }

        [Fact]
        public async Task Pobieranie_sumy_zasobow_zerowe_ilosci()
        {
            var svc = new FakeZarzadzanieZasobamiZeroQuantity();
            var ctrl = new ZasobyController(svc);
            var result = await ctrl.GetSumarycznaIlosc();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(0, ok.Value);
        }

        [Fact]
        public async Task Pobieranie_zasobu_po_ID_pusta_lista()
        {
            var svc = new FakeZarzadzanieZasobamiEmptyList();
            var ctrl = new ZasobyController(svc);
            var result = await ctrl.GetZasob(1);
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Pobieranie_Wszystkich_Zasobow_Null_Wartosci()
        {
            var svc = new FakeZarzadzanieZasobamiNullValues();
            var ctrl = new ZasobyController(svc);
            var result = await ctrl.GetWszystkie();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var zasoby = Assert.IsAssignableFrom<IEnumerable<Zasob>>(ok.Value);
            Assert.Equal(2, zasoby.Count());
        }

        [Fact]
        public async Task Pobieranie_sumy_zasobow_ujemne_wartosci()
        {
            var svc = new FakeZarzadzanieZasobamiNullValues();
            var ctrl = new ZasobyController(svc);
            var result = await ctrl.GetSumarycznaIlosc();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(4, ok.Value);
        }

        [Fact]
        public async Task GetPonizejStanu_z_ujemnym_parametrem()
        {
            var svc = new FakeZarzadzanieZasobami();
            var ctrl = new ZasobyController(svc);
            var result = await ctrl.GetPonizejStanu(-5);
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var zasoby = Assert.IsAssignableFrom<IEnumerable<Zasob>>(ok.Value);
            Assert.Empty(zasoby);
        }

        [Fact]
        public async Task GetPonizejStanu_z_bardzo_wysokim_parametrem()
        {
            var svc = new FakeZarzadzanieZasobami();
            var ctrl = new ZasobyController(svc);
            var result = await ctrl.GetPonizejStanu(1000);
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var zasoby = Assert.IsAssignableFrom<IEnumerable<Zasob>>(ok.Value);
            Assert.Equal(2, zasoby.Count());
        }
    }
}