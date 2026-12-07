using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Aplicacion.DTOs
{
    public class ActualizarComunidadFormDto
    {
        public string Nombre { get; set; } = string.Empty;

        public string Institucion { get; set; } = string.Empty;

        public string DominioCorreo { get; set; } = string.Empty;

        public string Ubicacion { get; set; } = string.Empty;

        public double? Latitud { get; set; }

        public double? Longitud { get; set; }

        public string? Descripcion { get; set; }

        public IFormFile? Logo { get; set; }

        public IFormFile? Imagen { get; set; }
    }
}
