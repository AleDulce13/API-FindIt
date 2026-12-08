using FindIt_Dominio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Aplicacion.Interfaces
{
    public interface IDispositivoNotificacionRepository
    {
        Task<DispositivoNotificacion?> ObtenerPorIdAsync(int id);

        Task<List<DispositivoNotificacion>> ObtenerPorUsuarioAsync(string usuarioId);

        Task<DispositivoNotificacion?> ObtenerPorIdentificadorAsync(
            string identificador);

        Task AgregarAsync(DispositivoNotificacion dispositivo);

        Task ActualizarAsync(DispositivoNotificacion dispositivo);
    }
}
