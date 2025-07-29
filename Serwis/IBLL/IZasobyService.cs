using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBLL
{
    public interface IZasobyService
    {
        Task<IEnumerable<Zasob>> PobierzPosortowaneZasoby();
        Task<IEnumerable<Zasob>> PobierzZasobyPonizejStanu(int minimalnyStanMagazynowy);
        Task<Zasob?> PobierzZasobPoId(int zasobId);
        Task<int> PoliczZasoby();
        Task<int> SumarycznaIloscZasobow();
        Task Dodaj(Zasob zasob);
        Task Usun(int id);
        Task Aktualizuj(Zasob zasob);
    }
}