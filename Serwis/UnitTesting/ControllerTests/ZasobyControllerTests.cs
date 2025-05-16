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

    public class FakeZarzadzanieZasobami : IZarzadzanieZasobami
    {
        public List<Zasob> zasoby = new List<Zasob>
        {
            new Zasob { ZasobId = 1, Nazwa = "Taśma", Ilosc = 5},
            new Zasob { ZasobId = 2, Nazwa = "Klej", Ilosc = 2}
        };

        public IEnumerable<Zasob> PobierzWszystkiePosortowane()
        {
            return zasoby.OrderBy(z => z.Nazwa);
        }

        public IEnumerable<Zasob> PobierzZasobyPonizejStanu(int minimalnyStan)
        {
            return zasoby.Where(z => z.Ilosc < minimalnyStan);
        }

        public Zasob PobierzZasobZeZamowieniami(int id)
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


    }
}
