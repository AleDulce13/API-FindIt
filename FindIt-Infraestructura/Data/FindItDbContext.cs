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
        }
    }
}
