using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IBLL;
using IDAL;
using Model;

namespace BLL
{
    public class ZamowieniaService : IZamowieniaService
    {
        private readonly IZamowienieRepository repo;

        public ZamowieniaService(IZamowienieRepository repo) => this.repo = repo;

        public async Task<IEnumerable<Zamowienie>> PobierzPosortowaneZamowienia()
        {
            return (await repo.PobierzWszystkie()).OrderByDescending(z => z.ZamowienieId);
        }

        public async Task<IEnumerable<Zamowienie>> PobierzZamowieniaSortPoDacieMal(DateTime data)
        {
            return (await repo.PobierzWszystkie()).OrderByDescending(z => z.Data);
        }

        public async Task<IEnumerable<Zamowienie>> PobierzZamowieniaSortPoDacieRos(DateTime data)
        {
            return (await repo.PobierzWszystkie()).OrderBy(z => z.Data);
        }

        public async Task<IEnumerable<Zamowienie>> PobierzZamowieniaWgDaty(DateTime data)
        {
            return (await repo.PobierzWszystkie()).Where(z => z.Data == data).OrderByDescending(z => z.ZamowienieId);
        }

        public async Task<Zamowienie?> PobierzZamowieniePoId(int id)
        {
            return await repo.PobierzPoId(id);
        }

        public async Task<int> PoliczZamowienia()
        {
            return (await repo.PobierzWszystkie()).Count();
        }

        public async Task Dodaj(Zamowienie zamowienie)
        {
            await repo.Dodaj(zamowienie);
            await repo.Zapisz();
        }

        public async Task Usun(int id)
        {
            await repo.Usun(id);
            await repo.Zapisz();
        }

        public async Task Aktualizuj(Zamowienie zamowienie)
        {
            await repo.Aktualizuj(zamowienie);
            await repo.Zapisz();
        }
    }
}
