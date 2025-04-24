using Model;

namespace IBLL
{
    public interface IUzytkownicyWSerwisie
    {
        int PoliczUzytkownikow();
        IEnumerable<Uzytkownik> PobierzPosortowanychUzytkownikow();
    }
}
