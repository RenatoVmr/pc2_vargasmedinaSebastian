using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using pc2_vargasmedinaRenatoSebastian.Models;

namespace pc2_vargasmedinaRenatoSebastian.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Inmueble> Inmuebles { get; set; }
        public DbSet<Visita> Visitas { get; set; }
        public DbSet<Reserva> Reservas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración para Inmueble
            modelBuilder.Entity<Inmueble>(entity =>
            {
                entity.HasIndex(e => e.Codigo).IsUnique();
                entity.Property(e => e.Precio).HasPrecision(18, 2);
                entity.Property(e => e.MetrosCuadrados).HasPrecision(18, 2);
            });

            // Configuración para Visita
            modelBuilder.Entity<Visita>(entity =>
            {
                entity.HasOne(v => v.Inmueble)
                    .WithMany(i => i.Visitas)
                    .HasForeignKey(v => v.InmuebleId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(v => v.Usuario)
                    .WithMany()
                    .HasForeignKey(v => v.UsuarioId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Validación: FechaInicio < FechaFin
                entity.HasCheckConstraint("CK_Visita_FechaInicio_FechaFin", "FechaInicio < FechaFin");
            });

            // Configuración para Reserva
            modelBuilder.Entity<Reserva>(entity =>
            {
                entity.HasOne(r => r.Inmueble)
                    .WithMany(i => i.Reservas)
                    .HasForeignKey(r => r.InmuebleId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(r => r.Usuario)
                    .WithMany()
                    .HasForeignKey(r => r.UsuarioId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Datos semilla
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Inmueble>().HasData(
                new Inmueble
                {
                    Id = 1,
                    Codigo = "DEPT001",
                    Titulo = "Moderno Departamento en Miraflores",
                    Imagen = "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=500",
                    Tipo = TipoInmueble.Departamento,
                    Ciudad = "Lima",
                    Direccion = "Av. Larco 1234, Miraflores",
                    Dormitorios = 2,
                    Banos = 2,
                    MetrosCuadrados = 85.5m,
                    Precio = 350000m,
                    Activo = true
                },
                new Inmueble
                {
                    Id = 2,
                    Codigo = "CASA001",
                    Titulo = "Casa Familiar en San Isidro",
                    Imagen = "https://images.unsplash.com/photo-1568605114967-8130f3a36994?w=500",
                    Tipo = TipoInmueble.Casa,
                    Ciudad = "Lima",
                    Direccion = "Jr. Los Rosales 567, San Isidro",
                    Dormitorios = 4,
                    Banos = 3,
                    MetrosCuadrados = 180.0m,
                    Precio = 750000m,
                    Activo = true
                },
                new Inmueble
                {
                    Id = 3,
                    Codigo = "OFIC001",
                    Titulo = "Oficina Ejecutiva en San Borja",
                    Imagen = "https://images.unsplash.com/photo-1497366216548-37526070297c?w=500",
                    Tipo = TipoInmueble.Oficina,
                    Ciudad = "Lima",
                    Direccion = "Av. Aviación 890, San Borja",
                    Dormitorios = 0,
                    Banos = 2,
                    MetrosCuadrados = 120.0m,
                    Precio = 280000m,
                    Activo = true
                },
                new Inmueble
                {
                    Id = 4,
                    Codigo = "LOCAL001",
                    Titulo = "Local Comercial en Surco",
                    Imagen = "https://images.unsplash.com/photo-1441986300917-64674bd600d8?w=500",
                    Tipo = TipoInmueble.Local,
                    Ciudad = "Lima",
                    Direccion = "Av. Benavides 2456, Surco",
                    Dormitorios = 0,
                    Banos = 1,
                    MetrosCuadrados = 95.0m,
                    Precio = 220000m,
                    Activo = true
                }
            );
        }
    }
}