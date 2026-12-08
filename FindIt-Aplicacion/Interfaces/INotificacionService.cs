using FindIt_Aplicacion.DTOs.Notificaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Aplicacion.Interfaces
{
    public interface INotificacionService
    {
        Task RegistrarDispositivoAsync(
            RegistrarDispositivoDto dto,
            string usuarioId);

        Task<List<DispositivoNotificacionDto>> ObtenerMisDispositivosAsync(
            string usuarioId);

        Task EliminarDispositivoAsync(int id, string usuarioId);
    }
}
