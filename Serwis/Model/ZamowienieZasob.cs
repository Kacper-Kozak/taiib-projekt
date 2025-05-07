using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ZamowienieZasob
    {
        public int ZasobId { get; set; }
        public Zasob Zasob { get; set; }

        public int ZamowienieId { get; set; }
        public Zamowienie Zamowienie { get; set; }
        public int Ilosc {  get; set; }
    }
}
