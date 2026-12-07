using FindIt_Aplicacion.DTOs;
using FindIt_Dominio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Aplicacion.Services
{
    public interface IComunidadService
    {
        Task<List<ComunidadDto>> ObtenerTodasAsync();

        Task<ComunidadDto?> ObtenerPorIdAsync(int id);

        Task<ComunidadDto> CrearAsync(CrearComunidadDto dto,string administradorId);

        Task ActualizarAsync(int id, ActualizarComunidadDto dto);

        Task EliminarAsync(int id);
    }
}
