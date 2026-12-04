using FindIt_Aplicacion.DTOs.ReportesUsuarios;
using FindIt_Aplicacion.Interfaces;
using FindIt_Dominio.Entities;
using FindIt_Infraestructura.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Infraestructura.Services
{
    public class ReporteUsuarioService : IReporteUsuarioService
    {
        private readonly FindItDbContext _context;

        public ReporteUsuarioService(FindItDbContext context)
        {
            _context = context;
        }

        public async Task CrearReporteAsync(
            string reportanteId,
            int comunidadId,
            CrearReporteUsuarioDto dto)
        {
            // BUSCAR AL ALUMNO QUE REALIZA EL REPORTE
            var reportante = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Id == reportanteId &&
                    u.ComunidadId == comunidadId &&
                    u.Activo);

            if (reportante == null)
                throw new InvalidOperationException(
                    "No perteneces a esta comunidad.");

            // EVITAR QUE UN ALUMNO SE REPORTE A SI MISMO
            if (reportanteId == dto.UsuarioReportadoId)
                throw new InvalidOperationException(
                    "No puedes reportarte a ti mismo.");

            // BUSCAR AL USUARIO REPORTADO
            var usuarioReportado = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Id == dto.UsuarioReportadoId &&
                    u.ComunidadId == comunidadId &&
                    u.Activo);

            if (usuarioReportado == null)
                throw new InvalidOperationException(
                    "El usuario reportado no pertenece a tu comunidad o no está activo.");

            // CREAR REPORTE
            var reporte = new ReporteUsuario
            {
                ComunidadId = comunidadId,
                ReportanteId = reportanteId,
                UsuarioReportadoId = dto.UsuarioReportadoId,
                Motivo = dto.Motivo.Trim(),
                Descripcion = dto.Descripcion.Trim(),
                FechaReporte = DateTime.UtcNow,
                Estado = "Pendiente"
            };

            _context.ReportesUsuarios.Add(reporte);

            await _context.SaveChangesAsync();
        }
    }
}

