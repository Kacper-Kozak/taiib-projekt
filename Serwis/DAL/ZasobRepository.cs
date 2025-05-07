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

        public IQueryable<Zasob> PobierzWszystkie() => db.Zasoby
            .Include(z => z.PowiazaneZamowienia);

        public Zasob PobierzPoId(int id)
        {
            return db.Zasoby.Include(z => z.PowiazaneZamowienia)
            .FirstOrDefault(z => z.ZasobId == id);
        }

        public void Dodaj(Zasob zasob)
        {
            if (zasob == null) throw new ArgumentNullException(nameof(zasob));
            db.Zasoby.Add(zasob);
        }

        public void Usun(int id)
        {
            var zasob = db.Zasoby.Find(id);
            if (zasob != null) db.Zasoby.Remove(zasob);
        }

        public void Aktualizuj(Zasob zasob)
        {
            if (zasob == null) throw new ArgumentNullException(nameof(zasob));
            db.Entry(zasob).State = EntityState.Modified;
        }

        public void Zapisz() => db.SaveChanges();

        public void Dispose() => db.Dispose();
    }
}
