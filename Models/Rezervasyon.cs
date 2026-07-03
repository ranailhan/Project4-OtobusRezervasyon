using System;

namespace OtobusRezervasyon.Models
{
    public class Rezervasyon
    {
        public int ID { get; set; }
        public int YolcuID { get; set; }
        public int OtobusID { get; set; }
        public int SoforID { get; set; }
        public int KoltukNo { get; set; }
        public decimal Fiyat { get; set; }
        public DateTime Tarih { get; set; }
    }
}
