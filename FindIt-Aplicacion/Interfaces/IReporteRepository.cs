using FindIt_Dominio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Aplicacion.Interfaces
{
    public interface IReporteRepository
    {
        Task<Reporte?> ObtenerPorIdAsync(int id);

        Task<List<Reporte>> ObtenerPorComunidadAsync(int comunidadId);

        Task AgregarAsync(Reporte reporte);

        Task ActualizarAsync(Reporte reporte);

        Task EliminarAsync(Reporte reporte);
    }
}
