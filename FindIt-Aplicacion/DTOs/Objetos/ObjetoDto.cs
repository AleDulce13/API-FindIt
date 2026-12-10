using System.Collections.Generic;

namespace FindIt_Aplicacion.DTOs.Objetos
{
    public class ObjetoDto
    {
        public int Id { get; set; }
        public string Tipo { get; set; } = "lost";
        public string Titulo { get; set; } = string.Empty;
        public string Desc { get; set; } = string.Empty;
        public string Cat { get; set; } = "Otros";
        public string Lugar { get; set; } = string.Empty;
        public string Fecha { get; set; } = string.Empty;
        public double? Latitud { get; set; }
        public double? Longitud { get; set; }
        public string? Foto { get; set; }
        public string Autor { get; set; } = string.Empty;
        public string AutorId { get; set; } = string.Empty;
        public int ComunidadId { get; set; }
        public string Estado { get; set; } = "activo";
        public string? Moderacion { get; set; }
        public List<string> Solicitudes { get; set; } = new();
    }
}
