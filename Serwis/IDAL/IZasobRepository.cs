using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDAL
{
    public interface IZasobRepository : IDisposable
    {
        IQueryable<Zasob> PobierzWszystkie();
        Zasob PobierzPoId(int id);
        void Dodaj(Zasob zasob);
        void Usun(int id);
        void Aktualizuj(Zasob zasob);
        void Zapisz();
    }
}
