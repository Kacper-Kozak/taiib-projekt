using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IBLL;
using IDAL;
using Model;

namespace BLL
{
    public class ZarzadzanieZamowieniami : IZarzadzanieZamowieniami
    {
        private readonly IZamowienieRepository repo;

        public ZarzadzanieZamowieniami(IZamowienieRepository repo) => this.repo = repo;

        public IEnumerable<Zamowienie> PobierzPosortowaneZamowienia()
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
}
