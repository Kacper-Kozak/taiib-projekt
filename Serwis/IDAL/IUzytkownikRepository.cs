using Model;

namespace IDAL
{
    public interface IUzytkownikRepository : IDisposable
    {

        IQueryable<Uzytkownik> GetUzytkownicy();
        Uzytkownik GetUzytkownikByID(int uzytkownikId);
        void InsertUzytkownik(Uzytkownik uzytkownik );
        void DeleteUzytkownik(int uzytkownikId);
        void UpdateUzytkownik(Uzytkownik uzytkownik);
        void Save();

    }
}
