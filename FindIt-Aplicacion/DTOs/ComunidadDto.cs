using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Aplicacion.DTOs
{
    public class ComunidadDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Institucion { get; set; } = string.Empty;
        public string DominioCorreo { get; set; } = string.Empty;
        public string Ubicacion { get; set; } = string.Empty;
    }
}
