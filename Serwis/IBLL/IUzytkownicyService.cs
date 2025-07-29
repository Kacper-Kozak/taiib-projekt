using DAL.DTOs;
using Model;

namespace IBLL
{
    public interface IUzytkownicyService
    {
        Task<int> PoliczUzytkownikow();
        Task<IEnumerable<Uzytkownik>> PobierzPosortowanychUzytkownikow();
        Task<IEnumerable<Uzytkownik>> PobierzWszystkich();
        Task<Uzytkownik?> PobierzPoId(int id);
        Task Dodaj(Uzytkownik uzytkownik);
        Task Usun(int id);
        Task Aktualizuj(Uzytkownik uzytkownik);
        Task<bool> SprawdzHaslo(int id, string haslo);
        Task<string> LoginAsync(LoginFormDTO loginFormDTO);
    }
}
