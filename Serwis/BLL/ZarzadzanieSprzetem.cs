using IBLL;
using IDAL;
using Model;
using System.Collections.Generic;
using System.Linq;

namespace BLL
{
    public class ZarzadzanieSprzetem : IZarzadzanieSprzetem
    {
        private readonly ISprzetRepository repo;

        public ZarzadzanieSprzetem(ISprzetRepository repo) => this.repo = repo;

        public IEnumerable<Sprzet> PobierzWszystkoPosortowane() =>
            repo.PobierzWszystkie().OrderBy(s => s.Nazwa);

        public int PoliczSprzety() => repo.PobierzWszystkie().Count();
    }
}
