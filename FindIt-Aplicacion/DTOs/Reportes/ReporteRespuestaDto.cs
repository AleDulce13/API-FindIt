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
    public class ReporteRespuestaDto
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public TipoReporte Tipo { get; set; }

        public string? ImagenUrl { get; set; }

        public string Lugar { get; set; } = string.Empty;

        public DateTime FechaObjeto { get; set; }

        public DateTime FechaPublicacion { get; set; }

        public EstadoReporte Estado { get; set; }

        public string UsuarioId { get; set; } = string.Empty;

        public string NombreUsuario { get; set; } = string.Empty;

        public int ComunidadId { get; set; }
    }
}
