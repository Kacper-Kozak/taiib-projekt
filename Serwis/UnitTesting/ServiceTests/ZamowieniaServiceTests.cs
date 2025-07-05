using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using Model;

namespace UnitTesting.ServiceTests
{
    public class DummyZamowienie
    {
        public int ZamowienieId { get; set; }
        public DateTime Data { get; set; }
    }

    public class DummyZamowienieRepository
    {
        private List<DummyZamowienie> zamowienia;

        public DummyZamowienieRepository()
        {
            zamowienia = new List<DummyZamowienie>
            {
                new DummyZamowienie { ZamowienieId = 1, Data = new DateTime(2023, 1, 1) },
                new DummyZamowienie { ZamowienieId = 2, Data = new DateTime(2023, 1, 2) },
                new DummyZamowienie { ZamowienieId = 3, Data = new DateTime(2023, 1, 3) },
                new DummyZamowienie { ZamowienieId = 4, Data = new DateTime(2023, 1, 1) }
            };
        }

        public IEnumerable<DummyZamowienie> PobierzWszystkie()
        {
            return zamowienia;
        }
    }
    public class DummyZamowieniaService
    {
        private readonly DummyZamowienieRepository repo;

        public DummyZamowieniaService(DummyZamowienieRepository repo) => this.repo = repo;

        public IEnumerable<DummyZamowienie> PobierzWszystkiePosortowane()
        {
            return repo.PobierzWszystkie().OrderByDescending(z => z.ZamowienieId);
        }

        public IEnumerable<DummyZamowienie> PobierzZamowieniaSortPoDacieMal()
        {
            return repo.PobierzWszystkie().OrderByDescending(z => z.Data);
        }

        public IEnumerable<DummyZamowienie> PobierzZamowieniaSortPoDacieRos()
        {
            return repo.PobierzWszystkie().OrderBy(z => z.Data);
        }

        public IEnumerable<DummyZamowienie> PobierzZamowieniaWgDaty(DateTime data)
        {
            return repo.PobierzWszystkie().Where(z => z.Data == data).OrderByDescending(z => z.ZamowienieId);
        }

        public int PoliczZamowienia()
        {
            return repo.PobierzWszystkie().Count();
        }
    }

    public class ZamowieniaServiceTests
    {
        private readonly DummyZamowieniaService dummyService;
        private readonly DummyZamowienieRepository dummyRepo;

        public ZamowieniaServiceTests()
        {
            dummyRepo = new DummyZamowienieRepository();
            dummyService = new DummyZamowieniaService(dummyRepo);
        }

        [Fact]
        public void PobierzWszystkiePosortowane()
        {
            var result = dummyService.PobierzWszystkiePosortowane().ToList();

            Assert.Equal(4, result.Count);
            Assert.Equal(4, result[0].ZamowienieId);
            Assert.Equal(3, result[1].ZamowienieId);
            Assert.Equal(2, result[2].ZamowienieId);
            Assert.Equal(1, result[3].ZamowienieId);
        }

        [Fact]
        public void PobierzZamowieniaSortPoDacieMal()
        {
            var result = dummyService.PobierzZamowieniaSortPoDacieMal().ToList();

            Assert.Equal(4, result.Count);
            Assert.Equal(3, result[0].ZamowienieId);
            Assert.Equal(2, result[1].ZamowienieId);
            Assert.Equal(1, result[2].ZamowienieId);
            Assert.Equal(4, result[3].ZamowienieId);
        }

        [Fact]
        public void PobierzZamowieniaSortPoDacieRos()
        {
            var result = dummyService.PobierzZamowieniaSortPoDacieRos().ToList();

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
            var result = dummyService.PobierzZamowieniaWgDaty(data).ToList();

            Assert.Equal(2, result.Count);
            Assert.All(result, z => Assert.Equal(data, z.Data));
            Assert.Equal(4, result[0].ZamowienieId);
            Assert.Equal(1, result[1].ZamowienieId);
        }

        [Fact]
        public void PoliczZamowienia()
        {
            var count = dummyService.PoliczZamowienia();

            Assert.Equal(4, count);
        }
    }
}
