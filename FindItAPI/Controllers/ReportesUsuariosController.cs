using FindIt_Aplicacion.DTOs.ReportesUsuarios;
using FindIt_Aplicacion.Interfaces;
using FindIt_Dominio.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FindItAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = Roles.Alumno)]
    public class ReportesUsuariosController : ControllerBase
    {
        private readonly IReporteUsuarioService _service;

        public ReportesUsuariosController(
            IReporteUsuarioService service)
        {
            _service = service;
        }

        // REGISTRAR REPORTE DE UN ALUMNO
        [HttpPost]
        public async Task<IActionResult> CrearReporte(
            [FromBody] CrearReporteUsuarioDto dto)
        {
            // OBTENER ID DEL ALUMNO AUTENTICADO
            var reportanteId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            // OBTENER COMUNIDAD DEL TOKEN
            var comunidadClaim = User.FindFirstValue("ComunidadId");

            if (string.IsNullOrEmpty(reportanteId) ||
                !int.TryParse(comunidadClaim, out int comunidadId))
            {
                return Unauthorized(new
                {
                    mensaje = "No fue posible identificar al usuario o su comunidad."
                });
            }

            try
            {
                await _service.CrearReporteAsync(
                    reportanteId,
                    comunidadId,
                    dto);

                return Ok(new
                {
                    mensaje = "El reporte se registró correctamente."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
        }
    }
}

