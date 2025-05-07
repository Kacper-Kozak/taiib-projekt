using IBLL;
using IDAL;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class ZarzadzanieZasobami : IZarzadzanieZasobami
    {
        private readonly IZasobRepository repo;

        public ZarzadzanieZasobami(IZasobRepository repo) => this.repo = repo;

        public IEnumerable<Zasob> PobierzWszystkiePosortowane() =>
            repo.PobierzWszystkie().OrderBy(z => z.Nazwa);

        public IEnumerable<Zasob> PobierzZasobyPonizejStanu(int minimalnyStanMagazynowy) =>
            repo.PobierzWszystkie().Where(z => z.Ilosc < minimalnyStanMagazynowy).OrderBy(z => z.Nazwa);

        public Zasob PobierzZasobZeZamowieniami(int zasobId) => //zmienić na 'PobierzZasobPoId'?
            repo.PobierzPoId(zasobId);

        public int PoliczZasoby() => repo.PobierzWszystkie().Count();

        public int SumarycznaIloscZasobow() => repo.PobierzWszystkie().Sum(z => z.Ilosc);
    }
}