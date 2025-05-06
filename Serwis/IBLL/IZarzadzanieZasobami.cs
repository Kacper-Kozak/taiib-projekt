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
        IEnumerable<Zasob> PobierzWszystkiePosortowane();
        IEnumerable<Zasob> PobierzZasobyPonizejStanu(int minimalnyStanMagazynowy);
        Zasob PobierzZasobZeZamowieniami(int zasobId);
        int PoliczZasoby();
        int SumarycznaIloscZasobow();
    }
}