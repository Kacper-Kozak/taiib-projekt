using Model;

namespace IDAL
{
    public interface IUzytkownikRepository : IDisposable
    {
        IQueryable<Uzytkownik> PobierzWszystkich();
        Uzytkownik PobierzPoId(int id);
        void Dodaj(Uzytkownik uzytkownik);
        void Usun(int id);
        void Aktualizuj(Uzytkownik uzytkownik);
        void Zapisz();
    }
}
