using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Wiadomosc
    {
        public int WiadomoscId { get; set; }

        public string Tresc { get; set; }
        public DateTime DataWyslania { get; set; }

        public int NadawcaId { get; set; }
        public int AdresatId { get; set; }
        public int ZlecenieId { get; set; }

        public Uzytkownik Nadawca { get; set; }
        public Uzytkownik Adresat { get; set; }
        public Zlecenie Zlecenie { get; set; }
    }
}
