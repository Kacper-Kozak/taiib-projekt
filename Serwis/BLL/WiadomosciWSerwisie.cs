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
    public class WiadomosciWSerwisie : IWiadomosciWSerwisie
    {
        private readonly IWiadomoscRepository repo;

        public WiadomosciWSerwisie(IWiadomoscRepository repo) => this.repo = repo;

        public IEnumerable<Wiadomosc> PobierzWszystkieWiadomosci() =>
            repo.PobierzWszystkie().OrderByDescending(w => w.DataWyslania);

        public IEnumerable<Wiadomosc> PobierzWiadomosciPoNadawcy(int nadawcaId) =>
            repo.PobierzWiadomosciPoNadawcy(nadawcaId).OrderByDescending(w => w.DataWyslania);

        public IEnumerable<Wiadomosc> PobierzWiadomosciPoAdresacie(int adresatId) =>
            repo.PobierzWiadomosciPoAdresacie(adresatId).OrderByDescending(w => w.DataWyslania);

        public IEnumerable<Wiadomosc> PobierzWiadomosciPoZleceniu(int zlecenieId) =>
            repo.PobierzWiadomosciPoZleceniu(zlecenieId).OrderByDescending(w => w.DataWyslania);

        public Wiadomosc PobierzWiadomoscPoId(int id) => repo.PobierzPoId(id);

        public void DodajWiadomosc(Wiadomosc wiadomosc)
        {
            if (wiadomosc == null)
                throw new ArgumentNullException(nameof(wiadomosc));

            wiadomosc.DataWyslania = DateTime.Now;
            repo.Dodaj(wiadomosc);
            repo.Zapisz();
        }

        public void UsunWiadomosc(int id)
        {
            repo.Usun(id);
            repo.Zapisz();
        }

        public void AktualizujWiadomosc(Wiadomosc wiadomosc)
        {
            if (wiadomosc == null)
                throw new ArgumentNullException(nameof(wiadomosc));

            repo.Aktualizuj(wiadomosc);
            repo.Zapisz();
        }

        public void WyslijWiadomosc(int nadawcaId, int adresatId, int zlecenieId, string tresc)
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

            repo.Dodaj(wiadomosc);
            repo.Zapisz();
        }

        public int PoliczWiadomosci() => repo.PobierzWszystkie().Count();
    }
}