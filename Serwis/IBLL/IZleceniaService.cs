using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBLL
{
    public interface IZleceniaService
    {
        Task<IEnumerable<Zlecenie>> PobierzPosortowaneZlecenia();
        Task<IEnumerable<Zlecenie>> PobierzZleceniaWgStatusu(StatusZlecenia status);
        Task<IEnumerable<Zlecenie>> PobierzZleceniaUzytkownika(int uzytkownikId, bool jakoZleceniodawca);
        Task<Zlecenie?> PobierzZleceniePoId(int id);
        Task<int> PoliczZlecenia();
        Task Dodaj(Zlecenie zlecenie);
        Task Usun(int id);
        Task Aktualizuj(Zlecenie zlecenie);
    }
}