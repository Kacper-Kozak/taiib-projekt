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

        public IEnumerable<Sprzet> PobierzPosortowaneSprzety() =>
            repo.PobierzWszystkie().OrderBy(s => s.Nazwa);

        public Sprzet PobierzSprzetPoId(int id) =>
            repo.PobierzPoId(id);

        public int PoliczSprzety() => repo.PobierzWszystkie().Count();

        public void Dodaj(Sprzet sprzet)
        {
            repo.Dodaj(sprzet);
            repo.Zapisz();
        }

        public void Usun(int id)
        {
            repo.Usun(id);
            repo.Zapisz();
        }

        public void Aktualizuj(Sprzet sprzet)
        {
            repo.Aktualizuj(sprzet);
            repo.Zapisz();
        }
    }
}
