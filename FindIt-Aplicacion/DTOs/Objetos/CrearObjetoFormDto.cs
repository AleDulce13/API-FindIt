using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace FindIt_Aplicacion.DTOs.Objetos
{
    public class CrearObjetoFormDto
    {
        [Required]
        public string Tipo { get; set; } = "lost";

        [Required]
        [StringLength(160, MinimumLength = 2)]
        public string Titulo { get; set; } = string.Empty;

        public string? Desc { get; set; }

        [Required]
        public string Cat { get; set; } = "Otros";

        [Required]
        [StringLength(200, MinimumLength = 2)]
        public string Lugar { get; set; } = string.Empty;

        public string? Fecha { get; set; }

        public double? Latitud { get; set; }

        public double? Longitud { get; set; }

        public int? ComunidadId { get; set; }

        public IFormFile? Foto { get; set; }
    }
}
