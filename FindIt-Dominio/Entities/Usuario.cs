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

        // EL ALUMNO TIENE COMUNIDAD DESDE SU REGISTRO.
        // EL ADMINISTRADOR LA CREA DESPUÉS.
        public int? ComunidadId { get; set; }

        public Comunidad? Comunidad { get; set; }

        public DateTime FechaRegistro { get; set; }
            = DateTime.UtcNow;

        public bool Activo { get; set; } = true;

        // INDICA SI EL ADMINISTRADOR ESPERA AUTORIZACIÓN
        public bool AdministradorPendiente { get; set; } = false;

        // VERIFICACIÓN DEL CORREO
        public string? CodigoVerificacionHash { get; set; }

        public DateTime? CodigoVerificacionExpira { get; set; }
    }
}
