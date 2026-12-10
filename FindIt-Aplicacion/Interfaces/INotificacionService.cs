using FindIt_Aplicacion.DTOs.Notificaciones;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FindIt_Aplicacion.Interfaces
{
    public interface INotificacionService
    {
        Task<List<NotificacionDto>> ObtenerPorUsuarioAsync(string usuarioEmail);
        Task<NotificacionDto> CrearAsync(string usuarioEmail, string titulo, string mensaje, string tipo = "sistema", int? objetoId = null);
        Task MarcarTodasLeidasAsync(string usuarioEmail);
        Task<bool> MarcarLeidaAsync(int id, string usuarioEmail);
    }
}
