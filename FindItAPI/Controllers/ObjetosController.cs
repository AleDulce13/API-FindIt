using FindIt_Aplicacion.DTOs.Objetos;
using FindIt_Aplicacion.Interfaces;
using FindIt_Dominio.Constants;
using FindIt_Infraestructura.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FindItAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ObjetosController : ControllerBase
    {
        private readonly IObjetoService _service;
        private readonly FindItDbContext _context;
        private readonly IServiceProvider _serviceProvider;
        private readonly IWebHostEnvironment _env;

        public ObjetosController(
            IObjetoService service,
            FindItDbContext context,
            IServiceProvider serviceProvider,
            IWebHostEnvironment env)
        {
            _service = service;
            _context = context;
            _serviceProvider = serviceProvider;
            _env = env;
        }

        private bool EsAdminActual() =>
            User.IsInRole(Roles.AdministradorUniversidad) ||
            User.IsInRole(Roles.AdministradorSistema);

        /// <summary>
        /// Sube la foto del objeto a Cloudinary; si no hay credenciales reales configuradas en desarrollo,
        /// guarda la imagen en wwwroot/uploads/objetos para que la PWA funcione igual.
        /// </summary>
        private async Task<string?> GuardarFotoAsync(IFormFile? archivo)
        {
            if (archivo == null || archivo.Length == 0)
                return null;

            var extensionesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(extension))
            {
                extension = archivo.ContentType switch
                {
                    "image/png" => ".png",
                    "image/webp" => ".webp",
                    _ => ".jpg"
                };
            }

            if (!extensionesPermitidas.Contains(extension))
            {
                throw new ArgumentException("Formato de imagen no permitido. Usa JPG, JPEG, PNG o WEBP.");
            }

            if (archivo.Length > 10 * 1024 * 1024)
            {
                throw new ArgumentException("La imagen no puede superar los 10 MB.");
            }

            var nombreArchivo = $"{Guid.NewGuid()}{extension}";

            // 1. Intentar subir a Cloudinary
            try
            {
                var almacenamiento = _serviceProvider.GetService<IAlmacenamientoArchivos>();
                if (almacenamiento != null)
                {
                    using var stream = archivo.OpenReadStream();
                    return await almacenamiento.SubirImagenAsync(stream, nombreArchivo, "objetos");
                }
            }
            catch
            {
                // Si Cloudinary no tiene credenciales reales en desarrollo, respaldar en wwwroot
            }

            // 2. Respaldo en archivos estáticos locales (wwwroot/uploads/objetos)
            var webRoot = string.IsNullOrWhiteSpace(_env.WebRootPath)
                ? Path.Combine(_env.ContentRootPath, "wwwroot")
                : _env.WebRootPath;
            var carpeta = Path.Combine(webRoot, "uploads", "objetos");
            Directory.CreateDirectory(carpeta);

            var rutaFisica = Path.Combine(carpeta, nombreArchivo);
            await using (var fs = new FileStream(rutaFisica, FileMode.Create))
            {
                await archivo.CopyToAsync(fs);
            }

            return $"{Request.Scheme}://{Request.Host}/uploads/objetos/{nombreArchivo}";
        }

        // LISTAR OBJETOS (POR COMUNIDAD O TODOS)
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ObtenerTodos([FromQuery] int? comunidadId)
        {
            var esAdmin = User.Identity?.IsAuthenticated == true && EsAdminActual();
            var email = User.FindFirstValue(ClaimTypes.Email);
            var lista = await _service.ObtenerTodosAsync(comunidadId, esAdmin, email);
            return Ok(lista);
        }

        // OBTENER DETALLE POR ID
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var item = await _service.ObtenerPorIdAsync(id);
            if (item == null) return NotFound(new { mensaje = "Objeto no encontrado." });
            return Ok(item);
        }

        // CREAR REPORTE DE OBJETO (CON FOTO OPCIONAL EN MULTIPART/FORM-DATA)
        [HttpPost]
        [Authorize]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Crear([FromForm] CrearObjetoFormDto dto)
        {
            try
            {
                var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var email = User.FindFirstValue(ClaimTypes.Email);
                if (string.IsNullOrWhiteSpace(usuarioId) || string.IsNullOrWhiteSpace(email))
                {
                    return Unauthorized(new { mensaje = "No se pudo identificar al usuario." });
                }

                // Determinar comunidad: del token, del formulario o la primera comunidad activa
                int comunidadId = 0;
                var claimCom = User.FindFirstValue("ComunidadId");
                if (int.TryParse(claimCom, out int fromToken) && fromToken > 0)
                {
                    comunidadId = fromToken;
                }
                else if (dto.ComunidadId.HasValue && dto.ComunidadId.Value > 0)
                {
                    comunidadId = dto.ComunidadId.Value;
                }
                else
                {
                    comunidadId = await _context.Comunidades
                        .Where(c => c.Activa)
                        .Select(c => c.Id)
                        .FirstOrDefaultAsync();
                }

                if (comunidadId <= 0)
                {
                    return BadRequest(new { mensaje = "No existe una comunidad activa para asociar el reporte." });
                }

                var fotoUrl = await GuardarFotoAsync(dto.Foto);
                var creado = await _service.CrearAsync(dto, usuarioId, email, comunidadId, fotoUrl);

                return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // SOLICITAR RECUPERACIÓN
        [HttpPost("{id:int}/solicitar")]
        [Authorize]
        public async Task<IActionResult> Solicitar(int id)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrWhiteSpace(email))
                return Unauthorized(new { mensaje = "No se pudo identificar al usuario." });

            var actualizado = await _service.SolicitarRecuperacionAsync(id, email);
            if (actualizado == null) return NotFound(new { mensaje = "Objeto no encontrado." });
            return Ok(actualizado);
        }

        // CONTACTAR DE FORMA SEGURA AL AUTOR
        [HttpPost("{id:int}/contactar")]
        [Authorize]
        public async Task<IActionResult> Contactar(int id)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrWhiteSpace(email))
                return Unauthorized(new { mensaje = "No se pudo identificar al usuario." });

            var ok = await _service.ContactarAsync(id, email);
            if (!ok) return NotFound(new { mensaje = "Objeto no encontrado." });
            return Ok(new { mensaje = "Mensaje enviado de forma segura." });
        }

        // CONFIRMAR RECUPERACIÓN
        [HttpPatch("{id:int}/recuperar")]
        [Authorize]
        public async Task<IActionResult> ConfirmarRecuperacion(int id)
        {
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(usuarioId))
                return Unauthorized(new { mensaje = "No se pudo identificar al usuario." });

            try
            {
                var actualizado = await _service.ConfirmarRecuperacionAsync(id, usuarioId, EsAdminActual());
                if (actualizado == null) return NotFound(new { mensaje = "Objeto no encontrado." });
                return Ok(actualizado);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }

        // MARCAR PUBLICACIÓN PARA REVISIÓN
        [HttpPatch("{id:int}/revision")]
        [Authorize]
        public async Task<IActionResult> MarcarRevision(int id)
        {
            var actualizado = await _service.MarcarRevisionAsync(id);
            if (actualizado == null) return NotFound(new { mensaje = "Objeto no encontrado." });
            return Ok(actualizado);
        }

        // APROBAR PUBLICACIÓN EN REVISIÓN (ADMIN)
        [HttpPatch("{id:int}/aprobar")]
        [Authorize(Roles = Roles.AdministradorUniversidad + "," + Roles.AdministradorSistema)]
        public async Task<IActionResult> Aprobar(int id)
        {
            var actualizado = await _service.AprobarAsync(id);
            if (actualizado == null) return NotFound(new { mensaje = "Objeto no encontrado." });
            return Ok(actualizado);
        }

        // ELIMINAR PUBLICACIÓN
        [HttpDelete("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Eliminar(int id)
        {
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(usuarioId))
                return Unauthorized(new { mensaje = "No se pudo identificar al usuario." });

            try
            {
                var fotoUrl = await _service.EliminarAsync(id, usuarioId, EsAdminActual());
                if (!string.IsNullOrWhiteSpace(fotoUrl) && fotoUrl.Contains("cloudinary.com"))
                {
                    try
                    {
                        var almacenamiento = _serviceProvider.GetService<IAlmacenamientoArchivos>();
                        if (almacenamiento != null) await almacenamiento.EliminarImagenAsync(fotoUrl);
                    }
                    catch { /* no bloquear borrado si falla limpieza remota */ }
                }

                return Ok(new { mensaje = "Publicación eliminada correctamente." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensaje = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
    }
}
