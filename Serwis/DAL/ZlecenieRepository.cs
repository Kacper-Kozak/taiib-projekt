using IDAL;
using Microsoft.EntityFrameworkCore;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ZlecenieRepository : IZlecenieRepository
    {
        private readonly DbSerwis db;

        public ZlecenieRepository(DbSerwis db) => this.db = db;

        public async Task<IEnumerable<Zlecenie>> PobierzWszystkie() =>
            await db.Zlecenia
                .Include(z => z.Zleceniodawca)
                .Include(z => z.Wykonawca)
                .Include(z => z.Sprzety)
                .ToListAsync();

        public async Task<Zlecenie?> PobierzPoId(int id) =>
            await db.Zlecenia
                .Include(z => z.Zleceniodawca)
                .Include(z => z.Wykonawca)
                .Include(z => z.Sprzety)
                .Include(z => z.Wiadomosci)
                .FirstOrDefaultAsync(z => z.ZlecenieId == id);

        public async Task Dodaj(Zlecenie zlecenie)
        {
            if (zlecenie == null) throw new ArgumentNullException(nameof(zlecenie));
            await db.Zlecenia.AddAsync(zlecenie);
        }

        public async Task Usun(int id)
        {
            var zlecenie = await db.Zlecenia.FindAsync(id);
            if (zlecenie != null) db.Zlecenia.Remove(zlecenie);
        }

        public Task Aktualizuj(Zlecenie zlecenie)
        {
            if (zlecenie == null) throw new ArgumentNullException(nameof(zlecenie));
            db.Entry(zlecenie).State = EntityState.Modified;
            return Task.CompletedTask;
        }

        public async Task Zapisz() => await db.SaveChangesAsync();

        public void Dispose() => db.Dispose();
    }
}