using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDAL
{
    public interface IWiadomoscRepository: IDisposable
    {
        IQueryable<Wiadomosc> PobierzWszystkie();
        Wiadomosc PobierzPoId(int id);
        Wiadomosc PobierzPoNadawcy(int NadawcaId);
        Wiadomosc PobierzPoAdresacie(int AdresatID);
        Wiadomosc PobierzPoZleceniu(int ZlecenieId);
        void Dodaj(Wiadomosc zamowienie);
        void Usun(int id);
        void Aktualizuj(Wiadomosc zamowienie);
        void Zapisz();
    }
}
