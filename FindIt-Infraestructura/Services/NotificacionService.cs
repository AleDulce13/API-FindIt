using FindIt_Aplicacion.DTOs.Notificaciones;
using FindIt_Aplicacion.Interfaces;
using FindIt_Dominio.Entities;
using FindIt_Infraestructura.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FindIt_Infraestructura.Services
{
    public class NotificacionService : INotificacionService
    {
        private readonly FindItDbContext _context;

        public NotificacionService(FindItDbContext context)
        {
            _context = context;
        }

        private static NotificacionDto ToDto(Notificacion n) => new()
        {
            Id = n.Id,
            Titulo = n.Titulo,
            Mensaje = n.Mensaje,
            Tipo = n.Tipo,
            ObjetoId = n.ObjetoId,
            Leida = n.Leida,
            FechaCreacion = n.FechaCreacion
        };

        public async Task<List<NotificacionDto>> ObtenerPorUsuarioAsync(string usuarioEmail)
        {
            var email = usuarioEmail.Trim().ToLowerInvariant();
            var lista = await _context.Notificaciones
                .AsNoTracking()
                .Where(n => n.UsuarioEmail == email)
                .OrderByDescending(n => n.FechaCreacion)
                .ThenByDescending(n => n.Id)
                .Take(50)
                .ToListAsync();

            return lista.Select(ToDto).ToList();
        }

        public async Task<NotificacionDto> CrearAsync(
            string usuarioEmail,
            string titulo,
            string mensaje,
            string tipo = "sistema",
            int? objetoId = null)
        {
            var notif = new Notificacion
            {
                UsuarioEmail = usuarioEmail.Trim().ToLowerInvariant(),
                Titulo = titulo.Trim(),
                Mensaje = (mensaje ?? string.Empty).Trim(),
                Tipo = string.IsNullOrWhiteSpace(tipo) ? "sistema" : tipo.Trim(),
                ObjetoId = objetoId,
                Leida = false,
                FechaCreacion = DateTime.UtcNow
            };

            _context.Notificaciones.Add(notif);
            await _context.SaveChangesAsync();
            return ToDto(notif);
        }

        public async Task MarcarTodasLeidasAsync(string usuarioEmail)
        {
            var email = usuarioEmail.Trim().ToLowerInvariant();
            var pendientes = await _context.Notificaciones
                .Where(n => n.UsuarioEmail == email && !n.Leida)
                .ToListAsync();

            if (!pendientes.Any()) return;

            foreach (var n in pendientes)
            {
                n.Leida = true;
            }
            await _context.SaveChangesAsync();
        }

        public async Task<bool> MarcarLeidaAsync(int id, string usuarioEmail)
        {
            var email = usuarioEmail.Trim().ToLowerInvariant();
            var n = await _context.Notificaciones
                .FirstOrDefaultAsync(x => x.Id == id && x.UsuarioEmail == email);

            if (n == null) return false;
            if (!n.Leida)
            {
                n.Leida = true;
                await _context.SaveChangesAsync();
            }
            return true;
        }
    }
}
