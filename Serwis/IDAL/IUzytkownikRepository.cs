using Model;

namespace IDAL
{
    public interface IUzytkownikRepository : IDisposable
    {
        Task<IEnumerable<Uzytkownik>> PobierzWszystkich();
        Task<Uzytkownik?> PobierzPoId(int id);
        Task<Uzytkownik?> PobierzPoNazwie(string nazwa);
        Task Dodaj(Uzytkownik uzytkownik);
        Task Usun(int id);
        Task Aktualizuj(Uzytkownik uzytkownik);
        Task Zapisz();
    }
}
