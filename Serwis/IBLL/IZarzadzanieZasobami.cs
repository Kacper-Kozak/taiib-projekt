using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBLL
{
    public interface IZarzadzanieZasobami
    {
        IEnumerable<Zasob> PobierzPosortowaneZasoby();
        IEnumerable<Zasob> PobierzZasobyPonizejStanu(int minimalnyStanMagazynowy);
        Zasob PobierzZasobPoId(int zasobId);
        int PoliczZasoby();
        int SumarycznaIloscZasobow();
        void Dodaj(Zasob zasob);
        void Usun(int id);
        void Aktualizuj(Zasob zasob);
    }
}