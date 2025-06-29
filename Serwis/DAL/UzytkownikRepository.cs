using IDAL;
using Microsoft.EntityFrameworkCore;
using Model;

namespace DAL
{
    public class UzytkownikRepository : IUzytkownikRepository
    {
        private readonly DbSerwis db;

        public UzytkownikRepository(DbSerwis db) => this.db = db;

        public async Task<IEnumerable<Uzytkownik>> PobierzWszystkich() => await db.Uzytkownicy.ToListAsync();

        public async Task<Uzytkownik?> PobierzPoId(int id) => await db.Uzytkownicy.FindAsync(id);

        public async Task<Uzytkownik?> PobierzPoNazwie(string nazwa) =>
            await db.Uzytkownicy.FirstOrDefaultAsync(e => e.Nazwa == nazwa);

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
