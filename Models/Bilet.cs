using System.ComponentModel.DataAnnotations.Schema;

namespace BiletSatis.Models
{
    public class Bilet
    {
        public int Id { get; set; }
        public int KullaniciId { get; set; }
        public int EtkinlikId { get; set; }
        public int KoltukNo { get; set; }
        public DateTime AlisTarihi { get; set; } = DateTime.Now;
        public string BenzersizBarkod { get; set; }
        public bool SatildiMi { get; set; } = true;

        [ForeignKey("KullaniciId")]
        public Kullanici? Kullanici { get; set; }
        [ForeignKey("EtkinlikId")]
        public Etkinlik? Etkinlik { get; set; }
    }
}
