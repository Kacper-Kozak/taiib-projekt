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

        public async Task<IEnumerable<Wiadomosc>> PobierzWszystkie() => await db.Wiadomosci
            .Include(w => w.Zlecenie)
            .Include(w => w.Adresat)
            .Include(w => w.Nadawca)
            .ToListAsync();

        public async Task<Wiadomosc?> PobierzPoId(int id) => await db.Wiadomosci
            .Include(w => w.Zlecenie)
            .Include(w => w.Adresat)
            .Include(w => w.Nadawca)
            .FirstOrDefaultAsync(z => z.WiadomoscId == id);

        public async Task<IEnumerable<Wiadomosc>> PobierzPoNadawcy(int nadawcaId) => await db.Wiadomosci
            .Include(w => w.Zlecenie)
            .Include(w => w.Adresat)
            .Include(w => w.Nadawca)
            .Where(z => z.NadawcaId == nadawcaId)
            .ToListAsync();

        public async Task<IEnumerable<Wiadomosc>> PobierzPoAdresacie(int adresatId) => await db.Wiadomosci
            .Include(w => w.Zlecenie)
            .Include(w => w.Adresat)
            .Include(w => w.Nadawca)
            .Where(z => z.AdresatId == adresatId)
            .ToListAsync();

        public async Task<IEnumerable<Wiadomosc>> PobierzPoZleceniu(int zlecenieId) => await db.Wiadomosci
            .Include(w => w.Zlecenie)
            .Include(w => w.Adresat)
            .Include(w => w.Nadawca)
            .Where(z => z.ZlecenieId == zlecenieId)
            .ToListAsync();

        public async Task Dodaj(Wiadomosc wiadomosc)
        {
            if (wiadomosc == null) throw new ArgumentNullException(nameof(wiadomosc));
            await db.Wiadomosci.AddAsync(wiadomosc);
        }

        public async Task Usun(int id)
        {
            var wiadomosc = await db.Wiadomosci.FindAsync(id);
            if (wiadomosc != null) db.Wiadomosci.Remove(wiadomosc);
        }

        public Task Aktualizuj(Wiadomosc wiadomosc)
        {
            if (wiadomosc == null) throw new ArgumentNullException(nameof(wiadomosc));
            db.Entry(wiadomosc).State = EntityState.Modified;

            return Task.CompletedTask;
        }

        public async Task Zapisz() => await db.SaveChangesAsync();

        public void Dispose() => db.Dispose();
    }
}