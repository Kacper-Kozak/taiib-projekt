using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using Model;

namespace UnitTesting.ServiceTests
{
    public class Zamowienie
    {
        public int ZamowienieId { get; set; }
        public DateTime Data { get; set; }
    }

    public class DummyZamowienieRepository
    {
        private List<Zamowienie> zamowienia;

        public DummyZamowienieRepository()
        {
            zamowienia = new List<Zamowienie>
            {
                new Zamowienie { ZamowienieId = 1, Data = new DateTime(2023, 1, 1) },
                new Zamowienie { ZamowienieId = 2, Data = new DateTime(2023, 1, 2) },
                new Zamowienie { ZamowienieId = 3, Data = new DateTime(2023, 1, 3) },
                new Zamowienie { ZamowienieId = 4, Data = new DateTime(2023, 1, 1) }
            };
        }

        public IEnumerable<Zamowienie> PobierzWszystkie()
        {
            return zamowienia;
        }
    }
    public class ZarzadzanieZamowieniami
    {
        private readonly DummyZamowienieRepository repo;

        public ZarzadzanieZamowieniami(DummyZamowienieRepository repo) => this.repo = repo;

        public IEnumerable<Zamowienie> PobierzWszystkiePosortowane()
        {
            return repo.PobierzWszystkie().OrderByDescending(z => z.ZamowienieId);
        }

        public IEnumerable<Zamowienie> PobierzZamowieniaSortPoDacieMal(DateTime data)
        {
            return repo.PobierzWszystkie().OrderByDescending(z => z.Data);
        }

        public IEnumerable<Zamowienie> PobierzZamowieniaSortPoDacieRos(DateTime data)
        {
            return repo.PobierzWszystkie().OrderBy(z => z.Data);
        }

        public IEnumerable<Zamowienie> PobierzZamowieniaWgDaty(DateTime data)
        {
            return repo.PobierzWszystkie().Where(z => z.Data == data).OrderByDescending(z => z.ZamowienieId);
        }

        public int PoliczZamowienia()
        {
            return repo.PobierzWszystkie().Count();
        }
    }

    public class ZarzadzanieZamowieniamiTests
    {
        private readonly ZarzadzanieZamowieniami zarzadzanie;
        private readonly DummyZamowienieRepository dummyRepo;

        public ZarzadzanieZamowieniamiTests()
        {
            dummyRepo = new DummyZamowienieRepository();
            zarzadzanie = new ZarzadzanieZamowieniami(dummyRepo);
        }

        [Fact]
        public void PobierzWszystkiePosortowane()
        {
            var result = zarzadzanie.PobierzWszystkiePosortowane().ToList();

            Assert.Equal(4, result.Count);
            Assert.Equal(4, result[0].ZamowienieId);
            Assert.Equal(3, result[1].ZamowienieId);
            Assert.Equal(2, result[2].ZamowienieId);
            Assert.Equal(1, result[3].ZamowienieId);
        }

        [Fact]
        public void PobierzZamowieniaSortPoDacieMal()
        {
            var result = zarzadzanie.PobierzZamowieniaSortPoDacieMal(DateTime.MinValue).ToList();

            Assert.Equal(4, result.Count);
            Assert.Equal(3, result[0].ZamowienieId);
            Assert.Equal(2, result[1].ZamowienieId);
            Assert.Equal(1, result[2].ZamowienieId);
            Assert.Equal(4, result[3].ZamowienieId);
        }

        [Fact]
        public void PobierzZamowieniaSortPoDacieRos()
        {
            var result = zarzadzanie.PobierzZamowieniaSortPoDacieRos(DateTime.MinValue).ToList();

            Assert.Equal(4, result.Count);
            Assert.Equal(1, result[0].ZamowienieId);
            Assert.Equal(4, result[1].ZamowienieId);
            Assert.Equal(2, result[2].ZamowienieId);
            Assert.Equal(3, result[3].ZamowienieId);
        }

        [Fact]
        public void PobierzZamowieniaWgDaty()
        {
            var data = new DateTime(2023, 1, 1);
            var result = zarzadzanie.PobierzZamowieniaWgDaty(data).ToList();

            Assert.Equal(2, result.Count);
            Assert.All(result, z => Assert.Equal(data, z.Data));
            Assert.Equal(4, result[0].ZamowienieId);
            Assert.Equal(1, result[1].ZamowienieId);
        }

        [Fact]
        public void PoliczZamowienia()
        {
            var count = zarzadzanie.PoliczZamowienia();

            Assert.Equal(4, count);
        }
    }
}
