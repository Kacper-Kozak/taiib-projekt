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
        Task<IEnumerable<Zasob>> PobierzWszystkie();
        Task<Zasob?> PobierzPoId(int id);
        Task Dodaj(Zasob zasob);
        Task Usun(int id);
        Task Aktualizuj(Zasob zasob);
        Task Zapisz();
    }
}
