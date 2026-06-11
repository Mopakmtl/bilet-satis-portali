using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BiletSatis.Models
{
    public class Etkinlik
    {
        public int Id { get; set; }
        [Required, StringLength(200)] public string Ad { get; set; }
        public DateTime Tarih { get; set; }
        public int SanatciId { get; set; }
        [StringLength(200)] public string Mekan { get; set; }
        public int ToplamKoltuk { get; set; }
        public int KalanKoltuk { get; set; }
        public decimal Fiyat { get; set; }
        public string Aciklama { get; set; }

        [ForeignKey("SanatciId")]
        public Sanatci? Sanatci { get; set; }
        public ICollection<Bilet> Biletler { get; set; } = new List<Bilet>();
    }
}
