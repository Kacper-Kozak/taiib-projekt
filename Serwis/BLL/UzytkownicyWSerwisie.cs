using IBLL;
using IDAL;
using Model;
using System.Collections.Generic;
using System.Linq;

namespace BLL
{
    public class UzytkownicyWSerwisie : IUzytkownicyWSerwisie
    {
        private readonly IUzytkownikRepository repo;

        public UzytkownicyWSerwisie(IUzytkownikRepository repo) => this.repo = repo;

        public IEnumerable<Uzytkownik> PobierzPosortowanychUzytkownikow() =>
            repo.PobierzWszystkich().OrderBy(u => u.Nazwa);

        public int PoliczUzytkownikow() => repo.PobierzWszystkich().Count();

        public IEnumerable<Uzytkownik> PobierzWszystkich() => repo.PobierzWszystkich().ToList();

        public Uzytkownik PobierzPoId(int id) => repo.PobierzPoId(id);

        public void Dodaj(Uzytkownik uzytkownik)
        {
            repo.Dodaj(uzytkownik);
            repo.Zapisz();
        }

        public void Usun(int id)
        {
            repo.Usun(id);
            repo.Zapisz();
        }

        public void Aktualizuj(Uzytkownik uzytkownik)
        {
            repo.Aktualizuj(uzytkownik);
            repo.Zapisz();
        }

        public bool SprawdzHaslo(int id, string haslo)
        {
            var uzytkownik = repo.PobierzPoId(id);
            return uzytkownik != null && uzytkownik.Haslo == haslo;
        }
    }
}