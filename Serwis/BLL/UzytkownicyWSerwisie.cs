using IBLL;
using IDAL;
using Model;

namespace BLL
{
    public class UzytkownicyWSerwisie : IUzytkownicyWSerwisie
    {
        IUzytkownikRepository repo;
        
        public UzytkownicyWSerwisie(IUzytkownikRepository repo)
        {
            this.repo = repo;
        }
        public IEnumerable<Uzytkownik> PobierzPosortowanychUrzytkonikow()
        {
            return repo.GetUzytkownicy().OrderBy(u => u.Nazwa);
        }

        public int PoliczUzytkowników()
        {
            return repo.GetUzytkownicy().Count();
        }
    }
}
