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

        public IQueryable<Zamowienie> PobierzWszystkie() => db.Zamowienia
            .Include(z => z.PowiazaneZasoby);

        public Zamowienie PobierzPoId(int id) => db.Zamowienia
            .Include(z => z.PowiazaneZasoby)
            .FirstOrDefault(z => z.ZamowienieId == id);

        public void Dodaj(Zamowienie zamowienie)
        {
            if (zamowienie == null) throw new ArgumentNullException(nameof(zamowienie));
            db.Zamowienia.Add(zamowienie);
        }

        public void Usun(int id)
        {
            var zamowienie = db.Zamowienia.Find(id);
            if (zamowienie != null) db.Zamowienia.Remove(zamowienie);
        }

        public void Aktualizuj(Zamowienie zlecenie)
        {
            if (zlecenie == null) throw new ArgumentNullException(nameof(zlecenie));
            db.Entry(zlecenie).State = EntityState.Modified;
        }

        public void Zapisz() => db.SaveChanges();
        public void Dispose() => db.Dispose();



    }
}
