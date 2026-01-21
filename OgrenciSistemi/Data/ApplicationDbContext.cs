using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OgrenciSistemi.Models;

namespace OgrenciSistemi.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Ders> Dersler { get; set; }
        public DbSet<CalismaPlani> CalismaPlanlari { get; set; }
        public DbSet<CalismaSuresi> CalismaSureleri { get; set; }
        public DbSet<KocOgrenci> KocOgrenciler { get; set; }
        public DbSet<OgrenciTestKaydi> OgrenciTestKayitlari { get; set; }
        public DbSet<OgretmenOgrenci> OgretmenOgrenciler { get; set; }
        public DbSet<OgrenciAnaliz> OgrenciAnalizler { get; set; }
        public DbSet<PendingUser> PendingUsers { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Duello> Duellolar { get; set; }
        public DbSet<DuelloKatilim> DuelloKatilimlar { get; set; }




        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Message>()
        .HasOne(m => m.Sender)
        .WithMany()
        .HasForeignKey(m => m.SenderId)
        .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Message>()
                .HasOne(m => m.Receiver)
                .WithMany()
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<DuelloKatilim>()
       .HasOne(x => x.Duello)
       .WithMany()
       .HasForeignKey(x => x.DuelloId)
       .OnDelete(DeleteBehavior.Restrict);

            // KOÇ-ÖĞRENCİ İLİŞKİSİ
            builder.Entity<ApplicationUser>()
                .HasOne(x => x.Coach)
                .WithMany()
                .HasForeignKey(x => x.CoachId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
