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
        Task<IEnumerable<Sprzet>> PobierzWszystkie();
        Task<Sprzet?> PobierzPoId(int id);
        Task<Sprzet?> PobierzPoNrSeryjnym(string nrSer);
        Task Dodaj(Sprzet sprzet);
        Task Usun(int id);
        Task Aktualizuj(Sprzet sprzet);
        Task Zapisz();
    }
}
