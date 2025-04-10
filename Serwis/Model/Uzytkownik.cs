using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class Uzytkownik
    {
        public int UzytkownikId {  get; set; }

        [MaxLength(100)]
        public string Nazwa { get; set; }

        public string Rola { get; set; }
    }
}
