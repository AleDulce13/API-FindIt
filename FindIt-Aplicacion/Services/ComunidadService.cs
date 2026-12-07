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

        // CONVERTIR ENTIDAD A DTO
        private ComunidadDto Mapear(Comunidad c)
        {
            return new ComunidadDto
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Institucion = c.Institucion,
                DominioCorreo = c.DominioCorreo,
                Ubicacion = c.Ubicacion,
                Latitud = c.Latitud,
                Longitud = c.Longitud,
                Descripcion = c.Descripcion,
                Logo = c.Logo,
                Imagen = c.Imagen,

                // Contar alumnos activos y con correo verificado
                Miembros = c.Miembros.Count(u =>
                    u.Activo && u.EmailConfirmed)
            };
        }

        // OBTENER TODAS LAS COMUNIDADES
        public async Task<List<ComunidadDto>> ObtenerTodasAsync()
        {
            var comunidades = await _repository.ObtenerTodasAsync();

            return comunidades
                .Where(c => c.Activa)
                .Select(Mapear)
                .ToList();
        }

        // OBTENER UNA COMUNIDAD
        public async Task<ComunidadDto?> ObtenerPorIdAsync(int id)
        {
            var comunidad = await _repository.ObtenerPorIdAsync(id);

            if (comunidad == null || !comunidad.Activa)
                return null;

            return Mapear(comunidad);
        }

        // CREAR COMUNIDAD
        public async Task<ComunidadDto> CrearAsync(CrearComunidadDto dto,string administradorId)
        {
            var comunidad = new Comunidad
            {
                Nombre = dto.Nombre,
                Institucion = dto.Institucion,
                DominioCorreo = dto.DominioCorreo,
                Ubicacion = dto.Ubicacion,
                Latitud = dto.Latitud,
                Longitud = dto.Longitud,
                Descripcion = dto.Descripcion,
                Logo = dto.Logo,
                Imagen = dto.Imagen,
                Activa = true,

                // Administrador que creó la comunidad
                AdministradorCreadorId = administradorId
            };

            var creada = await _repository.CrearAsync(comunidad);

            return Mapear(creada);
        }

        // ACTUALIZAR COMUNIDAD
        public async Task ActualizarAsync(
            int id,
            ActualizarComunidadDto dto)
        {
            var comunidad = await _repository.ObtenerPorIdAsync(id);

            if (comunidad == null || !comunidad.Activa)
                throw new KeyNotFoundException(
                    "Comunidad no encontrada.");

            comunidad.Nombre = dto.Nombre;
            comunidad.Institucion = dto.Institucion;
            comunidad.DominioCorreo = dto.DominioCorreo;
            comunidad.Ubicacion = dto.Ubicacion;
            comunidad.Latitud = dto.Latitud;
            comunidad.Longitud = dto.Longitud;
            comunidad.Descripcion = dto.Descripcion;
            comunidad.Logo = dto.Logo;
            comunidad.Imagen = dto.Imagen;

            await _repository.ActualizarAsync(comunidad);
        }

        // ELIMINAR COMUNIDAD
        public async Task EliminarAsync(int id)
        {
            await _repository.EliminarAsync(id);
        }
    }
}
