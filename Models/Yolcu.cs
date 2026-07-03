namespace OtobusRezervasyon.Models
{
    public class Yolcu
    {
        public int ID { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string TC { get; set; }
        public string Telefon { get; set; }
        public string? Email { get; set; }
        public string? Sifre { get; set; }
    }
}
