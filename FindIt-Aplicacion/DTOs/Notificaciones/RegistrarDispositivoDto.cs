using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Aplicacion.DTOs.Notificaciones
{
    public class RegistrarDispositivoDto
    {
        public string FcmInstallationId { get; set; } = string.Empty;

        public string Plataforma { get; set; } = string.Empty;
    }
}
