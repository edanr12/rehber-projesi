using Microsoft.EntityFrameworkCore;
using RehberApp.Models;

namespace RehberApp.Data;

public class RehberContext : DbContext
{
    public RehberContext(DbContextOptions<RehberContext> options) : base(options)
    {
    }

    public DbSet<Kisi> Kisiler { get; set; }
    public DbSet<Birim> Birimler { get; set; }
    public DbSet<Unvan> Unvanlar { get; set; }
    public DbSet<Kullanici> Kullanicilar { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Veritabanında boş olabilir (eski kayıtlar için), formda yine zorunlu kalır
        modelBuilder.Entity<Kisi>()
            .Property(k => k.BirimId)
            .IsRequired(false);

        modelBuilder.Entity<Kisi>()
            .Property(k => k.UnvanId)
            .IsRequired(false);

        // Birim veya ünvan silinince kişiler silinmesin
        modelBuilder.Entity<Kisi>()
            .HasOne(k => k.Birim)
            .WithMany(b => b.Kisiler)
            .HasForeignKey(k => k.BirimId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Kisi>()
            .HasOne(k => k.Unvan)
            .WithMany(u => u.Kisiler)
            .HasForeignKey(k => k.UnvanId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
