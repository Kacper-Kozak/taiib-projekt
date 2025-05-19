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

        public IQueryable<Sprzet> PobierzWszystkie() => db.Sprzety;

        public Sprzet PobierzPoId(int id) => db.Sprzety.Find(id);

        public Sprzet PobierzPoNrSeryjnym(string nrSer) 
        {
            Sprzet temp;
            try
            {
                temp = db.Sprzety.First(s => s.NrSeryjny == nrSer);
            }
            catch(InvalidOperationException e)
            {
                return null;
            }

            return temp;
        } 

        public void Dodaj(Sprzet sprzet)
        {
            if (sprzet == null) throw new ArgumentNullException(nameof(sprzet));
            db.Sprzety.Add(sprzet);
        }

        public void Usun(int id)
        {
            var sprzet = db.Sprzety.Find(id);
            if (sprzet != null) db.Sprzety.Remove(sprzet);
        }

        public void Aktualizuj(Sprzet sprzet)
        {
            if (sprzet == null) throw new ArgumentNullException(nameof(sprzet));
            db.Entry(sprzet).State = EntityState.Modified;
        }

        public void Zapisz() => db.SaveChanges();

        public void Dispose() => db.Dispose();


    }
}

