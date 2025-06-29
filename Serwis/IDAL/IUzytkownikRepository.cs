using Model;

namespace IDAL
{
    public interface IUzytkownikRepository : IDisposable
    {
        Task<IEnumerable<Uzytkownik>> PobierzWszystkich();
        Task<Uzytkownik?> PobierzPoId(int id);
        Task<Uzytkownik?> PobierzPoNazwie(string nazwa);
        void Dodaj(Uzytkownik uzytkownik);
        void Usun(int id);
        void Aktualizuj(Uzytkownik uzytkownik);
        void Zapisz();
    }
}
