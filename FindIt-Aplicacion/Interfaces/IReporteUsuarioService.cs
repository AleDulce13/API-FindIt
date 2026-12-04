using FindIt_Aplicacion.DTOs.ReportesUsuarios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Aplicacion.Interfaces
{
    public interface IReporteUsuarioService
    {
        Task CrearReporteAsync(
            string reportanteId,
            int comunidadId,
            CrearReporteUsuarioDto dto);
    }
}
