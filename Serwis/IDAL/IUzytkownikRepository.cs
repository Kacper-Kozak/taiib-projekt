using Model;

namespace IDAL
{
    public interface IUzytkownikRepository : IDisposable
    {
        IQueryable<Uzytkownik> PobierzUzytkownikow();
        Uzytkownik PobierzUzytkownikaPoId(int id);
        void DodajUzytkownika(Uzytkownik uzytkownik);
        void UsunUzytkownika(int id);
        void AktualizujUzytkownika(Uzytkownik uzytkownik);
        void Zapisz();
    }
}
