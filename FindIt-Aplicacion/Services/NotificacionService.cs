using FindIt_Aplicacion.DTOs.Notificaciones;
using FindIt_Aplicacion.Interfaces;
using FindIt_Dominio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Aplicacion.Services
{
    public class NotificacionService : INotificacionService
    {
        private readonly IDispositivoNotificacionRepository _repository;

        public NotificacionService(
            IDispositivoNotificacionRepository repository)
        {
            _repository = repository;
        }

        public async Task RegistrarDispositivoAsync(
            RegistrarDispositivoDto dto,
            string usuarioId)
        {
            var existente = await _repository.ObtenerPorIdentificadorAsync(
                dto.FcmInstallationId);

            if (existente != null)
            {
                existente.UsuarioId = usuarioId;
                existente.Plataforma = dto.Plataforma;
                existente.Activo = true;

                await _repository.ActualizarAsync(existente);
                return;
            }

            var dispositivo = new DispositivoNotificacion
            {
                UsuarioId = usuarioId,
                FcmInstallationId = dto.FcmInstallationId,
                Plataforma = dto.Plataforma,
                FechaRegistro = DateTime.UtcNow,
                Activo = true
            };

            await _repository.AgregarAsync(dispositivo);
        }

        public async Task<List<DispositivoNotificacionDto>>
            ObtenerMisDispositivosAsync(string usuarioId)
        {
            var dispositivos = await _repository.ObtenerPorUsuarioAsync(usuarioId);

            return dispositivos.Select(d => new DispositivoNotificacionDto
            {
                Id = d.Id,
                Plataforma = d.Plataforma,
                FechaRegistro = d.FechaRegistro,
                Activo = d.Activo
            }).ToList();
        }

        public async Task EliminarDispositivoAsync(int id, string usuarioId)
        {
            var dispositivo = await _repository.ObtenerPorIdAsync(id);

            if (dispositivo == null || dispositivo.UsuarioId != usuarioId)
                throw new Exception("Dispositivo no encontrado.");

            dispositivo.Activo = false;

            await _repository.ActualizarAsync(dispositivo);
        }
    }
}
