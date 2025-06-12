using System.Collections.Generic;
using Model;

namespace IBLL
{
    public interface IUzytkownicyWSerwisie
    {
        int PoliczUzytkownikow();
        IEnumerable<Uzytkownik> PobierzPosortowanychUzytkownikow();
        IEnumerable<Uzytkownik> PobierzWszystkich();
        Uzytkownik PobierzPoId(int id);
        void Dodaj(Uzytkownik uzytkownik);
        void Usun(int id);
        void Aktualizuj(Uzytkownik uzytkownik);
        bool SprawdzHaslo(int id, string haslo);
    }
}
