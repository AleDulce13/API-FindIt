using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Dominio.Entities
{
    public class Usuario : IdentityUser
    {
        public string NombreCompleto { get; set; } = string.Empty;

        // INSTITUCIÓN A LA QUE PERTENECE
        public string Institucion { get; set; } = string.Empty;

        // COMUNIDAD A LA QUE PERTENECE EL USUARIO
        public int? ComunidadId { get; set; }

        public Comunidad? Comunidad { get; set; }

        // COMUNIDADES CREADAS POR ESTE ADMINISTRADOR
        public ICollection<Comunidad> ComunidadesCreadas { get; set; }
            = new List<Comunidad>();

        public DateTime FechaRegistro { get; set; }
            = DateTime.UtcNow;

        public bool Activo { get; set; } = true;

        public bool AdministradorPendiente { get; set; } = false;

        public string? CodigoVerificacionHash { get; set; }

        public DateTime? CodigoVerificacionExpira { get; set; }
    }
}
