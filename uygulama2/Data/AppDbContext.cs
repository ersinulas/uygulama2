using Microsoft.EntityFrameworkCore;
using uygulama2.Models;

namespace uygulama2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Kullanicilar> Kullanicilar { get; set; }
        public DbSet<Ayarlar> Ayarlar { get; set; }
        public DbSet<Hizmetler> Hizmetler { get; set; }
    }
}
