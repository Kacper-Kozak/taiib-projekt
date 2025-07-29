using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDAL
{
    public interface IWiadomoscRepository : IDisposable
    {
        Task<IEnumerable<Wiadomosc>> PobierzWszystkie();
        Task<Wiadomosc?> PobierzPoId(int id);
        Task<IEnumerable<Wiadomosc>> PobierzPoNadawcy(int nadawcaId);
        Task<IEnumerable<Wiadomosc>> PobierzPoAdresacie(int adresatId);
        Task<IEnumerable<Wiadomosc>> PobierzPoZleceniu(int zlecenieId);
        Task Dodaj(Wiadomosc wiadomosc);
        Task Usun(int id);
        Task Aktualizuj(Wiadomosc wiadomosc);
        Task Zapisz();
    }
}