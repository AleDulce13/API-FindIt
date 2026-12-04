using FindIt_Aplicacion.DTOs;
using FindIt_Aplicacion.Interfaces;
using FindIt_Aplicacion.Services;
using FindIt_Dominio.Entities;
using Microsoft.AspNetCore.Mvc;

namespace FindItAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComunidadesController : ControllerBase
    {
        private readonly IComunidadService _service;

        public ComunidadesController(IComunidadService service)
        {
            _service = service;
        }

        // OBTENER TODAS LAS COMUNIDADES
        [HttpGet]
        public async Task<IActionResult> ObtenerTodas()
        {
            var comunidades = await _service.ObtenerTodasAsync();

            return Ok(comunidades);
        }

        // OBTENER UNA COMUNIDAD POR ID
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var comunidad = await _service.ObtenerPorIdAsync(id);

            if (comunidad == null)
                return NotFound("Comunidad no encontrada.");

            return Ok(comunidad);
        }

        // REGISTRAR UNA COMUNIDAD
        [HttpPost]
        public async Task<IActionResult> Crear(
            [FromBody] CrearComunidadDto dto)
        {
            var nuevaComunidad = await _service.CrearAsync(dto);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = nuevaComunidad.Id },
                nuevaComunidad
            );
        }


        // EDITAR UNA COMUNIDAD
        [HttpPut("{id}")]
        public async Task<IActionResult> Editar(
            int id,
            [FromBody] ActualizarComunidadDto dto)
        {
            var existente = await _service.ObtenerPorIdAsync(id);

            if (existente == null)
                return NotFound("Comunidad no encontrada.");

            await _service.ActualizarAsync(id, dto);

            return Ok(new
            {
                mensaje = "Comunidad actualizada correctamente."
            });
        }

        // ELIMINAR UNA COMUNIDAD
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var existente = await _service.ObtenerPorIdAsync(id);

            if (existente == null)
                return NotFound("Comunidad no encontrada.");

            await _service.EliminarAsync(id);

            return Ok(new
            {
                mensaje = "Comunidad eliminada correctamente."
            });
        }
    }
}