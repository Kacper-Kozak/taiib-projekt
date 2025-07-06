using Model;
using System.ComponentModel.DataAnnotations;

namespace API.DTO
{
    public class UzytkownikDto
    {
        [Required]
        [MaxLength(100)]
        public string Nazwa { get; set; }

        [MaxLength(100)]
        public string? Haslo { get; set; }  

        [Required]
        public RolaUzytkownika Rola { get; set; }
    }

}
