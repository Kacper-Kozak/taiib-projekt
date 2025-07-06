using System.ComponentModel.DataAnnotations;

namespace API.DTO
{
    public class ZasobDTO
    {
        [Required]
        [MaxLength(100)]
        public string Nazwa { get; set; }

        public int Ilosc { get; set; }
    }
}
