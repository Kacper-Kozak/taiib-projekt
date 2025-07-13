using Model;
using System.ComponentModel.DataAnnotations;

namespace API.DTO
{
    public class ZleceniePostDTO
    {
        [Required]
        [MaxLength(1000)]
        public string Opis { get; set; }

        [Required]
        public StatusZlecenia Status { get; set; }
        public int ZleceniodawcaId { get; set; }
        public int? WykonawcaId { get; set; }
    }
}
