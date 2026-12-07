using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Aplicacion.Interfaces
{
    public interface IAlmacenamientoArchivos
    {
        Task<string> SubirImagenAsync(
            Stream archivo,
            string nombreArchivo,
            string carpeta
        );

        Task EliminarImagenAsync(string? url);
    }
}
