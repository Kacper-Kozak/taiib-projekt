    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Model
    {
        public class Uzytkownik
        {
            public int UzytkownikId { get; set; }

            [MaxLength(100)]
            public string Nazwa { get; set; }

            [MaxLength(100)]
            [JsonIgnore]
            public string Haslo { get; set; }

            [MaxLength(50)]
            public RolaUzytkownika Rola { get; set; }

            public ICollection<Zamowienie> Zamowienia { get; set; }

            [JsonIgnore]
            public ICollection<Zlecenie> ZleceniaZleceniodawcy { get; set; }
            [JsonIgnore]
            public ICollection<Zlecenie> ZleceniaWykonawcy { get; set; }
        }
    }
