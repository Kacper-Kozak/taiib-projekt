using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBLL
{
    public interface IZarzadzanieSprzetem
    {
        IEnumerable<Sprzet> PobierzPosortowaneSprzety();
        Sprzet PobierzSprzetPoId(int id);
        int PoliczSprzety();
        void Dodaj(Sprzet sprzet);
        void Usun(int id);
        void Aktualizuj(Sprzet sprzet);
    }
}
