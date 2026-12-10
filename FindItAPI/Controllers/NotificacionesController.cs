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

        [HttpGet]
        public async Task<IActionResult> ObtenerMias()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrWhiteSpace(email))
                return Unauthorized(new { mensaje = "No se pudo identificar al usuario." });

            var lista = await _service.ObtenerPorUsuarioAsync(email);
            return Ok(lista);
        }

        [HttpPatch("leer-todas")]
        public async Task<IActionResult> MarcarTodasLeidas()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrWhiteSpace(email))
                return Unauthorized(new { mensaje = "No se pudo identificar al usuario." });

            await _service.MarcarTodasLeidasAsync(email);
            return Ok(new { mensaje = "Notificaciones marcadas como leídas." });
        }

        [HttpPatch("{id:int}/leer")]
        public async Task<IActionResult> MarcarLeida(int id)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrWhiteSpace(email))
                return Unauthorized(new { mensaje = "No se pudo identificar al usuario." });

            var ok = await _service.MarcarLeidaAsync(id, email);
            if (!ok) return NotFound(new { mensaje = "Notificación no encontrada." });
            return Ok(new { mensaje = "Notificación marcada como leída." });
        }

        [HttpPost("prueba")]
        public async Task<IActionResult> EnviarPrueba()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrWhiteSpace(email))
                return Unauthorized(new { mensaje = "No se pudo identificar al usuario." });

            var creada = await _service.CrearAsync(
                email,
                "Notificaciones activas en Findit",
                "Recibirás avisos cuando haya coincidencias, solicitudes o mensajes sobre tus reportes.",
                "sistema"
            );
            return Ok(creada);
        }
    }
}
