using System.ComponentModel.DataAnnotations;

namespace API.DTO
{
    public class SprzetDTO
    {
        [Required]
        [MaxLength(100)]
        public string Nazwa { get; set; }

        [MaxLength(100)]
        public string? Typ { get; set; }

        [MaxLength(100)]
        public string? NrSeryjny { get; set; }

        [Required]
        public int ZlecenieId { get; set; }
    }
}
