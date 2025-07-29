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
    public class ZasobRepository: IZasobRepository
    {
        private readonly DbSerwis db;

        public ZasobRepository(DbSerwis db) => this.db = db;

        public async Task<IEnumerable<Zasob>> PobierzWszystkie() => await db.Zasoby
            .Include(z => z.PowiazaneZamowienia).ToListAsync();

        public async Task<Zasob?> PobierzPoId(int id)
        {
            return await db.Zasoby.Include(z => z.PowiazaneZamowienia)
            .FirstOrDefaultAsync(z => z.ZasobId == id);
        }

        public async Task Dodaj(Zasob zasob)
        {
            if (zasob == null) throw new ArgumentNullException(nameof(zasob));
            await db.Zasoby.AddAsync(zasob);
        }

        public async Task Usun(int id)
        {
            var zasob = await db.Zasoby.FindAsync(id);
            if (zasob != null) db.Zasoby.Remove(zasob);
        }

        public Task Aktualizuj(Zasob zasob)
        {
            if (zasob == null) throw new ArgumentNullException(nameof(zasob));
            db.Entry(zasob).State = EntityState.Modified;

            return Task.CompletedTask;
        }

        public async Task Zapisz() => await db.SaveChangesAsync();

        public void Dispose() => db.Dispose();
    }
}
