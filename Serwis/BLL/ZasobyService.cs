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
    public class ZasobyService : IZasobyService
    {
        private readonly IZasobRepository repo;

        public ZasobyService(IZasobRepository repo) => this.repo = repo;

        public async Task<IEnumerable<Zasob>> PobierzPosortowaneZasoby() =>
            (await repo.PobierzWszystkie()).OrderBy(z => z.Nazwa);

        public async Task<IEnumerable<Zasob>> PobierzZasobyPonizejStanu(int minimalnyStanMagazynowy) =>
            (await repo.PobierzWszystkie()).Where(z => z.Ilosc < minimalnyStanMagazynowy).OrderBy(z => z.Nazwa);

        public async Task<Zasob?> PobierzZasobPoId(int zasobId) =>
            await repo.PobierzPoId(zasobId);

        public async Task<int> PoliczZasoby() => (await repo.PobierzWszystkie()).Count();

        public async Task<int> SumarycznaIloscZasobow() => (await repo.PobierzWszystkie()).Sum(z => z.Ilosc);

        public async Task Dodaj(Zasob zasob)
        {
            await repo.Dodaj(zasob);
            await repo.Zapisz();
        }

        public async Task Usun(int id)
        {
            await repo.Usun(id);
            await repo.Zapisz();
        }

        public async Task Aktualizuj(Zasob zasob)
        {
            await repo.Aktualizuj(zasob);
            await repo.Zapisz();
        }
    }
}