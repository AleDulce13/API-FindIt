using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Dominio.Entities
{
    public class Comunidad
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Institucion { get; set; } = string.Empty;

        public string DominioCorreo { get; set; } = string.Empty;

        public string Ubicacion { get; set; } = string.Empty;

        public double? Latitud { get; set; }

        public double? Longitud { get; set; }

        public string? Descripcion { get; set; }

        public string? Logo { get; set; }

        public string? Imagen { get; set; }

        public bool Activa { get; set; } = true;

        // Usuarios que pertenecen a la comunidad
        public ICollection<Usuario> Miembros { get; set; }
            = new List<Usuario>();

        // Administrador que creó la comunidad
        public string? AdministradorCreadorId { get; set; }

        public Usuario? AdministradorCreador { get; set; }
    }
    
}
