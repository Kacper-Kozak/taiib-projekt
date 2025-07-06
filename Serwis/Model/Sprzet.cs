using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Model
{
    public class Sprzet
    {
        public int SprzetId { get; set; }

        public string Nazwa { get; set; }
        public string Typ { get; set; }
        public string NrSeryjny { get; set; }

        public int ZlecenieId { get; set; }

        [JsonIgnore]
        public Zlecenie Zlecenie { get; set; }
    }
}
