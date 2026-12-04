using FindIt_Dominio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Aplicacion.Interfaces
{
    public interface IComunidadRepository
    {
        Task<List<Comunidad>> ObtenerTodasAsync();

        Task<Comunidad?> ObtenerPorIdAsync(int id);

        Task<Comunidad> CrearAsync(Comunidad comunidad);

        Task ActualizarAsync(Comunidad comunidad);

        Task EliminarAsync(int id);
    }
}
