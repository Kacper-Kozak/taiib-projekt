using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IBLL
{
    public interface IWiadomosciWSerwisie
    {
        IEnumerable<Wiadomosc> PobierzWszystkieWiadomosci();
        IEnumerable<Wiadomosc> PobierzWiadomosciPoNadawcy(int nadawcaId);
        IEnumerable<Wiadomosc> PobierzWiadomosciPoAdresacie(int adresatId);
        IEnumerable<Wiadomosc> PobierzWiadomosciPoZleceniu(int zlecenieId);
        Wiadomosc PobierzWiadomoscPoId(int id);
        void DodajWiadomosc(Wiadomosc wiadomosc);
        void UsunWiadomosc(int id);
        void AktualizujWiadomosc(Wiadomosc wiadomosc);
        void WyslijWiadomosc(int nadawcaId, int adresatId, int zlecenieId, string tresc);
        int PoliczWiadomosci();
    }
}