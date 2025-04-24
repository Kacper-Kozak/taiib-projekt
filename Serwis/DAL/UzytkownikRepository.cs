using IDAL;
using Microsoft.EntityFrameworkCore;
using Model;

namespace DAL
{
    public class UzytkownikRepository : IUzytkownikRepository
    {
        private readonly DbSerwis db;

        public UzytkownikRepository(DbSerwis db) => this.db = db;

        public IQueryable<Uzytkownik> PobierzUzytkownikow() => db.Uzytkownicy;

        public Uzytkownik PobierzUzytkownikaPoId(int id) => db.Uzytkownicy.Find(id);

        public void DodajUzytkownika(Uzytkownik uzytkownik)
        {
            if (uzytkownik == null) throw new ArgumentNullException(nameof(uzytkownik));
            db.Uzytkownicy.Add(uzytkownik);
        }

        public void UsunUzytkownika(int id)
        {
            var uzytkownik = db.Uzytkownicy.Find(id);
            if (uzytkownik != null) db.Uzytkownicy.Remove(uzytkownik);
        }

        public void AktualizujUzytkownika(Uzytkownik uzytkownik)
        {
            if (uzytkownik == null) throw new ArgumentNullException(nameof(uzytkownik));
            db.Entry(uzytkownik).State = EntityState.Modified;
        }

        public void Zapisz() => db.SaveChanges();

        public void Dispose() => db.Dispose();
    }
}
