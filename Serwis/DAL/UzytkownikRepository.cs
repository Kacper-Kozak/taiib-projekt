using IDAL;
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
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        public IQueryable<Uzytkownik> GetUzytkownicy()
        {
            return db.Uzytkownicy;
        }

        public Uzytkownik GetUzytkownikByID(int uzytkownikId)
        {
            throw new NotImplementedException();
        }

        public void InsertUzytkownik(Uzytkownik uzytkownik)
        {
            throw new NotImplementedException();
        }

        public void Save()
        {
            throw new NotImplementedException();
        }

        public void UpdateUzytkownik(Uzytkownik uzytkownik)
        {
            throw new NotImplementedException();
        }
    }
}
