using IDAL;
using Microsoft.EntityFrameworkCore;
using Model;
using System.Threading.Tasks;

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

        public async Task Dodaj(Uzytkownik uzytkownik)
        {
            if (uzytkownik == null) throw new ArgumentNullException(nameof(uzytkownik));
            await db.Uzytkownicy.AddAsync(uzytkownik);
        }

        public async Task Usun(int id)
        {
            var uzytkownik = await db.Uzytkownicy.FindAsync(id);
            if (uzytkownik != null) db.Uzytkownicy.Remove(uzytkownik);
        }

        public Task Aktualizuj(Uzytkownik uzytkownik)
        {
            if (uzytkownik == null) throw new ArgumentNullException(nameof(uzytkownik));
            db.Entry(uzytkownik).State = EntityState.Modified;
            return Task.CompletedTask;
        }

        public async Task Zapisz() => await db.SaveChangesAsync();

        public void Dispose() => db.Dispose();
    }
}
