using System.ComponentModel.DataAnnotations;

namespace BiletSatis.Models
{
    public class Kullanici
    {
        public int Id { get; set; }
        [Required, StringLength(100)] public string AdSoyad { get; set; }
        [Required, StringLength(100)] public string Email { get; set; }
        [Required, StringLength(100)] public string Sifre { get; set; }
        public decimal Bakiye { get; set; } = 0;
    }
}
