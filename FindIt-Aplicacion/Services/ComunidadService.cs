using FindIt_Aplicacion.DTOs;
using FindIt_Aplicacion.Interfaces;
using FindIt_Dominio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Aplicacion.Services
{
    public class ComunidadService : IComunidadService
    {
        private readonly IComunidadRepository _repository;

        public ComunidadService(IComunidadRepository repository)
        {
            _repository = repository;
        }

        // OBTENER TODAS LAS COMUNIDADES ACTIVAS
        public async Task<List<ComunidadDto>> ObtenerTodasAsync()
        {
            var comunidades = await _repository.ObtenerTodasAsync();

            return comunidades
                .Where(c => c.Activa)
                .Select(c => new ComunidadDto
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    Institucion = c.Institucion,
                    DominioCorreo = c.DominioCorreo,
                    Ubicacion = c.Ubicacion
                })
                .ToList();
        }

        // OBTENER UNA COMUNIDAD POR ID
        public async Task<ComunidadDto?> ObtenerPorIdAsync(int id)
        {
            var comunidad = await _repository.ObtenerPorIdAsync(id);

            if (comunidad == null || !comunidad.Activa)
                return null;

            return new ComunidadDto
            {
                Id = comunidad.Id,
                Nombre = comunidad.Nombre,
                Institucion = comunidad.Institucion,
                DominioCorreo = comunidad.DominioCorreo,
                Ubicacion = comunidad.Ubicacion
            };
        }

        // CREAR COMUNIDAD
        public async Task<ComunidadDto> CrearAsync(CrearComunidadDto dto)
        {
            var comunidad = new Comunidad
            {
                Nombre = dto.Nombre,
                Institucion = dto.Institucion,
                DominioCorreo = dto.DominioCorreo,
                Ubicacion = dto.Ubicacion,
                Latitud = dto.Latitud,
                Longitud = dto.Longitud,
                Activa = true
            };

            var creada = await _repository.CrearAsync(comunidad);

            return new ComunidadDto
            {
                Id = creada.Id,
                Nombre = creada.Nombre,
                Institucion = creada.Institucion,
                DominioCorreo = creada.DominioCorreo,
                Ubicacion = creada.Ubicacion
            };
        }


        // ACTUALIZAR COMUNIDAD
        public async Task ActualizarAsync(
            int id,
            ActualizarComunidadDto dto)
        {
            var comunidad = await _repository.ObtenerPorIdAsync(id);

            if (comunidad == null || !comunidad.Activa)
                throw new KeyNotFoundException("Comunidad no encontrada.");

            comunidad.Nombre = dto.Nombre;
            comunidad.Institucion = dto.Institucion;
            comunidad.DominioCorreo = dto.DominioCorreo;
            comunidad.Ubicacion = dto.Ubicacion;
            comunidad.Latitud = dto.Latitud;
            comunidad.Longitud = dto.Longitud;

            await _repository.ActualizarAsync(comunidad);
        }


        // ELIMINAR COMUNIDAD
        public async Task EliminarAsync(int id)
        {
            await _repository.EliminarAsync(id);
        }
    }
}
