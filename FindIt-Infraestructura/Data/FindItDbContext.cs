using FindIt_Dominio.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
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

        public DbSet<Objeto> Objetos { get; set; }

        public DbSet<Notificacion> Notificaciones { get; set; }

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

            // RELACIÓN DE OBJETOS PERDIDOS/ENCONTRADOS CON COMUNIDAD Y AUTOR
            builder.Entity<Objeto>()
                .HasOne(o => o.Comunidad)
                .WithMany()
                .HasForeignKey(o => o.ComunidadId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Objeto>()
                .HasOne(o => o.Autor)
                .WithMany()
                .HasForeignKey(o => o.AutorId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Notificacion>()
                .HasIndex(n => n.UsuarioEmail);


        }
    }
}
