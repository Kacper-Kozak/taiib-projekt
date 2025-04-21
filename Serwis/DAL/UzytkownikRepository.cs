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
    public class UzytkownikRepository : IUzytkownikRepository
    {
        public DbSerwis db;

        public UzytkownikRepository(DbSerwis db) { 
            this.db = db;
        }

        public void DeleteUzytkownik(int uzytkownikId)
        {
            var uzytkownik = db.Uzytkownicy.Find(uzytkownikId);
            if (uzytkownik != null)
            {
                db.Uzytkownicy.Remove(uzytkownik);
            }
        }

        public void Dispose()
        {
            db.Dispose();
        }

        public IQueryable<Uzytkownik> GetUzytkownicy()
        {
            return db.Uzytkownicy;
        }

        public Uzytkownik GetUzytkownikByID(int uzytkownikId)
        {
            return db.Uzytkownicy.Find(uzytkownikId);
        }

        public void InsertUzytkownik(Uzytkownik uzytkownik)
        {
            if (uzytkownik == null)
            {
                throw new ArgumentNullException(nameof(uzytkownik));
            }
            db.Uzytkownicy.Add(uzytkownik);
        }

        public void Save()
        {
            db.SaveChanges();
        }

        public void UpdateUzytkownik(Uzytkownik uzytkownik)
        {
            if (uzytkownik == null)
            {
                throw new ArgumentNullException(nameof(uzytkownik));
            }
            db.Entry(uzytkownik).State = EntityState.Modified;
        }
    }
}
