using Microsoft.EntityFrameworkCore;

namespace SitiketAPI.Models
{
    public class JadwalContext : DbContext
    {
        public JadwalContext(DbContextOptions<JadwalContext> options) : base(options)
        {

        }

        public DbSet<Jadwal> Jadwal { get; set; } = null;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Jadwal>().HasKey(f => f.id_jadwal);
        }
    }
}
