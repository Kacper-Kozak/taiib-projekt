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
        IQueryable<Wiadomosc> PobierzWszystkie();
        Wiadomosc PobierzPoId(int id);
        IQueryable<Wiadomosc> PobierzWiadomosciPoNadawcy(int nadawcaId);
        IQueryable<Wiadomosc> PobierzWiadomosciPoAdresacie(int adresatId);
        IQueryable<Wiadomosc> PobierzWiadomosciPoZleceniu(int zlecenieId);
        void Dodaj(Wiadomosc wiadomosc);
        void Usun(int id);
        void Aktualizuj(Wiadomosc wiadomosc);
        void Zapisz();
    }
}