using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDAL
{
    public interface ISprzetRepository : IDisposable
    {
        IQueryable<Sprzet> PobierzWszystkie();
        Sprzet PobierzPoId(int id);
        Sprzet PobierzPoNrSeryjnym(string nrSer);
        void Dodaj(Sprzet sprzet);
        void Usun(int id);
        void Aktualizuj(Sprzet sprzet);
        void Zapisz();
    }
}
