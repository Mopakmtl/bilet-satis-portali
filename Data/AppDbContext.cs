using Microsoft.EntityFrameworkCore;
using BiletSatis.Models;

namespace BiletSatis.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Sanatci> Sanatcilar { get; set; }
        public DbSet<Etkinlik> Etkinlikler { get; set; }
        public DbSet<Bilet> Biletler { get; set; }
    }
}
