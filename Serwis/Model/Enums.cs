using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{

    public enum StatusZlecenia
    {
        Nowe = 1,
        WTrakcie = 2,
        Zakonczone = 3,
        Anulowane = 4
    }

    public enum RolaUzytkownika
    {
        Klient = 1,
        Pracownik = 2
    }
}
