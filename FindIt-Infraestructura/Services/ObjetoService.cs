using FindIt_Aplicacion.DTOs.Objetos;
using FindIt_Aplicacion.Interfaces;
using FindIt_Dominio.Entities;
using FindIt_Infraestructura.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace FindIt_Infraestructura.Services
{
    public class ObjetoService : IObjetoService
    {
        private readonly FindItDbContext _context;
        private readonly INotificacionService _notificaciones;

        public ObjetoService(FindItDbContext context, INotificacionService notificaciones)
        {
            _context = context;
            _notificaciones = notificaciones;
        }

        private static List<string> ParseSolicitudes(string? json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new List<string>();
            try
            {
                return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
            }
            catch
            {
                return new List<string>();
            }
        }

        private static ObjetoDto ToDto(Objeto o) => new()
        {
            Id = o.Id,
            Tipo = o.Tipo,
            Titulo = o.Titulo,
            Desc = o.Descripcion,
            Cat = o.Categoria,
            Lugar = o.Lugar,
            Fecha = o.Fecha,
            Latitud = o.Latitud,
            Longitud = o.Longitud,
            Foto = o.FotoUrl,
            Autor = o.AutorEmail,
            AutorId = o.AutorId,
            ComunidadId = o.ComunidadId,
            Estado = o.Estado,
            Moderacion = o.Moderacion,
            Solicitudes = ParseSolicitudes(o.SolicitudesJson)
        };

        public async Task<List<ObjetoDto>> ObtenerTodosAsync(int? comunidadId, bool incluirEnRevision, string? usuarioEmail)
        {
            var query = _context.Objetos.AsNoTracking().AsQueryable();

            if (comunidadId.HasValue && comunidadId.Value > 0)
            {
                query = query.Where(o => o.ComunidadId == comunidadId.Value);
            }

            if (!incluirEnRevision)
            {
                var emailNorm = (usuarioEmail ?? string.Empty).Trim().ToLowerInvariant();
                query = query.Where(o => o.Moderacion != "revision" || o.AutorEmail.ToLower() == emailNorm);
            }

            var lista = await query
                .OrderByDescending(o => o.FechaCreacion)
                .ThenByDescending(o => o.Id)
                .ToListAsync();

            return lista.Select(ToDto).ToList();
        }

        public async Task<ObjetoDto?> ObtenerPorIdAsync(int id)
        {
            var o = await _context.Objetos.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return o == null ? null : ToDto(o);
        }

        private static HashSet<string> PalabrasClave(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return new HashSet<string>();
            var norm = texto.ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(norm.Length);
            foreach (var ch in norm)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            }
            return Regex.Split(sb.ToString(), @"\W+")
                .Where(w => w.Length > 3)
                .ToHashSet();
        }

        public async Task<ObjetoDto> CrearAsync(
            CrearObjetoFormDto dto,
            string autorId,
            string autorEmail,
            int comunidadId,
            string? fotoUrl)
        {
            var tipo = (dto.Tipo ?? "lost").Trim().ToLowerInvariant();
            if (tipo != "lost" && tipo != "found") tipo = "lost";

            var fecha = string.IsNullOrWhiteSpace(dto.Fecha)
                ? DateTime.UtcNow.ToString("yyyy-MM-dd")
                : dto.Fecha.Trim();

            var objeto = new Objeto
            {
                Tipo = tipo,
                Titulo = dto.Titulo.Trim(),
                Descripcion = (dto.Desc ?? string.Empty).Trim(),
                Categoria = string.IsNullOrWhiteSpace(dto.Cat) ? "Otros" : dto.Cat.Trim(),
                Lugar = dto.Lugar.Trim(),
                Fecha = fecha,
                Latitud = dto.Latitud,
                Longitud = dto.Longitud,
                FotoUrl = fotoUrl,
                Estado = "activo",
                Moderacion = null,
                SolicitudesJson = "[]",
                ComunidadId = comunidadId,
                AutorId = autorId,
                AutorEmail = autorEmail.Trim().ToLowerInvariant(),
                FechaCreacion = DateTime.UtcNow
            };

            _context.Objetos.Add(objeto);
            await _context.SaveChangesAsync();

            // Buscar coincidencias automáticas del tipo opuesto (Perdí <-> Encontré) en la misma comunidad
            // Coincide por misma categoría O por palabras clave compartidas en título/descripción
            var candidatos = await _context.Objetos
                .AsNoTracking()
                .Where(o =>
                    o.Id != objeto.Id &&
                    o.ComunidadId == objeto.ComunidadId &&
                    o.Tipo != objeto.Tipo &&
                    o.Estado != "recuperado" &&
                    o.Moderacion != "revision")
                .OrderByDescending(o => o.FechaCreacion)
                .Take(50)
                .ToListAsync();

            var palabrasNuevo = PalabrasClave(objeto.Titulo + " " + objeto.Descripcion);
            var coincidencias = candidatos
                .Where(o =>
                    string.Equals(o.Categoria, objeto.Categoria, StringComparison.OrdinalIgnoreCase) ||
                    PalabrasClave(o.Titulo + " " + o.Descripcion).Overlaps(palabrasNuevo))
                .Take(3)
                .ToList();

            if (coincidencias.Any())
            {
                await _notificaciones.CrearAsync(
                    objeto.AutorEmail,
                    $"Posible coincidencia: {objeto.Titulo}",
                    $"Encontramos {coincidencias.Count} reporte(s) similar(es) en {objeto.Categoria}.",
                    "coincidencia",
                    coincidencias.First().Id
                );

                foreach (var c in coincidencias)
                {
                    if (!string.Equals(c.AutorEmail, objeto.AutorEmail, StringComparison.OrdinalIgnoreCase))
                    {
                        await _notificaciones.CrearAsync(
                            c.AutorEmail,
                            $"Posible coincidencia para {c.Titulo}",
                            $"Se publicó \"{objeto.Titulo}\" en {objeto.Lugar}.",
                            "coincidencia",
                            objeto.Id
                        );
                    }
                }
            }

            return ToDto(objeto);
        }

        public async Task<ObjetoDto?> SolicitarRecuperacionAsync(int id, string solicitanteEmail)
        {
            var o = await _context.Objetos.FirstOrDefaultAsync(x => x.Id == id);
            if (o == null) return null;

            var list = ParseSolicitudes(o.SolicitudesJson);
            var email = solicitanteEmail.Trim().ToLowerInvariant();
            if (!list.Contains(email))
            {
                list.Add(email);
                o.SolicitudesJson = JsonSerializer.Serialize(list);
                await _context.SaveChangesAsync();

                if (!string.Equals(o.AutorEmail, email, StringComparison.OrdinalIgnoreCase))
                {
                    var esEncontrado = string.Equals(o.Tipo, "found", StringComparison.OrdinalIgnoreCase);
                    await _notificaciones.CrearAsync(
                        o.AutorEmail,
                        esEncontrado
                            ? $"Nueva solicitud de recuperación: {o.Titulo}"
                            : $"¡Alguien encontró tu objeto!: {o.Titulo}",
                        esEncontrado
                            ? $"El usuario {email} solicitó recuperar \"{o.Titulo}\"."
                            : $"El usuario {email} indicó que encontró \"{o.Titulo}\".",
                        "solicitud",
                        o.Id
                    );
                }
            }

            return ToDto(o);
        }

        public async Task<bool> ContactarAsync(int id, string remitenteEmail)
        {
            var o = await _context.Objetos.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (o == null) return false;

            var email = remitenteEmail.Trim().ToLowerInvariant();
            if (!string.Equals(o.AutorEmail, email, StringComparison.OrdinalIgnoreCase))
            {
                await _notificaciones.CrearAsync(
                    o.AutorEmail,
                    $"Nuevo contacto sobre {o.Titulo}",
                    "Un usuario verificado te envió un mensaje seguro sobre tu reporte.",
                    "contacto",
                    o.Id
                );
            }
            return true;
        }

        public async Task<ObjetoDto?> ConfirmarRecuperacionAsync(int id, string usuarioId, bool esAdmin)
        {
            var o = await _context.Objetos.FirstOrDefaultAsync(x => x.Id == id);
            if (o == null) return null;
            if (!esAdmin && o.AutorId != usuarioId)
            {
                throw new UnauthorizedAccessException("Solo el autor o un administrador puede confirmar la recuperación.");
            }

            o.Estado = "recuperado";
            await _context.SaveChangesAsync();

            var solicitantes = ParseSolicitudes(o.SolicitudesJson);
            foreach (var sol in solicitantes)
            {
                if (!string.Equals(sol, o.AutorEmail, StringComparison.OrdinalIgnoreCase))
                {
                    await _notificaciones.CrearAsync(
                        sol,
                        $"Objeto recuperado: {o.Titulo}",
                        $"El reporte \"{o.Titulo}\" fue marcado como recuperado.",
                        "recuperado",
                        o.Id
                    );
                }
            }

            return ToDto(o);
        }

        public async Task<ObjetoDto?> MarcarRevisionAsync(int id)
        {
            var o = await _context.Objetos.FirstOrDefaultAsync(x => x.Id == id);
            if (o == null) return null;

            o.Moderacion = "revision";
            await _context.SaveChangesAsync();
            return ToDto(o);
        }

        public async Task<ObjetoDto?> AprobarAsync(int id)
        {
            var o = await _context.Objetos.FirstOrDefaultAsync(x => x.Id == id);
            if (o == null) return null;

            o.Moderacion = null;
            await _context.SaveChangesAsync();

            await _notificaciones.CrearAsync(
                o.AutorEmail,
                $"Publicación aprobada: {o.Titulo}",
                "Un administrador aprobó tu reporte y ya es visible para tu comunidad.",
                "moderacion",
                o.Id
            );

            return ToDto(o);
        }

        public async Task<string?> EliminarAsync(int id, string usuarioId, bool esAdmin)
        {
            var o = await _context.Objetos.FirstOrDefaultAsync(x => x.Id == id);
            if (o == null) throw new KeyNotFoundException("Objeto no encontrado.");
            if (!esAdmin && o.AutorId != usuarioId)
            {
                throw new UnauthorizedAccessException("Solo el autor o un administrador puede eliminar esta publicación.");
            }

            var fotoUrl = o.FotoUrl;
            _context.Objetos.Remove(o);
            await _context.SaveChangesAsync();
            return fotoUrl;
        }
    }
}
