///Este es el corazón de Entity Framework — conecta con SQL Server.
using Microsoft.EntityFrameworkCore;
using Snack._2.src.Snack.Domain.Entities;

namespace Snack._2.src.Snack.Infrastructure.Persistence
{
    // Contexto de base de datos - conecta Entity Framework con SQL Server
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Tablas de la base de datos
        public DbSet<Product> Products { get; set; }
        public DbSet<SaltyProduct> SaltyProducts { get; set; }
        public DbSet<SweetProduct> SweetProducts { get; set; }
        public DbSet<LiquidProduct> LiquidProducts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuración de herencia - una tabla por tipo (TPT)
            modelBuilder.Entity<Product>().ToTable("Products");
            modelBuilder.Entity<SaltyProduct>().ToTable("SaltyProducts");
            modelBuilder.Entity<SweetProduct>().ToTable("SweetProducts");
            modelBuilder.Entity<LiquidProduct>().ToTable("LiquidProducts");

            // Configuración de la entidad base
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Price).HasColumnType("decimal(10,2)");
                entity.Property(p => p.Description).HasMaxLength(500);
            });
        }
    }
}