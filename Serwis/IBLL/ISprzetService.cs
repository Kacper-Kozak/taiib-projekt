using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBLL
{
    public interface ISprzetService
    {
        Task<IEnumerable<Sprzet>> PobierzPosortowaneSprzety();
        Task<Sprzet?> PobierzSprzetPoId(int id);
        Task<int> PoliczSprzety();
        Task Dodaj(Sprzet sprzet);
        Task Usun(int id);
        Task Aktualizuj(Sprzet sprzet);
    }
}
