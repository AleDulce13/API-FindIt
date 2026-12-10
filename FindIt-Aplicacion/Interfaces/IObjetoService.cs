using FindIt_Aplicacion.DTOs.Objetos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FindIt_Aplicacion.Interfaces
{
    public interface IObjetoService
    {
        Task<List<ObjetoDto>> ObtenerTodosAsync(int? comunidadId, bool incluirEnRevision, string? usuarioEmail);
        Task<ObjetoDto?> ObtenerPorIdAsync(int id);
        Task<ObjetoDto> CrearAsync(CrearObjetoFormDto dto, string autorId, string autorEmail, int comunidadId, string? fotoUrl);
        Task<ObjetoDto?> SolicitarRecuperacionAsync(int id, string solicitanteEmail);
        Task<bool> ContactarAsync(int id, string remitenteEmail);
        Task<ObjetoDto?> ConfirmarRecuperacionAsync(int id, string usuarioId, bool esAdmin);
        Task<ObjetoDto?> MarcarRevisionAsync(int id);
        Task<ObjetoDto?> AprobarAsync(int id);
        Task<string?> EliminarAsync(int id, string usuarioId, bool esAdmin);
    }
}
