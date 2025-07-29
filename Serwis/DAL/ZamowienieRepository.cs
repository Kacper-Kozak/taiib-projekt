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
    public class ZamowienieRepository: IZamowienieRepository
    {
        private readonly DbSerwis db;
        public ZamowienieRepository(DbSerwis db) => this.db = db;

        public async Task<IEnumerable<Zamowienie>> PobierzWszystkie() => await db.Zamowienia
            .Include(z => z.PowiazaneZasoby).ToListAsync();

        public async Task<Zamowienie?> PobierzPoId(int id) => await db.Zamowienia
            .Include(z => z.PowiazaneZasoby)
            .FirstOrDefaultAsync(z => z.ZamowienieId == id);

        public async Task Dodaj(Zamowienie zamowienie)
        {
            if (zamowienie == null) throw new ArgumentNullException(nameof(zamowienie));
            await db.Zamowienia.AddAsync(zamowienie);
        }

        public async Task Usun(int id)
        {
            var zamowienie = await db.Zamowienia.FindAsync(id);
            if (zamowienie != null) db.Zamowienia.Remove(zamowienie);
        }

        public Task Aktualizuj(Zamowienie zlecenie)
        {
            if (zlecenie == null) throw new ArgumentNullException(nameof(zlecenie));
            db.Entry(zlecenie).State = EntityState.Modified;

            return Task.CompletedTask;
        }

        public async Task Zapisz() => await db.SaveChangesAsync();
        public void Dispose() => db.Dispose();
    }
}
