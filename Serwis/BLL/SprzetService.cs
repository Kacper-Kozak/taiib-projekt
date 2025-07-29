using IBLL;
using IDAL;
using Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BLL
{
    public class SprzetService : ISprzetService
    {
        private readonly ISprzetRepository repo;

        public SprzetService(ISprzetRepository repo) => this.repo = repo;

        public async Task<IEnumerable<Sprzet>> PobierzPosortowaneSprzety() =>
            (await repo.PobierzWszystkie()).OrderBy(s => s.Nazwa);

        public async Task<Sprzet?> PobierzSprzetPoId(int id) =>
            await repo.PobierzPoId(id);

        public async Task<int> PoliczSprzety() => (await repo.PobierzWszystkie()).Count();

        public async Task Dodaj(Sprzet sprzet)
        {
            await repo.Dodaj(sprzet);
            await repo.Zapisz();
        }

        public async Task Usun(int id)
        {
            await repo.Usun(id);
            await repo.Zapisz();
        }

        public async Task Aktualizuj(Sprzet sprzet)
        {
            await repo.Aktualizuj(sprzet);
            await repo.Zapisz();
        }
    }
}
