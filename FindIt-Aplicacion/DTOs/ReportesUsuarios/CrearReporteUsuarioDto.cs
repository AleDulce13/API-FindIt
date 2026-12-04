using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Aplicacion.DTOs.ReportesUsuarios
{
    public class CrearReporteUsuarioDto
    {
        [Required]
        public string UsuarioReportadoId { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Motivo { get; set; } = string.Empty;

        [Required]
        [StringLength(1000, MinimumLength = 10)]
        public string Descripcion { get; set; } = string.Empty;
    }
}
