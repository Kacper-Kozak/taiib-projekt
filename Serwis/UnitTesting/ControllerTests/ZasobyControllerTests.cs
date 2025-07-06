using API.Controllers;
using IBLL;
using Microsoft.AspNetCore.Mvc;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace UnitTesting.ControllerTests
{
    public class FakeZarzadzanieZasobami : IZasobyService
    {
        public List<Zasob> zasoby = new List<Zasob>
       {
           new Zasob { ZasobId = 1, Nazwa = "Taśma", Ilosc = 5},
           new Zasob { ZasobId = 2, Nazwa = "Klej", Ilosc = 2}
       };
        public IEnumerable<Zasob> PobierzPosortowaneZasoby()
        {
            return zasoby.OrderBy(z => z.Nazwa);
        }
        public IEnumerable<Zasob> PobierzZasobyPonizejStanu(int minimalnyStan)
        {
            return zasoby.Where(z => z.Ilosc < minimalnyStan);
        }
        public Zasob PobierzZasobPoId(int id)
        {
            return zasoby.Where(z => z.ZasobId == id).FirstOrDefault();
        }
        public int PoliczZasoby()
        {
            return zasoby.Count;
        }
        public int SumarycznaIloscZasobow()
        {
            return zasoby.Sum(z => z.Ilosc);
        }

        public void Dodaj(Zasob zasob)
        {
            throw new NotImplementedException();
        }

        public void Usun(int id)
        {
            throw new NotImplementedException();
        }

        public void Aktualizuj(Zasob zasob)
        {
            throw new NotImplementedException();
        }
    }

    public class FakeZarzadzanieZasobamiEmptyList : IZasobyService
    {
        public List<Zasob> zasoby = new List<Zasob>();

        public IEnumerable<Zasob> PobierzPosortowaneZasoby()
        {
            return zasoby.OrderBy(z => z.Nazwa);
        }
        public IEnumerable<Zasob> PobierzZasobyPonizejStanu(int minimalnyStan)
        {
            return zasoby.Where(z => z.Ilosc < minimalnyStan);
        }
        public Zasob PobierzZasobPoId(int id)
        {
            return zasoby.Where(z => z.ZasobId == id).FirstOrDefault();
        }
        public int PoliczZasoby()
        {
            return zasoby.Count;
        }
        public int SumarycznaIloscZasobow()
        {
            return zasoby.Sum(z => z.Ilosc);
        }

        public void Dodaj(Zasob zasob)
        {
            throw new NotImplementedException();
        }

        public void Usun(int id)
        {
            throw new NotImplementedException();
        }

        public void Aktualizuj(Zasob zasob)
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

        public IEnumerable<Zasob> PobierzPosortowaneZasoby()
        {
            return zasoby.OrderBy(z => z.Nazwa);
        }
        public IEnumerable<Zasob> PobierzZasobyPonizejStanu(int minimalnyStan)
        {
            return zasoby.Where(z => z.Ilosc < minimalnyStan);
        }
        public Zasob PobierzZasobPoId(int id)
        {
            return zasoby.Where(z => z.ZasobId == id).FirstOrDefault();
        }
        public int PoliczZasoby()
        {
            return zasoby.Count;
        }
        public int SumarycznaIloscZasobow()
        {
            return zasoby.Sum(z => z.Ilosc);
        }

        public void Dodaj(Zasob zasob)
        {
            throw new NotImplementedException();
        }

        public void Usun(int id)
        {
            throw new NotImplementedException();
        }

        public void Aktualizuj(Zasob zasob)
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

        public IEnumerable<Zasob> PobierzPosortowaneZasoby()
        {
            return zasoby.OrderBy(z => z.Nazwa);
        }
        public IEnumerable<Zasob> PobierzZasobyPonizejStanu(int minimalnyStan)
        {
            return zasoby.Where(z => z.Ilosc < minimalnyStan);
        }
        public Zasob PobierzZasobPoId(int id)
        {
            return zasoby.Where(z => z.ZasobId == id).FirstOrDefault();
        }
        public int PoliczZasoby()
        {
            return zasoby.Count;
        }
        public int SumarycznaIloscZasobow()
        {
            return zasoby.Sum(z => z.Ilosc);
        }

        public void Dodaj(Zasob zasob)
        {
            throw new NotImplementedException();
        }

        public void Usun(int id)
        {
            throw new NotImplementedException();
        }

        public void Aktualizuj(Zasob zasob)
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

        public IEnumerable<Zasob> PobierzPosortowaneZasoby()
        {
            return zasoby.OrderBy(z => z.Nazwa);
        }
        public IEnumerable<Zasob> PobierzZasobyPonizejStanu(int minimalnyStan)
        {
            return zasoby.Where(z => z.Ilosc < minimalnyStan);
        }
        public Zasob PobierzZasobPoId(int id)
        {
            return zasoby.Where(z => z.ZasobId == id).FirstOrDefault();
        }
        public int PoliczZasoby()
        {
            return zasoby.Count;
        }
        public int SumarycznaIloscZasobow()
        {
            return zasoby.Sum(z => z.Ilosc);
        }

        public void Dodaj(Zasob zasob)
        {
            throw new NotImplementedException();
        }

        public void Usun(int id)
        {
            throw new NotImplementedException();
        }

        public void Aktualizuj(Zasob zasob)
        {
            throw new NotImplementedException();
        }
    }

    public class ZasobyControllerTests
    {
        [Fact]
        public void Pobieranie_Wszystkich_Zasobow()
        {
            var svc = new FakeZarzadzanieZasobami();
            var ctrl = new ZasobyController(svc);
            var result = ctrl.GetWszystkie();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var zasoby = Assert.IsAssignableFrom<IEnumerable<Zasob>>(ok.Value);
            Assert.Equal(svc.zasoby.Count, zasoby.Count());
        }

        [Fact]
        public void Pobieranie_Zasobow_Ponizej_Stanu()
        {
            var svc = new FakeZarzadzanieZasobami();
            var ctrl = new ZasobyController(svc);
            var result = ctrl.GetPonizejStanu(4);
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var zasoby = Assert.IsAssignableFrom<IEnumerable<Zasob>>(ok.Value);
            Assert.All(zasoby, z => Assert.True(z.Ilosc < 4));
        }

        [Fact]
        public void Pobieranie_zasobu_po_ID()
        {
            var svc = new FakeZarzadzanieZasobami();
            var ctrl = new ZasobyController(svc);
            var result = ctrl.GetZasob(1);
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var zasob = Assert.IsType<Zasob>(ok.Value);
            Assert.Equal(1, zasob.ZasobId);
            var notFoundResult = ctrl.GetZasob(999);
            Assert.IsType<NotFoundResult>(notFoundResult.Result);
        }

        [Fact]
        public void Pobieranie_liczby_typow_zasobow()
        {
            var svc = new FakeZarzadzanieZasobami();
            var ctrl = new ZasobyController(svc);
            var result = ctrl.GetLiczbaZasobow();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(svc.zasoby.Count, ok.Value);
        }

        [Fact]
        public void Pobieranie_sumy_zasobow()
        {
            var svc = new FakeZarzadzanieZasobami();
            var ctrl = new ZasobyController(svc);
            var result = ctrl.GetSumarycznaIlosc();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(svc.zasoby.Sum(z => z.Ilosc), ok.Value);
        }

        [Fact]
        public void Pobieranie_Wszystkich_Zasobow_Pusta_Lista()
        {
            var svc = new FakeZarzadzanieZasobamiEmptyList();
            var ctrl = new ZasobyController(svc);
            var result = ctrl.GetWszystkie();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var zasoby = Assert.IsAssignableFrom<IEnumerable<Zasob>>(ok.Value);
            Assert.Empty(zasoby);
        }

        [Fact]
        public void Pobieranie_liczby_typow_zasobow_pusta_lista()
        {
            var svc = new FakeZarzadzanieZasobamiEmptyList();
            var ctrl = new ZasobyController(svc);
            var result = ctrl.GetLiczbaZasobow();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(0, ok.Value);
        }

        [Fact]
        public void Pobieranie_sumy_zasobow_pusta_lista()
        {
            var svc = new FakeZarzadzanieZasobamiEmptyList();
            var ctrl = new ZasobyController(svc);
            var result = ctrl.GetSumarycznaIlosc();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(0, ok.Value);
        }

        [Fact]
        public void Pobieranie_Wszystkich_Zasobow_Jeden_Element()
        {
            var svc = new FakeZarzadzanieZasobamiSingleItem();
            var ctrl = new ZasobyController(svc);
            var result = ctrl.GetWszystkie();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var zasoby = Assert.IsAssignableFrom<IEnumerable<Zasob>>(ok.Value);
            Assert.Single(zasoby);
            Assert.Equal("Jedyny Zasob", zasoby.First().Nazwa);
        }

        [Fact]
        public void Pobieranie_liczby_typow_zasobow_jeden_element()
        {
            var svc = new FakeZarzadzanieZasobamiSingleItem();
            var ctrl = new ZasobyController(svc);
            var result = ctrl.GetLiczbaZasobow();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(1, ok.Value);
        }

        [Fact]
        public void Pobieranie_sumy_zasobow_jeden_element()
        {
            var svc = new FakeZarzadzanieZasobamiSingleItem();
            var ctrl = new ZasobyController(svc);
            var result = ctrl.GetSumarycznaIlosc();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(10, ok.Value);
        }

        [Fact]
        public void Pobieranie_Zasobow_Ponizej_Stanu_Wszystkie_Zasoby_Spelniaja_Warunek()
        {
            var svc = new FakeZarzadzanieZasobamiZeroQuantity();
            var ctrl = new ZasobyController(svc);
            var result = ctrl.GetPonizejStanu(1);
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var zasoby = Assert.IsAssignableFrom<IEnumerable<Zasob>>(ok.Value);
            Assert.Equal(2, zasoby.Count());
            Assert.All(zasoby, z => Assert.True(z.Ilosc < 1));
        }

        [Fact]
        public void Pobieranie_Zasobow_Ponizej_Stanu_Zadne_Zasoby_Nie_Spelniaja_Warunku()
        {
            var svc = new FakeZarzadzanieZasobami();
            var ctrl = new ZasobyController(svc);
            var result = ctrl.GetPonizejStanu(0);
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var zasoby = Assert.IsAssignableFrom<IEnumerable<Zasob>>(ok.Value);
            Assert.Empty(zasoby);
        }

        [Fact]
        public void Pobieranie_sumy_zasobow_zerowe_ilosci()
        {
            var svc = new FakeZarzadzanieZasobamiZeroQuantity();
            var ctrl = new ZasobyController(svc);
            var result = ctrl.GetSumarycznaIlosc();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(0, ok.Value);
        }

        [Fact]
        public void Pobieranie_zasobu_po_ID_pusta_lista()
        {
            var svc = new FakeZarzadzanieZasobamiEmptyList();
            var ctrl = new ZasobyController(svc);
            var result = ctrl.GetZasob(1);
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public void Pobieranie_Wszystkich_Zasobow_Null_Wartosci()
        {
            var svc = new FakeZarzadzanieZasobamiNullValues();
            var ctrl = new ZasobyController(svc);
            var result = ctrl.GetWszystkie();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var zasoby = Assert.IsAssignableFrom<IEnumerable<Zasob>>(ok.Value);
            Assert.Equal(2, zasoby.Count());
        }

        [Fact]
        public void Pobieranie_sumy_zasobow_ujemne_wartosci()
        {
            var svc = new FakeZarzadzanieZasobamiNullValues();
            var ctrl = new ZasobyController(svc);
            var result = ctrl.GetSumarycznaIlosc();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(4, ok.Value);
        }

        [Fact]
        public void GetPonizejStanu_z_ujemnym_parametrem()
        {
            var svc = new FakeZarzadzanieZasobami();
            var ctrl = new ZasobyController(svc);
            var result = ctrl.GetPonizejStanu(-5);
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var zasoby = Assert.IsAssignableFrom<IEnumerable<Zasob>>(ok.Value);
            Assert.Empty(zasoby);
        }

        [Fact]
        public void GetPonizejStanu_z_bardzo_wysokim_parametrem()
        {
            var svc = new FakeZarzadzanieZasobami();
            var ctrl = new ZasobyController(svc);
            var result = ctrl.GetPonizejStanu(1000);
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var zasoby = Assert.IsAssignableFrom<IEnumerable<Zasob>>(ok.Value);
            Assert.Equal(2, zasoby.Count());
        }
    }
}