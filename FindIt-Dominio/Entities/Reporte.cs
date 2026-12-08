using FindIt_Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Dominio.Entities
{
    public class Reporte
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public TipoReporte Tipo { get; set; }

        public string? ImagenUrl { get; set; }

        public string Lugar { get; set; } = string.Empty;

        public DateTime FechaObjeto { get; set; }

        public DateTime FechaPublicacion { get; set; }
            = DateTime.UtcNow;

        public EstadoReporte Estado { get; set; }
            = EstadoReporte.Activo;

        // RELACIÓN CON EL ALUMNO
        public string UsuarioId { get; set; } = string.Empty;

        public Usuario? Usuario { get; set; }

        // RELACIÓN CON LA COMUNIDAD
        public int ComunidadId { get; set; }

        public Comunidad? Comunidad { get; set; }
    }
}

