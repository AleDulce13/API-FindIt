using FindIt_Dominio.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Infraestructura.Data
{
    public class FindItDbContext : IdentityDbContext<Usuario>
    {
        public FindItDbContext(
            DbContextOptions<FindItDbContext> options)
            : base(options)
        {
        }
        public DbSet<Comunidad> Comunidades { get; set; }

        public DbSet<ReporteUsuario> ReportesUsuarios { get; set; }

        public DbSet<Reporte> Reportes { get; set; }

        public DbSet<DispositivoNotificacion> DispositivosNotificacion { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // RELACION ENTRE REPORTE Y COMUNIDAD
            builder.Entity<ReporteUsuario>()
                .HasOne(r => r.Comunidad)
                .WithMany()
                .HasForeignKey(r => r.ComunidadId)
                .OnDelete(DeleteBehavior.Restrict);

            // RELACION CON EL ALUMNO QUE REALIZA EL REPORTE
            builder.Entity<ReporteUsuario>()
                .HasOne(r => r.Reportante)
                .WithMany()
                .HasForeignKey(r => r.ReportanteId)
                .OnDelete(DeleteBehavior.Restrict);

            // RELACION CON EL ALUMNO REPORTADO
            builder.Entity<ReporteUsuario>()
                .HasOne(r => r.UsuarioReportado)
                .WithMany()
                .HasForeignKey(r => r.UsuarioReportadoId)
                .OnDelete(DeleteBehavior.Restrict);

            // RELACIÓN ENTRE COMUNIDAD Y USUARIOS
            builder.Entity<Comunidad>()
                .HasMany(c => c.Miembros)
                .WithOne()
                .HasForeignKey(u => u.ComunidadId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.Entity<Usuario>()
                .HasOne(u => u.Comunidad)
                .WithMany(c => c.Miembros)
                .HasForeignKey(u => u.ComunidadId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Comunidad>()
                .HasOne(c => c.AdministradorCreador)
                .WithMany(u => u.ComunidadesCreadas)
                .HasForeignKey(c => c.AdministradorCreadorId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Reporte>()
                .HasOne(r => r.Usuario)
                .WithMany()
                .HasForeignKey(r => r.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Reporte>()
                .HasOne(r => r.Comunidad)
                .WithMany()
                .HasForeignKey(r => r.ComunidadId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.Entity<DispositivoNotificacion>(entity =>
            {
                entity.HasKey(d => d.Id);

                entity.Property(d => d.UsuarioId)
                    .IsRequired();

                entity.Property(d => d.FcmInstallationId)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(d => d.Plataforma)
                    .IsRequired()
                    .HasMaxLength(30);

                entity.Property(d => d.FechaRegistro)
                    .IsRequired();

                entity.Property(d => d.Activo)
                    .IsRequired();

                entity.HasOne(d => d.Usuario)
                    .WithMany()
                    .HasForeignKey(d => d.UsuarioId)
                    .OnDelete(DeleteBehavior.Cascade);

                // EVITA REGISTRAR DOS VECES LA MISMA INSTALACION
                entity.HasIndex(d => d.FcmInstallationId)
                    .IsUnique();
            });

        }
    }
}
