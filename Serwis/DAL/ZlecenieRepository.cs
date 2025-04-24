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

        public IQueryable<Zlecenie> PobierzWszystkie() => db.Zlecenia
            .Include(z => z.Zleceniodawca)
            .Include(z => z.Wykonawca)
            .Include(z => z.Sprzety);

        public Zlecenie PobierzPoId(int id) => db.Zlecenia
            .Include(z => z.Zleceniodawca)
            .Include(z => z.Wykonawca)
            .Include(z => z.Sprzety)
            .Include(z => z.Wiadomosci)
            .FirstOrDefault(z => z.ZlecenieId == id);

        public void Dodaj(Zlecenie zlecenie)
        {
            if (zlecenie == null) throw new ArgumentNullException(nameof(zlecenie));
            db.Zlecenia.Add(zlecenie);
        }

        public void Usun(int id)
        {
            var zlecenie = db.Zlecenia.Find(id);
            if (zlecenie != null) db.Zlecenia.Remove(zlecenie);
        }

        public void Aktualizuj(Zlecenie zlecenie)
        {
            if (zlecenie == null) throw new ArgumentNullException(nameof(zlecenie));
            db.Entry(zlecenie).State = EntityState.Modified;
        }

        public void Zapisz() => db.SaveChanges();

        public void Dispose() => db.Dispose();
    }
}