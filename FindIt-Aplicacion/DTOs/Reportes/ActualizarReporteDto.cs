using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Aplicacion.DTOs.Reportes
{
    public class ActualizarReporteDto
    {
        [Required]
        [StringLength(100)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Lugar { get; set; } = string.Empty;

        [Required]
        public DateTime FechaObjeto { get; set; }

        public IFormFile? Imagen { get; set; }
    }
}
