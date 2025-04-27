using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDAL
{
    public interface IZamowienieRepository: IDisposable
    {
        IQueryable<Zamowienie> PobierzWszystkie();
        Zamowienie PobierzPoId(int id);
        void Dodaj(Zamowienie zamowienie);
        void Usun(int id);
        void Aktualizuj(Zamowienie zamowienie);
        void Zapisz();
    }
}
