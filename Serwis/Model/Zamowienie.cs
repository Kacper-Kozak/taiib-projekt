using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace Model
{
    public class Zamowienie
    {
        public int ZamowienieId { get; set; }
        public DateTime Data { get; set; }

        public ICollection<ZamowienieZasob> PowiazaneZasoby { get; set; }
    }

}
