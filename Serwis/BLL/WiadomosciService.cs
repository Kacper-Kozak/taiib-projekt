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
    public class WiadomosciService : IWiadomosciService
    {
        private readonly IWiadomoscRepository repo;

        public WiadomosciService(IWiadomoscRepository repo) => this.repo = repo;

        public async Task<IEnumerable<Wiadomosc>> PobierzWszystkieWiadomosci() =>
            (await repo.PobierzWszystkie()).OrderByDescending(w => w.DataWyslania);

        public async Task<IEnumerable<Wiadomosc>> PobierzWiadomosciPoNadawcy(int nadawcaId) =>
            (await repo.PobierzPoNadawcy(nadawcaId)).OrderByDescending(w => w.DataWyslania);

        public async Task<IEnumerable<Wiadomosc>> PobierzWiadomosciPoAdresacie(int adresatId) =>
            (await repo.PobierzPoAdresacie(adresatId)).OrderByDescending(w => w.DataWyslania);

        public async Task<IEnumerable<Wiadomosc>> PobierzWiadomosciPoZleceniu(int zlecenieId) =>
            (await repo.PobierzPoZleceniu(zlecenieId)).OrderByDescending(w => w.DataWyslania);

        public async Task<Wiadomosc?> PobierzWiadomoscPoId(int id) => await repo.PobierzPoId(id);

        public async Task DodajWiadomosc(Wiadomosc wiadomosc)
        {
            if (wiadomosc == null)
                throw new ArgumentNullException(nameof(wiadomosc));

            wiadomosc.DataWyslania = DateTime.Now;
            await repo.Dodaj(wiadomosc);
            await repo.Zapisz();
        }

        public async Task UsunWiadomosc(int id)
        {
            await repo.Usun(id);
            await repo.Zapisz();
        }

        public async Task AktualizujWiadomosc(Wiadomosc wiadomosc)
        {
            if (wiadomosc == null)
                throw new ArgumentNullException(nameof(wiadomosc));

            await repo.Aktualizuj(wiadomosc);
            await repo.Zapisz();
        }

        public async Task WyslijWiadomosc(int nadawcaId, int adresatId, int zlecenieId, string tresc)
        {
            if (string.IsNullOrEmpty(tresc))
                throw new ArgumentException("Treść wiadomości nie może być pusta", nameof(tresc));

            var wiadomosc = new Wiadomosc
            {
                NadawcaId = nadawcaId,
                AdresatId = adresatId,
                ZlecenieId = zlecenieId,
                Tresc = tresc,
                DataWyslania = DateTime.Now
            };

            await repo.Dodaj(wiadomosc);
            await repo.Zapisz();
        }

        public async Task<int> PoliczWiadomosci() => (await(repo.PobierzWszystkie())).Count();
    }
}