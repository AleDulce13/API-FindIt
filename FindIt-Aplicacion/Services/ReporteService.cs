using FindIt_Aplicacion.DTOs.Reportes;
using FindIt_Aplicacion.Interfaces;
using FindIt_Dominio.Entities;
using FindIt_Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Aplicacion.Services
{
    public class ReporteService : IReporteService
    {
        private readonly IReporteRepository _repository;
        private readonly IAlmacenamientoArchivos _almacenamiento;

        public ReporteService(
            IReporteRepository repository,
            IAlmacenamientoArchivos almacenamiento)
        {
            _repository = repository;
            _almacenamiento = almacenamiento;
        }

        // CREAR REPORTE
        public async Task<ReporteRespuestaDto> CrearAsync(
            CrearReporteDto dto,
            string usuarioId,
            int comunidadId)
        {
            string? imagenUrl = null;

            if (dto.Imagen != null)
            {
                using var stream = dto.Imagen.OpenReadStream();

                imagenUrl = await _almacenamiento.SubirImagenAsync(
                    stream,
                    dto.Imagen.FileName,
                    "reportes"
                );
            }

            var reporte = new Reporte
            {
                Titulo = dto.Titulo,
                Descripcion = dto.Descripcion,
                Tipo = dto.Tipo,
                ImagenUrl = imagenUrl,
                Lugar = dto.Lugar,
                FechaObjeto = dto.FechaObjeto,
                FechaPublicacion = DateTime.UtcNow,
                Estado = EstadoReporte.Activo,
                UsuarioId = usuarioId,
                ComunidadId = comunidadId
            };

            try
            {
                await _repository.AgregarAsync(reporte);
            }
            catch
            {
                if (imagenUrl != null)
                    await _almacenamiento.EliminarImagenAsync(imagenUrl);

                throw;
            }

            var reporteCompleto = await _repository.ObtenerPorIdAsync(reporte.Id);

            return MapearReporte(reporteCompleto ?? reporte);
        }

        // OBTENER REPORTES DE UNA COMUNIDAD
        public async Task<List<ReporteRespuestaDto>> ObtenerPorComunidadAsync(
            int comunidadId)
        {
            var reportes =
                await _repository.ObtenerPorComunidadAsync(comunidadId);

            return reportes.Select(MapearReporte).ToList();
        }

        // OBTENER REPORTE POR ID
        public async Task<ReporteRespuestaDto?> ObtenerPorIdAsync(int id)
        {
            var reporte = await _repository.ObtenerPorIdAsync(id);

            if (reporte == null)
                return null;

            return MapearReporte(reporte);
        }

        // ACTUALIZAR REPORTE
        public async Task<bool> ActualizarAsync(
            int id,
            ActualizarReporteDto dto,
            string usuarioId)
        {
            var reporte = await _repository.ObtenerPorIdAsync(id);

            if (reporte == null || reporte.UsuarioId != usuarioId)
                return false;

            string? imagenAnterior = reporte.ImagenUrl;
            string? imagenNueva = null;

            if (dto.Imagen != null)
            {
                using var stream = dto.Imagen.OpenReadStream();

                imagenNueva = await _almacenamiento.SubirImagenAsync(
                    stream,
                    dto.Imagen.FileName,
                    "reportes"
                );

                reporte.ImagenUrl = imagenNueva;
            }

            reporte.Titulo = dto.Titulo;
            reporte.Descripcion = dto.Descripcion;
            reporte.Lugar = dto.Lugar;
            reporte.FechaObjeto = dto.FechaObjeto;

            try
            {
                await _repository.ActualizarAsync(reporte);
            }
            catch
            {
                if (imagenNueva != null)
                    await _almacenamiento.EliminarImagenAsync(imagenNueva);

                throw;
            }

            if (imagenNueva != null && imagenAnterior != null)
            {
                await _almacenamiento.EliminarImagenAsync(imagenAnterior);
            }

            return true;
        }

        // ELIMINAR REPORTE
        public async Task<bool> EliminarAsync(
            int id,
            string usuarioId)
        {
            var reporte = await _repository.ObtenerPorIdAsync(id);

            if (reporte == null || reporte.UsuarioId != usuarioId)
                return false;

            await _repository.EliminarAsync(reporte);

            if (!string.IsNullOrWhiteSpace(reporte.ImagenUrl))
            {
                await _almacenamiento.EliminarImagenAsync(
                    reporte.ImagenUrl
                );
            }

            return true;
        }

        // CAMBIAR ESTADO
        public async Task<bool> CambiarEstadoAsync(
            int id,
            CambiarEstadoReporteDto dto,
            string usuarioId)
        {
            var reporte = await _repository.ObtenerPorIdAsync(id);

            if (reporte == null || reporte.UsuarioId != usuarioId)
                return false;

            if (!Enum.IsDefined(typeof(EstadoReporte), dto.Estado))
                return false;

            reporte.Estado = dto.Estado;

            await _repository.ActualizarAsync(reporte);

            return true;
        }

        // CONVERTIR ENTIDAD A DTO
        private static ReporteRespuestaDto MapearReporte(Reporte reporte)
        {
            return new ReporteRespuestaDto
            {
                Id = reporte.Id,
                Titulo = reporte.Titulo,
                Descripcion = reporte.Descripcion,
                Tipo = reporte.Tipo,
                ImagenUrl = reporte.ImagenUrl,
                Lugar = reporte.Lugar,
                FechaObjeto = reporte.FechaObjeto,
                FechaPublicacion = reporte.FechaPublicacion,
                Estado = reporte.Estado,
                UsuarioId = reporte.UsuarioId,

                NombreUsuario = reporte.Usuario?.NombreCompleto ?? "Usuario",

                ComunidadId = reporte.ComunidadId
            };
        }
    }
}