using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Healthy.Core.Concrete;
using Microsoft.EntityFrameworkCore;

namespace Healthy.Core.Contexts
{
    public class HealthyContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=HealthyDB1;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;", options => options.UseRelationalNulls(true));
            base.OnConfiguring(optionsBuilder);
        }

        public DbSet<Uye> Uye { get; set; }

        public DbSet<Kategori> Kategori { get; set; }

        public DbSet<Urun> Urun { get; set; }

        public DbSet<Uretici> Uretici { get; set; }

        public DbSet<Icerik> Icerik { get; set; }

        public DbSet<UrunIcerik> UrunIcerik { get; set; }

        public DbSet<RiskDurumu> RiskDurumu { get; set; }

        public DbSet<FavoriListe> FavoriListe { get; set; }

        public DbSet<KaraListe> KaraListe { get; set; }





        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UrunIcerik>()
            .HasKey(ui => ui.UrunIcerikId);

            modelBuilder.Entity<UrunIcerik>()
                .HasOne(ui => ui.Urun)
                .WithMany(u => u.UrunIcerik) 
                .HasForeignKey(ui => ui.UrunId);

            modelBuilder.Entity<UrunIcerik>()
             .HasOne(ui => ui.Icerik)
             .WithMany(i => i.UrunIcerikler) // **Burayı boş bırakma!**
             .HasForeignKey(ui => ui.IcerikId)
             .OnDelete(DeleteBehavior.Cascade);


        }



    }
}
