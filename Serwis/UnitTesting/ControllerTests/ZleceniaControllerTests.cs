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

namespace UnitTesting.ControllerTests
{

    public class FakeZarzadzanieZleceniami : IZleceniaService
    {
        private readonly List<Zlecenie> zlecenia;

        public FakeZarzadzanieZleceniami()
        {
            zlecenia = new List<Zlecenie>
            {
                new Zlecenie { ZlecenieId = 1, Opis = "A", Status = StatusZlecenia.Nowe, ZleceniodawcaId = 10, WykonawcaId = 20 },
                new Zlecenie { ZlecenieId = 2, Opis = "B", Status = StatusZlecenia.Zakonczone, ZleceniodawcaId = 10, WykonawcaId = 30 },
                new Zlecenie { ZlecenieId = 3, Opis = "C", Status = StatusZlecenia.Nowe, ZleceniodawcaId = 11, WykonawcaId = 20 },
            };
        }

        public IEnumerable<Zlecenie> PobierzPosortowaneZlecenia() => zlecenia.OrderByDescending(z => z.ZlecenieId);

        public int PoliczZlecenia() => zlecenia.Count;

        public IEnumerable<Zlecenie> PobierzZleceniaWgStatusu(StatusZlecenia status)
            => zlecenia.Where(z => z.Status == status).OrderByDescending(z => z.ZlecenieId);

        public IEnumerable<Zlecenie> PobierzZleceniaUzytkownika(int uzytkownikId, bool jakoZleceniodawca)
        {
            if (jakoZleceniodawca)
                return zlecenia.Where(z => z.ZleceniodawcaId == uzytkownikId).OrderByDescending(z => z.ZlecenieId);
            else
                return zlecenia.Where(z => z.WykonawcaId == uzytkownikId).OrderByDescending(z => z.ZlecenieId);
        }

        public Zlecenie PobierzZleceniePoId(int id)
        {
            throw new NotImplementedException();
        }

        public void Dodaj(Zlecenie zlecenie)
        {
            throw new NotImplementedException();
        }

        public void Usun(int id)
        {
            throw new NotImplementedException();
        }

        public void Aktualizuj(Zlecenie zlecenie)
        {
            throw new NotImplementedException();
        }

        Task<IEnumerable<Zlecenie>> IZleceniaService.PobierzPosortowaneZlecenia()
        {
            throw new NotImplementedException();
        }

        Task<IEnumerable<Zlecenie>> IZleceniaService.PobierzZleceniaWgStatusu(StatusZlecenia status)
        {
            throw new NotImplementedException();
        }

        Task<IEnumerable<Zlecenie>> IZleceniaService.PobierzZleceniaUzytkownika(int uzytkownikId, bool jakoZleceniodawca)
        {
            throw new NotImplementedException();
        }

        Task<Zlecenie> IZleceniaService.PobierzZleceniePoId(int id)
        {
            throw new NotImplementedException();
        }

        Task<int> IZleceniaService.PoliczZlecenia()
        {
            throw new NotImplementedException();
        }

        Task IZleceniaService.Dodaj(Zlecenie zlecenie)
        {
            throw new NotImplementedException();
        }

        Task IZleceniaService.Usun(int id)
        {
            throw new NotImplementedException();
        }

        Task IZleceniaService.Aktualizuj(Zlecenie zlecenie)
        {
            throw new NotImplementedException();
        }
    }

   



    public class ZleceniaControllerTests
    {
        [Fact]
        public void Pobieranie_Wszystkich_Zlecen()
        {
            var ur = new FakeUzytkownicyService();
            var svc = new FakeZarzadzanieZleceniami();
            var ctrl = new ZleceniaController(svc, ur);

            var result = ctrl.GetWszystkie();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var list = Assert.IsAssignableFrom<IEnumerable<Zlecenie>>(ok.Value);
            Assert.Equal(3, list.Count());
            Assert.Equal(3, list.First().ZlecenieId);
        }

        [Fact]
        public void GetLiczbaZlecen_ReturnsCount()
        {
            var ur = new FakeUzytkownicyService();
            var svc = new FakeZarzadzanieZleceniami();
            var ctrl = new ZleceniaController(svc, ur);

            var result = ctrl.GetLiczbaZlecen();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(3, ok.Value);
        }

        [Fact]
        public void GetZleceniaWgStatusu_FiltersByStatus()
        {
            var ur = new FakeUzytkownicyService();
            var svc = new FakeZarzadzanieZleceniami();
            var ctrl = new ZleceniaController(svc, ur);

            var result = ctrl.GetZleceniaWgStatusu(StatusZlecenia.Nowe);
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var list = Assert.IsAssignableFrom<IEnumerable<Zlecenie>>(ok.Value);

            Assert.All(list, z => Assert.Equal(StatusZlecenia.Nowe, z.Status));
            Assert.Equal(2, list.Count());
            Assert.Equal(3, list.First().ZlecenieId); // sorted desc
        }

        [Fact]
        public void GetZleceniaUzytkownika_AsZleceniodawca_FiltersCorrectly()
        {
            var ur = new FakeUzytkownicyService();
            var svc = new FakeZarzadzanieZleceniami();
            var ctrl = new ZleceniaController(svc, ur);

            var result = ctrl.GetZleceniaUzytkownika(10, true);
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var list = Assert.IsAssignableFrom<IEnumerable<Zlecenie>>(ok.Value);

            Assert.All(list, z => Assert.Equal(10, z.ZleceniodawcaId));
            Assert.Equal(2, list.Count());
            Assert.Equal(2, list.First().ZlecenieId);
        }

        [Fact]
        public void GetZleceniaUzytkownika_AsWykonawca_FiltersCorrectly()
        {
            var ur = new FakeUzytkownicyService();
            var svc = new FakeZarzadzanieZleceniami();
            var ctrl = new ZleceniaController(svc, ur);

            var result = ctrl.GetZleceniaUzytkownika(20, false);
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var list = Assert.IsAssignableFrom<IEnumerable<Zlecenie>>(ok.Value);

            Assert.All(list, z => Assert.Equal(20, z.WykonawcaId));
            Assert.Equal(2, list.Count());
            Assert.Equal(3, list.First().ZlecenieId);
        }



    }
}
