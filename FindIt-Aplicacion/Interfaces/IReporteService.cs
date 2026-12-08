using FindIt_Aplicacion.DTOs.Reportes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Aplicacion.Interfaces
{
    public interface IReporteService
    {
        Task<ReporteRespuestaDto> CrearAsync(
            CrearReporteDto dto,
            string usuarioId,
            int comunidadId);

        Task<List<ReporteRespuestaDto>> ObtenerPorComunidadAsync(
            int comunidadId);

        Task<ReporteRespuestaDto?> ObtenerPorIdAsync(int id);

        Task<bool> ActualizarAsync(
            int id,
            ActualizarReporteDto dto,
            string usuarioId);

        Task<bool> EliminarAsync(
            int id,
            string usuarioId);

        Task<bool> CambiarEstadoAsync(
            int id,
            CambiarEstadoReporteDto dto,
            string usuarioId);
    }
}

