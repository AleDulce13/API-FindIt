using FindIt_Aplicacion.DTOs.Reportes;
using FindIt_Aplicacion.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FindItAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReportesController : ControllerBase
    {
        private readonly IReporteService _service;

        public ReportesController(IReporteService service)
        {
            _service = service;
        }

        // OBTENER ID DEL USUARIO AUTENTICADO
        private string ObtenerUsuarioId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub")
                ?? string.Empty;
        }

        // OBTENER COMUNIDAD DEL USUARIO AUTENTICADO
        private bool IntentarObtenerComunidadId(out int comunidadId)
        {
            var valor =
                User.FindFirstValue("ComunidadId")
                ?? User.FindFirstValue("comunidadId");

            return int.TryParse(valor, out comunidadId);
        }

        // VALIDAR FOTOGRAFÍA
        private bool ValidarImagen(IFormFile? imagen)
        {
            if (imagen == null)
                return true;

            if (imagen.Length <= 0 || imagen.Length > 5 * 1024 * 1024)
                return false;

            var extensionesPermitidas = new[]
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };

            var extension = Path.GetExtension(imagen.FileName)
                .ToLowerInvariant();

            var tiposPermitidos = new[]
            {
                "image/jpeg",
                "image/png",
                "image/webp"
            };

            return extensionesPermitidas.Contains(extension)
                && tiposPermitidos.Contains(imagen.ContentType.ToLowerInvariant());
        }

        // 1. CREAR REPORTE
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Crear(
            [FromForm] CrearReporteDto dto)
        {
            var usuarioId = ObtenerUsuarioId();

            if (string.IsNullOrWhiteSpace(usuarioId))
                return Unauthorized(new
                {
                    mensaje = "No se pudo identificar al usuario."
                });

            if (!IntentarObtenerComunidadId(out int comunidadId))
                return Unauthorized(new
                {
                    mensaje = "El usuario no tiene una comunidad válida en su token."
                });

            if (!ValidarImagen(dto.Imagen))
                return BadRequest(new
                {
                    mensaje = "La imagen debe ser JPG, JPEG, PNG o WEBP y pesar máximo 5 MB."
                });

            var reporte = await _service.CrearAsync(
                dto,
                usuarioId,
                comunidadId
            );

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = reporte.Id },
                reporte
            );
        }

        // 2. OBTENER REPORTES DE MI COMUNIDAD
        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            if (!IntentarObtenerComunidadId(out int comunidadId))
                return Unauthorized(new
                {
                    mensaje = "No se pudo identificar la comunidad."
                });

            var reportes =
                await _service.ObtenerPorComunidadAsync(comunidadId);

            return Ok(reportes);
        }

        // 3. OBTENER REPORTE POR ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            if (id <= 0)
                return BadRequest(new
                {
                    mensaje = "El ID del reporte no es válido."
                });

            if (!IntentarObtenerComunidadId(out int comunidadId))
                return Unauthorized(new
                {
                    mensaje = "No se pudo identificar la comunidad."
                });

            var reporte = await _service.ObtenerPorIdAsync(id);

            if (reporte == null || reporte.ComunidadId != comunidadId)
                return NotFound(new
                {
                    mensaje = "No se encontró el reporte en tu comunidad."
                });

            return Ok(reporte);
        }

        // 4. ACTUALIZAR REPORTE
        [HttpPut("{id:int}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Actualizar(
            int id,
            [FromForm] ActualizarReporteDto dto)
        {
            var usuarioId = ObtenerUsuarioId();

            if (string.IsNullOrWhiteSpace(usuarioId))
                return Unauthorized();

            if (!ValidarImagen(dto.Imagen))
                return BadRequest(new
                {
                    mensaje = "La imagen debe ser JPG, JPEG, PNG o WEBP y pesar máximo 5 MB."
                });

            var actualizado = await _service.ActualizarAsync(
                id,
                dto,
                usuarioId
            );

            if (!actualizado)
                return NotFound(new
                {
                    mensaje = "No se encontró el reporte o no tienes permiso para modificarlo."
                });

            return Ok(new
            {
                mensaje = "Reporte actualizado correctamente."
            });
        }

        // 5. ELIMINAR REPORTE
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var usuarioId = ObtenerUsuarioId();

            if (string.IsNullOrWhiteSpace(usuarioId))
                return Unauthorized();

            var eliminado = await _service.EliminarAsync(
                id,
                usuarioId
            );

            if (!eliminado)
                return NotFound(new
                {
                    mensaje = "No se encontró el reporte o no tienes permiso para eliminarlo."
                });

            return Ok(new
            {
                mensaje = "Reporte eliminado correctamente."
            });
        }

        // 6. CAMBIAR ESTADO
        [HttpPatch("{id:int}/estado")]
        public async Task<IActionResult> CambiarEstado(
            int id,
            [FromBody] CambiarEstadoReporteDto dto)
        {
            var usuarioId = ObtenerUsuarioId();

            if (string.IsNullOrWhiteSpace(usuarioId))
                return Unauthorized();

            var actualizado = await _service.CambiarEstadoAsync(
                id,
                dto,
                usuarioId
            );

            if (!actualizado)
                return BadRequest(new
                {
                    mensaje = "No se pudo cambiar el estado del reporte."
                });

            return Ok(new
            {
                mensaje = "Estado actualizado correctamente."
            });
        }
    }
}