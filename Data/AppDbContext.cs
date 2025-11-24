using Contabilidad.Models;
using ContabilidadLaPaz.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace ContabilidadLaPaz.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<FacturacionLP> FacturacionLP { get; set; }
        public DbSet<NominaLP> NominaLP { get; set; }
        public DbSet<PresupuestoLP> PresupuestoLP { get; set; }
        public object Database { get; internal set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuraciones adicionales
            modelBuilder.Entity<FacturacionLP>()
                .HasIndex(f => f.NumeroFactura)
                .IsUnique();

            modelBuilder.Entity<PresupuestoLP>()
                .HasIndex(p => new { p.DepartamentoId, p.Año, p.Mes })
                .IsUnique();
        }
    }
}