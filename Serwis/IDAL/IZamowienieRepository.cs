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
        Task<IEnumerable<Zamowienie>> PobierzWszystkie();
        Task<Zamowienie?> PobierzPoId(int id);
        Task Dodaj(Zamowienie zamowienie);
        Task Usun(int id);
        Task Aktualizuj(Zamowienie zamowienie);
        Task Zapisz();
    }
}
