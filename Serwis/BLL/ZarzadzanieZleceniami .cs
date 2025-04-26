using IBLL;
using IDAL;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class ZarzadzanieZleceniami : IZarzadzanieZleceniami
    {
        private readonly IZlecenieRepository repo;

        public ZarzadzanieZleceniami(IZlecenieRepository repo) => this.repo = repo;

        public IEnumerable<Zlecenie> PobierzWszystkiePosortowane() =>
            repo.PobierzWszystkie().OrderByDescending(z => z.ZlecenieId);

        public IEnumerable<Zlecenie> PobierzZleceniaWgStatusu(StatusZlecenia status) =>
            repo.PobierzWszystkie().Where(z => z.Status == status).OrderByDescending(z => z.ZlecenieId);

        public IEnumerable<Zlecenie> PobierzZleceniaUzytkownika(int uzytkownikId, bool jakoZleceniodawca)
        {
            if (jakoZleceniodawca)
                return repo.PobierzWszystkie().Where(z => z.ZleceniodawcaId == uzytkownikId).OrderByDescending(z => z.ZlecenieId);
            else
                return repo.PobierzWszystkie().Where(z => z.WykonawcaId == uzytkownikId).OrderByDescending(z => z.ZlecenieId);
        }

        public int PoliczZlecenia() => repo.PobierzWszystkie().Count();
    }
}
