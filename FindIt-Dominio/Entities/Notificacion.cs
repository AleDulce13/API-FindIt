using System;

namespace FindIt_Dominio.Entities
{
    public class Notificacion
    {
        public int Id { get; set; }

        /// <summary>Correo normalizado del usuario destinatario.</summary>
        public string UsuarioEmail { get; set; } = string.Empty;

        public string Titulo { get; set; } = string.Empty;

        public string Mensaje { get; set; } = string.Empty;

        /// <summary>coincidencia | solicitud | contacto | recuperado | moderacion | sistema</summary>
        public string Tipo { get; set; } = "sistema";

        /// <summary>ID opcional del objeto relacionado para abrir el detalle al tocar la alerta.</summary>
        public int? ObjetoId { get; set; }

        public bool Leida { get; set; } = false;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
