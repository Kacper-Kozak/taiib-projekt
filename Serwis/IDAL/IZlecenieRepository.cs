using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDAL
{
    public interface IZlecenieRepository : IDisposable
    {
        IQueryable<Zlecenie> PobierzWszystkie();
        Zlecenie PobierzPoId(int id);
        void Dodaj(Zlecenie zlecenie);
        void Usun(int id);
        void Aktualizuj(Zlecenie zlecenie);
        void Zapisz();
    }

}
