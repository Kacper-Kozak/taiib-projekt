using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBLL
{
    public interface IZarzadzanieZleceniami
    {
        IEnumerable<Zlecenie> PobierzWszystkiePosortowane();
        IEnumerable<Zlecenie> PobierzZleceniaWgStatusu(string status);
        IEnumerable<Zlecenie> PobierzZleceniaUzytkownika(int uzytkownikId, bool jakoZleceniodawca);
        int PoliczZlecenia();
    }
}