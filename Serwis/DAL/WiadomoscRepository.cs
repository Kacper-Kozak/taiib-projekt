using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using IDAL;
using Microsoft.EntityFrameworkCore;
using Model;

namespace DAL
{
    public class WiadomoscRepository : IWiadomoscRepository
    {
        private readonly DbSerwis db;

        public WiadomoscRepository(DbSerwis db) => this.db = db;

        public IQueryable<Wiadomosc> PobierzWszystkie() => db.Wiadomosci
            .Include(w => w.Zlecenie)
            .Include(w => w.Adresat)
            .Include(w => w.Nadawca);

        public Wiadomosc PobierzPoId(int id) => db.Wiadomosci
            .Include(w => w.Zlecenie)
            .Include(w => w.Adresat)
            .Include(w => w.Nadawca)
            .FirstOrDefault(z => z.WiadomoscId == id);

        public IQueryable<Wiadomosc> PobierzWiadomosciPoNadawcy(int nadawcaId) => db.Wiadomosci
            .Include(w => w.Zlecenie)
            .Include(w => w.Adresat)
            .Include(w => w.Nadawca)
            .Where(z => z.NadawcaId == nadawcaId);

        public IQueryable<Wiadomosc> PobierzWiadomosciPoAdresacie(int adresatId) => db.Wiadomosci
            .Include(w => w.Zlecenie)
            .Include(w => w.Adresat)
            .Include(w => w.Nadawca)
            .Where(z => z.AdresatId == adresatId);

        public IQueryable<Wiadomosc> PobierzWiadomosciPoZleceniu(int zlecenieId) => db.Wiadomosci
            .Include(w => w.Zlecenie)
            .Include(w => w.Adresat)
            .Include(w => w.Nadawca)
            .Where(z => z.ZlecenieId == zlecenieId);

        public void Dodaj(Wiadomosc wiadomosc)
        {
            if (wiadomosc == null) throw new ArgumentNullException(nameof(wiadomosc));
            db.Wiadomosci.Add(wiadomosc);
        }

        public void Usun(int id)
        {
            var wiadomosc = db.Wiadomosci.Find(id);
            if (wiadomosc != null) db.Wiadomosci.Remove(wiadomosc);
        }

        public void Aktualizuj(Wiadomosc wiadomosc)
        {
            if (wiadomosc == null) throw new ArgumentNullException(nameof(wiadomosc));
            db.Entry(wiadomosc).State = EntityState.Modified;
        }

        public void Zapisz() => db.SaveChanges();

        public void Dispose() => db.Dispose();
    }
}