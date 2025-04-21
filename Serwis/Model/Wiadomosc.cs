using System;
using System.Collections.Generic;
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
    }
}
