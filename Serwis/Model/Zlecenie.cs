using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Model
{
    public class Zlecenie
    {
        public int ZlecenieId { get; set; }

        [MaxLength(1000)]
        public string Opis { get; set; }

        [MaxLength(50)]
        public StatusZlecenia Status { get; set; }

        public int ZleceniodawcaId { get; set; }
        public int? WykonawcaId { get; set; }

        public Uzytkownik Zleceniodawca { get; set; }
        public Uzytkownik Wykonawca { get; set; }

        public ICollection<Sprzet> Sprzety { get; set; }
        public ICollection<Wiadomosc> Wiadomosci { get; set; }
    }
}
