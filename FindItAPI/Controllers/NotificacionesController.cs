using FindIt_Aplicacion.DTOs.Notificaciones;
using FindIt_Aplicacion.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FindItAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificacionesController : ControllerBase
    {
        private readonly INotificacionService _service;

        public NotificacionesController(INotificacionService service)
        {
            _service = service;
        }

        private string ObtenerUsuarioId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedAccessException(
                    "No se pudo identificar al usuario.");
        }

        [HttpPost("registrar-dispositivo")]
        public async Task<IActionResult> RegistrarDispositivo(
            [FromBody] RegistrarDispositivoDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FcmInstallationId))
                return BadRequest(new { mensaje = "El identificador es obligatorio." });

            if (string.IsNullOrWhiteSpace(dto.Plataforma))
                return BadRequest(new { mensaje = "La plataforma es obligatoria." });

            await _service.RegistrarDispositivoAsync(dto, ObtenerUsuarioId());

            return Ok(new { mensaje = "Dispositivo registrado correctamente." });
        }

        [HttpGet("mis-dispositivos")]
        public async Task<IActionResult> ObtenerMisDispositivos()
        {
            var dispositivos = await _service.ObtenerMisDispositivosAsync(
                ObtenerUsuarioId());

            return Ok(dispositivos);
        }

        [HttpDelete("eliminar-dispositivo/{id}")]
        public async Task<IActionResult> EliminarDispositivo(int id)
        {
            try
            {
                await _service.EliminarDispositivoAsync(id, ObtenerUsuarioId());

                return Ok(new { mensaje = "Dispositivo desactivado correctamente." });
            }
            catch (Exception ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
        }
    }
}
