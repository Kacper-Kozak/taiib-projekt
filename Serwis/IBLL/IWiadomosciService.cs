using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBLL
{
    public interface IWiadomosciService
    {
        Task<IEnumerable<Wiadomosc>> PobierzWszystkieWiadomosci();
        Task<IEnumerable<Wiadomosc>> PobierzWiadomosciPoNadawcy(int nadawcaId);
        Task<IEnumerable<Wiadomosc>> PobierzWiadomosciPoAdresacie(int adresatId);
        Task<IEnumerable<Wiadomosc>> PobierzWiadomosciPoZleceniu(int zlecenieId);
        Task<Wiadomosc?> PobierzWiadomoscPoId(int id);
        Task DodajWiadomosc(Wiadomosc wiadomosc);
        Task UsunWiadomosc(int id);
        Task AktualizujWiadomosc(Wiadomosc wiadomosc);
        Task WyslijWiadomosc(int nadawcaId, int adresatId, int zlecenieId, string tresc);
        Task<int> PoliczWiadomosci();
    }
}