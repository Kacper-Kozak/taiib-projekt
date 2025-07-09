namespace API.DTO
{
    public class WiadomoscDTO
    {
        public string Tresc { get; set; }
        public DateTime DataWyslania { get; set; }

        public int NadawcaId { get; set; }
        public int AdresatId { get; set; }
        public int ZlecenieId { get; set; }
    }
}
