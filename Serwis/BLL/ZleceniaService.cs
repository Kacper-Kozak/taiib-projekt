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
    public class ZleceniaService : IZleceniaService
    {
        private readonly IZlecenieRepository repo;

        public ZleceniaService(IZlecenieRepository repo) => this.repo = repo;

        public async Task<IEnumerable<Zlecenie>> PobierzPosortowaneZlecenia()
        {
            var zlecenia = await repo.PobierzWszystkie();
            return zlecenia.OrderByDescending(z => z.ZlecenieId);
        }

        public async Task<IEnumerable<Zlecenie>> PobierzZleceniaWgStatusu(StatusZlecenia status)
        {
            var zlecenia = await repo.PobierzWszystkie();
            return zlecenia.Where(z => z.Status == status).OrderByDescending(z => z.ZlecenieId);
        }

        public async Task<IEnumerable<Zlecenie>> PobierzZleceniaUzytkownika(int uzytkownikId, bool jakoZleceniodawca)
        {
            var zlecenia = await repo.PobierzWszystkie();
            
            if (jakoZleceniodawca)
                return zlecenia.Where(z => z.ZleceniodawcaId == uzytkownikId).OrderByDescending(z => z.ZlecenieId);

            return zlecenia.Where(z => z.WykonawcaId == uzytkownikId).OrderByDescending(z => z.ZlecenieId);
        }

        public async Task<Zlecenie> PobierzZleceniePoId(int id) =>
            await repo.PobierzPoId(id);

        public async Task<int> PoliczZlecenia()
        {
            var zlecenia = await repo.PobierzWszystkie();
            return zlecenia.Count();
        }

        public Task Dodaj(Zlecenie zlecenie)
        {
            repo.Dodaj(zlecenie);
            repo.Zapisz();
            return Task.CompletedTask;
        }

        public Task Usun(int id)
        {
            repo.Usun(id);
            repo.Zapisz();
            return Task.CompletedTask;
        }

        public Task Aktualizuj(Zlecenie zlecenie)
        {
            repo.Aktualizuj(zlecenie);
            repo.Zapisz();
            return Task.CompletedTask;
        }
    }
}
