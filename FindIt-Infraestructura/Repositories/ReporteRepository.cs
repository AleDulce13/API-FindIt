using FindIt_Aplicacion.Interfaces;
using FindIt_Dominio.Entities;
using FindIt_Infraestructura.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Infraestructura.Repositories
{
    public class ReporteRepository : IReporteRepository
    {
        private readonly FindItDbContext _context;

        public ReporteRepository(FindItDbContext context)
        {
            _context = context;
        }

        // OBTENER UN REPORTE POR ID
        public async Task<Reporte?> ObtenerPorIdAsync(int id)
        {
            return await _context.Reportes
                .Include(r => r.Usuario)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        // OBTENER REPORTES DE UNA COMUNIDAD
        public async Task<List<Reporte>> ObtenerPorComunidadAsync(
            int comunidadId)
        {
            return await _context.Reportes
                .AsNoTracking()
                .Include(r => r.Usuario)
                .Where(r => r.ComunidadId == comunidadId)
                .OrderByDescending(r => r.FechaPublicacion)
                .ToListAsync();
        }

        // AGREGAR REPORTE
        public async Task AgregarAsync(Reporte reporte)
        {
            await _context.Reportes.AddAsync(reporte);
            await _context.SaveChangesAsync();
        }

        // ACTUALIZAR REPORTE
        public async Task ActualizarAsync(Reporte reporte)
        {
            _context.Reportes.Update(reporte);
            await _context.SaveChangesAsync();
        }

        // ELIMINAR REPORTE
        public async Task EliminarAsync(Reporte reporte)
        {
            _context.Reportes.Remove(reporte);
            await _context.SaveChangesAsync();
        }
    }
}
