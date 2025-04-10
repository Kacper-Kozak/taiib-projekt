using Model;

namespace IBLL
{
    public interface IUzytkownicyWSerwisie
    {
        int PoliczUzytkowników();
        IEnumerable<Uzytkownik> PobierzPosortowanychUrzytkonikow();
    }
}
