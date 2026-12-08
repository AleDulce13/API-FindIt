using FindIt_Dominio.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Aplicacion.DTOs.Reportes
{
    public class CrearReporteDto
    {
        [Required]
        [StringLength(100)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        public TipoReporte Tipo { get; set; }

        [Required]
        [StringLength(200)]
        public string Lugar { get; set; } = string.Empty;

        [Required]
        public DateTime FechaObjeto { get; set; }

        public IFormFile? Imagen { get; set; }
    }

}
