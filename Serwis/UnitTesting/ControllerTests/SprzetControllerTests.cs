using API.Controllers;
using IBLL;
using Microsoft.AspNetCore.Mvc;
using Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace UnitTesting.ControllerTests
{
    public class FakeZarzadzanieSprzetemAsync : ISprzetService
    {
        private readonly List<Sprzet> sprzety;

        public FakeZarzadzanieSprzetemAsync(List<Sprzet> initialSprzety)
        {
            sprzety = initialSprzety;
        }

        public Task Aktualizuj(Sprzet sprzet) => Task.CompletedTask;
        public Task Dodaj(Sprzet sprzet) => Task.CompletedTask;
        public Task<IEnumerable<Sprzet>> PobierzPosortowaneSprzety() => Task.FromResult(sprzety.OrderBy(s => s.Nazwa).AsEnumerable());
        public Task<Sprzet?> PobierzSprzetPoId(int id) => Task.FromResult(sprzety.FirstOrDefault(s => s.SprzetId == id));
        public Task<int> PoliczSprzety() => Task.FromResult(sprzety.Count);
        public Task Usun(int id) => Task.CompletedTask;
    }

    public class FakeZleceniaServiceAsync : IZleceniaService
    {
        public Task Aktualizuj(Zlecenie zlecenie) => Task.CompletedTask;
        public Task Dodaj(Zlecenie zlecenie) => Task.CompletedTask;
        public Task<IEnumerable<Zlecenie>> PobierzPosortowaneZlecenia() => Task.FromResult(Enumerable.Empty<Zlecenie>());
        public Task<IEnumerable<Zlecenie>> PobierzZleceniaUzytkownika(int uzytkownikId, bool jakoZleceniodawca) => Task.FromResult(Enumerable.Empty<Zlecenie>());
        public Task<IEnumerable<Zlecenie>> PobierzZleceniaWgStatusu(StatusZlecenia status) => Task.FromResult(Enumerable.Empty<Zlecenie>());
        public Task<Zlecenie?> PobierzZleceniePoId(int id) => Task.FromResult<Zlecenie?>(new Zlecenie { ZlecenieId = id });
        public Task<int> PoliczZlecenia() => Task.FromResult(0);
        public Task Usun(int id) => Task.CompletedTask;
    }

    public class SprzetControllerTests
    {
        [Fact]
        public async Task Pobranie_Wszystkiego()
        {
            var fakeService = new FakeZarzadzanieSprzetemAsync(new List<Sprzet>
            {
                new Sprzet { Nazwa = "Drukarka HP Elipson", NrSeryjny = "EF53452", SprzetId = 1, Typ = "Drukarka", ZlecenieId = 1 },
                new Sprzet { Nazwa = "Myszka Logitech Vertical", NrSeryjny = "34092KD", SprzetId = 2, Typ = "Mysz Komputerowa", ZlecenieId = 2 }
            });

            var zlecenieService = new FakeZleceniaServiceAsync();
            var controller = new SprzetController(fakeService, zlecenieService);

            var result = await controller.GetWszystko();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var sprzety = Assert.IsAssignableFrom<IEnumerable<Sprzet>>(okResult.Value);

            Assert.Equal(2, sprzety.Count());
            Assert.Equal("Drukarka HP Elipson", sprzety.First().Nazwa);
        }

        [Fact]
        public async Task Pobranie_Liczby_Sprzetow()
        {
            var fakeService = new FakeZarzadzanieSprzetemAsync(new List<Sprzet>
            {
                new Sprzet { SprzetId = 1 }, new Sprzet { SprzetId = 2 }
            });

            var controller = new SprzetController(fakeService, new FakeZleceniaServiceAsync());

            var result = await controller.GetLiczbaSprzetow();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var count = Assert.IsType<int>(okResult.Value);

            Assert.Equal(2, count);
        }

        [Fact]
        public async Task Pobranie_Wszystkiego_Pusta_Lista()
        {
            var fakeService = new FakeZarzadzanieSprzetemAsync(new List<Sprzet>());
            var controller = new SprzetController(fakeService, new FakeZleceniaServiceAsync());

            var result = await controller.GetWszystko();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var sprzety = Assert.IsAssignableFrom<IEnumerable<Sprzet>>(okResult.Value);

            Assert.Empty(sprzety);
        }

        [Fact]
        public async Task Pobranie_Liczby_Sprzetow_Pusta_Lista()
        {
            var fakeService = new FakeZarzadzanieSprzetemAsync(new List<Sprzet>());
            var controller = new SprzetController(fakeService, new FakeZleceniaServiceAsync());

            var result = await controller.GetLiczbaSprzetow();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var count = Assert.IsType<int>(okResult.Value);

            Assert.Equal(0, count);
        }

        [Fact]
        public async Task Pobranie_Wszystkiego_Jeden_Element()
        {
            var fakeService = new FakeZarzadzanieSprzetemAsync(new List<Sprzet>
            {
                new Sprzet { Nazwa = "Jedyny Sprzet", NrSeryjny = "SINGLE001", SprzetId = 1, Typ = "Test", ZlecenieId = 1 }
            });

            var controller = new SprzetController(fakeService, new FakeZleceniaServiceAsync());

            var result = await controller.GetWszystko();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var sprzety = Assert.IsAssignableFrom<IEnumerable<Sprzet>>(okResult.Value);

            Assert.Single(sprzety);
            Assert.Equal("Jedyny Sprzet", sprzety.First().Nazwa);
        }

        [Fact]
        public async Task Pobranie_Liczby_Sprzetow_Jeden_Element()
        {
            var fakeService = new FakeZarzadzanieSprzetemAsync(new List<Sprzet>
            {
                new Sprzet { SprzetId = 1 }
            });

            var controller = new SprzetController(fakeService, new FakeZleceniaServiceAsync());

            var result = await controller.GetLiczbaSprzetow();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var count = Assert.IsType<int>(okResult.Value);

            Assert.Equal(1, count);
        }

        [Fact]
        public async Task Pobranie_Wszystkiego_Null_I_Puste_Wartosci()
        {
            var fakeService = new FakeZarzadzanieSprzetemAsync(new List<Sprzet>
            {
                new Sprzet { Nazwa = null, NrSeryjny = null, Typ = null, SprzetId = 1, ZlecenieId = 1 },
                new Sprzet { Nazwa = "", NrSeryjny = "", Typ = "", SprzetId = 2, ZlecenieId = 2 }
            });

            var controller = new SprzetController(fakeService, new FakeZleceniaServiceAsync());

            var result = await controller.GetWszystko();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var sprzety = Assert.IsAssignableFrom<IEnumerable<Sprzet>>(okResult.Value);

            Assert.Equal(2, sprzety.Count());
        }

        [Fact]
        public async Task Pobranie_Liczby_Sprzetow_Null_I_Puste_Wartosci()
        {
            var fakeService = new FakeZarzadzanieSprzetemAsync(new List<Sprzet>
            {
                new Sprzet { Nazwa = null, NrSeryjny = null, Typ = null, SprzetId = 1, ZlecenieId = 1 },
                new Sprzet { Nazwa = "", NrSeryjny = "", Typ = "", SprzetId = 2, ZlecenieId = 2 }
            });

            var controller = new SprzetController(fakeService, new FakeZleceniaServiceAsync());

            var result = await controller.GetLiczbaSprzetow();
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var count = Assert.IsType<int>(okResult.Value);

            Assert.Equal(2, count);
        }
    }
}
