using IBLL;
using IDAL;
using Model;

namespace BLL
{
    public class UzytkownicyWSerwisie : IUzytkownicyWSerwisie
    {
        private readonly IUzytkownikRepository repo;

        public UzytkownicyWSerwisie(IUzytkownikRepository repo) => this.repo = repo;

        public IEnumerable<Uzytkownik> PobierzPosortowanychUzytkownikow() =>
            repo.PobierzWszystkich().OrderBy(u => u.Nazwa);

        public int PoliczUzytkownikow() => repo.PobierzWszystkich().Count();
    }
}
