using System;

namespace FindIt_Dominio.Entities
{
    public class Objeto
    {
        public int Id { get; set; }

        /// <summary>Tipo de reporte: "lost" (perdido) o "found" (encontrado).</summary>
        public string Tipo { get; set; } = "lost";

        public string Titulo { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public string Categoria { get; set; } = "Otros";

        public string Lugar { get; set; } = string.Empty;

        /// <summary>Fecha del incidente en formato yyyy-MM-dd.</summary>
        public string Fecha { get; set; } = string.Empty;

        public double? Latitud { get; set; }

        public double? Longitud { get; set; }

        public string? FotoUrl { get; set; }

        /// <summary>"activo" o "recuperado".</summary>
        public string Estado { get; set; } = "activo";

        /// <summary>null (normal) o "revision" (pendiente de moderación).</summary>
        public string? Moderacion { get; set; }

        /// <summary>Lista serializada (JSON) de correos que solicitaron recuperación.</summary>
        public string? SolicitudesJson { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        // Relación con comunidad
        public int ComunidadId { get; set; }
        public Comunidad? Comunidad { get; set; }

        // Relación con autor
        public string AutorId { get; set; } = string.Empty;
        public string AutorEmail { get; set; } = string.Empty;
        public Usuario? Autor { get; set; }
    }
}
