using DAL.DTOs;
using Model;

namespace IBLL
{
    public interface IUzytkownicyWSerwisie
    {
        Task<int> PoliczUzytkownikow();
        Task<IEnumerable<Uzytkownik>> PobierzPosortowanychUzytkownikow();
        Task<IEnumerable<Uzytkownik>> PobierzWszystkich();
        Task<Uzytkownik?> PobierzPoId(int id);
        void Dodaj(Uzytkownik uzytkownik);
        void Usun(int id);
        void Aktualizuj(Uzytkownik uzytkownik);
        Task<bool> SprawdzHaslo(int id, string haslo);
        Task<string> LoginAsync(LoginFormDTO loginFormDTO);
    }
}
