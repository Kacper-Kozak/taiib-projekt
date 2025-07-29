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
        Task<IEnumerable<Zlecenie>> PobierzWszystkie();
        Task<Zlecenie?> PobierzPoId(int id);
        Task Dodaj(Zlecenie zlecenie);
        Task Usun(int id);
        Task Aktualizuj(Zlecenie zlecenie);
        Task Zapisz();
    }

}
