using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Aplicacion.Services
{
    public interface IEmailService
    {
        Task EnviarCodigoVerificacionAsync(string correo, string codigo);
    }
}
