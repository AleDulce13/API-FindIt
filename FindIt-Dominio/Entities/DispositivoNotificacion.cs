using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Dominio.Entities
{
    public class DispositivoNotificacion
    {
        public int Id { get; set; }

        // USUARIO AL QUE PERTENECE EL DISPOSITIVO
        public string UsuarioId { get; set; } = string.Empty;

        // IDENTIFICADOR DE INSTALACION DE FIREBASE
        public string FcmInstallationId { get; set; } = string.Empty;

        // PLATAFORMA DESDE LA QUE SE REGISTRO
        public string Plataforma { get; set; } = "Web";

        // FECHA EN QUE SE REGISTRO
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

        // INDICA SI EL DISPOSITIVO SIGUE ACTIVO
        public bool Activo { get; set; } = true;

        // RELACION CON USUARIO
        public Usuario? Usuario { get; set; }
    }
}
