using Microsoft.EntityFrameworkCore;
using System.Data;

namespace FacturacionJR.Model
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cliente>()
                    .HasIndex(u => u.Nombre)
                    .IsUnique();

            modelBuilder.Entity<Cliente>()
                    .HasIndex(u => u.RFC)
                    .IsUnique();

            modelBuilder.Entity<Lectura>()
                    .HasIndex(u => new { u.ClienteId, u.Anio, u.Mes });

            foreach (var property in modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetProperties())
                .Where(p => p.ClrType == typeof(decimal)))
            {
                property.SetColumnType("decimal(18, 6)");
            }

            foreach (var property in modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetProperties())
                .Where(p => p.ClrType == typeof(DateTime) || p.ClrType == typeof(DateTime?)))
            {
                property.SetColumnType("datetime");
            }

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Cliente>? Cliente { get; set; }
        public DbSet<Producto>? Producto { get; set; }
        public DbSet<ProductoFactura>? ProductoFactura { get; set; }
        public DbSet<UsoInterno>? UsoInterno { get; set; }
        public DbSet<Factura>? Factura { get; set; }
        public DbSet<Lectura>? Lectura { get; set; }
        public DbSet<ClienteArrendamiento>? ClienteArrendamiento { get; set; }
    }
}