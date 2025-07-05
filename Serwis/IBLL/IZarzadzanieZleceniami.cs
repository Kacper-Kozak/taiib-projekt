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
        IEnumerable<Zlecenie> PobierzPosortowaneZlecenia();
        IEnumerable<Zlecenie> PobierzZleceniaWgStatusu(StatusZlecenia status);
        IEnumerable<Zlecenie> PobierzZleceniaUzytkownika(int uzytkownikId, bool jakoZleceniodawca);
        Zlecenie PobierzZleceniePoId(int id);
        int PoliczZlecenia();
        void Dodaj(Zlecenie zlecenie);
        void Usun(int id);
        void Aktualizuj(Zlecenie zlecenie);
    }
}