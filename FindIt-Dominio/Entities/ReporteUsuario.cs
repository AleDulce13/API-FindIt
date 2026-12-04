using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Dominio.Entities
{
    public class ReporteUsuario
    {
        public int Id { get; set; }

        // COMUNIDAD DONDE OCURRIO EL INCIDENTE
        public int ComunidadId { get; set; }
        public Comunidad? Comunidad { get; set; }

        // ALUMNO QUE REALIZA EL REPORTE
        public string ReportanteId { get; set; } = string.Empty;
        public Usuario? Reportante { get; set; }

        // ALUMNO QUE ESTA SIENDO REPORTADO
        public string UsuarioReportadoId { get; set; } = string.Empty;
        public Usuario? UsuarioReportado { get; set; }

        // MOTIVO Y DESCRIPCION DEL REPORTE
        public string Motivo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;

        // FECHA Y ESTADO DEL REPORTE
        public DateTime FechaReporte { get; set; } = DateTime.UtcNow;
        public string Estado { get; set; } = "Pendiente";
    }
}

