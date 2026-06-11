using System.ComponentModel.DataAnnotations;

namespace BiletSatis.Models
{
    public class Sanatci
    {
        public int Id { get; set; }
        [Required, StringLength(100)] public string Ad { get; set; }
        [StringLength(50)] public string Brans { get; set; }
        public string ResimUrl { get; set; }
        public ICollection<Etkinlik> Etkinlikler { get; set; } = new List<Etkinlik>();
    }
}
