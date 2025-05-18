using IDAL;
using Microsoft.EntityFrameworkCore;
using Model;

namespace DAL
{
    public class UzytkownikRepository : IUzytkownikRepository
    {
        private readonly DbSerwis db;

        public UzytkownikRepository(DbSerwis db) => this.db = db;

        public IQueryable<Uzytkownik> PobierzWszystkich() => db.Uzytkownicy;

        public Uzytkownik PobierzPoId(int id) => db.Uzytkownicy.Find(id);

        public void Dodaj(Uzytkownik uzytkownik)
        {
            if (uzytkownik == null) throw new ArgumentNullException(nameof(uzytkownik));
            db.Uzytkownicy.Add(uzytkownik);
        }

        public void Usun(int id)
        {
            var uzytkownik = db.Uzytkownicy.Find(id);
            if (uzytkownik != null) db.Uzytkownicy.Remove(uzytkownik);
        }

        public void Aktualizuj(Uzytkownik uzytkownik)
        {
            if (uzytkownik == null) throw new ArgumentNullException(nameof(uzytkownik));
            db.Entry(uzytkownik).State = EntityState.Modified;
        }

        public void Zapisz() => db.SaveChanges();

        public void Dispose() => db.Dispose();
    }
}
