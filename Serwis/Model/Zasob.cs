using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Zasob
    {
        public int ZasobId { get; set; }
        public string Nazwa { get; set; }
        public int Ilosc { get; set; }

        public ICollection<ZamowienieZasob> PowiazaneZamowienia { get; set; }
    }

}
