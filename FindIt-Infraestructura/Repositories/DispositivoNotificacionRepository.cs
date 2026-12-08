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
    public class DispositivoNotificacionRepository
        : IDispositivoNotificacionRepository
    {
        private readonly FindItDbContext _context;

        public DispositivoNotificacionRepository(FindItDbContext context)
        {
            _context = context;
        }

        public async Task<DispositivoNotificacion?> ObtenerPorIdAsync(int id)
        {
            return await _context.DispositivosNotificacion
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<List<DispositivoNotificacion>> ObtenerPorUsuarioAsync(
            string usuarioId)
        {
            return await _context.DispositivosNotificacion
                .Where(d => d.UsuarioId == usuarioId && d.Activo)
                .ToListAsync();
        }

        public async Task<DispositivoNotificacion?> ObtenerPorIdentificadorAsync(
            string identificador)
        {
            return await _context.DispositivosNotificacion
                .FirstOrDefaultAsync(d =>
                    d.FcmInstallationId == identificador);
        }

        public async Task AgregarAsync(DispositivoNotificacion dispositivo)
        {
            await _context.DispositivosNotificacion.AddAsync(dispositivo);
            await _context.SaveChangesAsync();
        }

        public async Task ActualizarAsync(DispositivoNotificacion dispositivo)
        {
            _context.DispositivosNotificacion.Update(dispositivo);
            await _context.SaveChangesAsync();
        }
    }
}