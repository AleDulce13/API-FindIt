using FindIt_Aplicacion.DTOs;
using FindIt_Aplicacion.Interfaces;
using FindIt_Aplicacion.Services;
using FindIt_Dominio.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace FindItAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComunidadesController : ControllerBase
    {
        private readonly IComunidadService _service;
        private readonly IAlmacenamientoArchivos _almacenamiento;

        public ComunidadesController(
            IComunidadService service,
            IAlmacenamientoArchivos almacenamiento)
        {
            _service = service;
            _almacenamiento = almacenamiento;
        }

        // SUBIR IMAGEN A CLOUDINARY
        private async Task<string?> SubirImagenAsync(
            IFormFile? archivo,
            string carpeta)
        {
            if (archivo == null || archivo.Length == 0)
                return null;

            var extensionesPermitidas = new[]
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };

            var extension = Path.GetExtension(archivo.FileName)
                .ToLowerInvariant();

            if (!extensionesPermitidas.Contains(extension))
            {
                throw new ArgumentException(
                    "Formato de imagen no permitido. " +
                    "Utiliza JPG, JPEG, PNG o WEBP."
                );
            }

            if (archivo.Length > 5 * 1024 * 1024)
            {
                throw new ArgumentException(
                    "La imagen no puede superar los 5 MB."
                );
            }

            var nombreArchivo = $"{Guid.NewGuid()}{extension}";

            using var stream = archivo.OpenReadStream();

            var url = await _almacenamiento.SubirImagenAsync(
                stream,
                nombreArchivo,
                carpeta
            );

            return url;
        }

        // OBTENER TODAS
        [HttpGet]
        public async Task<IActionResult> ObtenerTodas()
        {
            var comunidades = await _service.ObtenerTodasAsync();

            return Ok(comunidades);
        }

        // OBTENER POR ID
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var comunidad = await _service.ObtenerPorIdAsync(id);

            if (comunidad == null)
                return NotFound("Comunidad no encontrada.");

            return Ok(comunidad);
        }

        // CREAR COMUNIDAD
        [Authorize(Roles = "AdministradorUniversidad")]
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Crear(
            [FromForm] CrearComunidadFormDto dto)
        {
            try
            {
                // 1. Obtener el ID del administrador autenticado
                var administradorId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier
                );

                if (string.IsNullOrWhiteSpace(administradorId))
                {
                    return Unauthorized(new
                    {
                        mensaje = "No se pudo identificar al administrador."
                    });
                }

                // 2. Subir logo a Cloudinary
                var logo = await SubirImagenAsync(
                    dto.Logo,
                    "logos"
                );

                // 3. Subir imagen de portada a Cloudinary
                var imagen = await SubirImagenAsync(
                    dto.Imagen,
                    "imagenes"
                );

                // 4. Crear DTO para la capa de aplicación
                var nuevaComunidad = new CrearComunidadDto
                {
                    Nombre = dto.Nombre,
                    Institucion = dto.Institucion,
                    DominioCorreo = dto.DominioCorreo,
                    Ubicacion = dto.Ubicacion,
                    Latitud = dto.Latitud,
                    Longitud = dto.Longitud,
                    Descripcion = dto.Descripcion,
                    Logo = logo,
                    Imagen = imagen
                };

                // 5. Guardar comunidad junto con el administrador creador
                var creada = await _service.CrearAsync(
                    nuevaComunidad,
                    administradorId
                );

                return CreatedAtAction(
                    nameof(ObtenerPorId),
                    new { id = creada.Id },
                    creada
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
        }

        // ACTUALIZAR COMUNIDAD
        [Authorize(Roles = "AdministradorUniversidad")]
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Actualizar(
            int id,
            [FromForm] ActualizarComunidadFormDto dto)
        {
            try
            {
                // 1. Buscar la comunidad actual
                var comunidadActual = await _service.ObtenerPorIdAsync(id);

                if (comunidadActual == null)
                {
                    return NotFound(new
                    {
                        mensaje = "Comunidad no encontrada."
                    });
                }

                // 2. Subir imágenes nuevas, si fueron seleccionadas
                var nuevoLogo = await SubirImagenAsync(
                    dto.Logo,
                    "logos"
                );

                var nuevaImagen = await SubirImagenAsync(
                    dto.Imagen,
                    "imagenes"
                );

                // 3. Preparar los datos para la capa de aplicación
                var comunidadActualizada = new ActualizarComunidadDto
                {
                    Nombre = dto.Nombre,
                    Institucion = dto.Institucion,
                    DominioCorreo = dto.DominioCorreo,
                    Ubicacion = dto.Ubicacion,
                    Latitud = dto.Latitud,
                    Longitud = dto.Longitud,
                    Descripcion = dto.Descripcion,

                    // Si no hay imagen nueva, conservar la anterior
                    Logo = nuevoLogo ?? comunidadActual.Logo,
                    Imagen = nuevaImagen ?? comunidadActual.Imagen
                };

                // 4. Actualizar en la base de datos
                await _service.ActualizarAsync(
                    id,
                    comunidadActualizada
                );

                // 5. Eliminar las imágenes anteriores si fueron reemplazadas
                if (nuevoLogo != null &&
                    !string.IsNullOrWhiteSpace(comunidadActual.Logo))
                {
                    await _almacenamiento.EliminarImagenAsync(
                        comunidadActual.Logo
                    );
                }

                if (nuevaImagen != null &&
                    !string.IsNullOrWhiteSpace(comunidadActual.Imagen))
                {
                    await _almacenamiento.EliminarImagenAsync(
                        comunidadActual.Imagen
                    );
                }

                return Ok(new
                {
                    mensaje = "Comunidad actualizada correctamente."
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new
                {
                    mensaje = ex.Message
                });
            }
        }

        // ELIMINAR COMUNIDAD
        [Authorize(Roles = "AdministradorUniversidad")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            // 1. Buscar la comunidad
            var comunidad = await _service.ObtenerPorIdAsync(id);

            if (comunidad == null)
            {
                return NotFound(new
                {
                    mensaje = "Comunidad no encontrada."
                });
            }

            // 2. Eliminar la comunidad de la base de datos
            await _service.EliminarAsync(id);

            // 3. Eliminar sus imágenes de Cloudinary
            await _almacenamiento.EliminarImagenAsync(comunidad.Logo);
            await _almacenamiento.EliminarImagenAsync(comunidad.Imagen);

            return Ok(new
            {
                mensaje = "Comunidad eliminada correctamente."
            });
        }
    }
}