using IDAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class SprzetRepository : ISprzetRepository
    {
        private readonly DbSerwis db;

        public SprzetRepository(DbSerwis db) => this.db = db;

        public async Task<IEnumerable<Sprzet>> PobierzWszystkie() => await db.Sprzety.ToListAsync();

        public async Task<Sprzet?> PobierzPoId(int id) => await db.Sprzety.FindAsync(id);

        public async Task<Sprzet?> PobierzPoNrSeryjnym(string nrSer) =>
            await db.Sprzety.FirstOrDefaultAsync(e => e.NrSeryjny == nrSer);

        public async Task Dodaj(Sprzet sprzet)
        {
            if (sprzet == null) throw new ArgumentNullException(nameof(sprzet));
            await db.Sprzety.AddAsync(sprzet);
        }

        public async Task Usun(int id)
        {
            var sprzet = await db.Sprzety.FindAsync(id);
            if (sprzet != null) db.Sprzety.Remove(sprzet);
        }

        public Task Aktualizuj(Sprzet sprzet)
        {
            if (sprzet == null) throw new ArgumentNullException(nameof(sprzet));
            db.Entry(sprzet).State = EntityState.Modified;

            return Task.CompletedTask;
        }

        public async Task Zapisz() => await db.SaveChangesAsync();

        public void Dispose() => db.Dispose();
    }
}

