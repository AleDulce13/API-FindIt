using FindIt_Aplicacion.Interfaces;
using FindIt_Dominio.Entities;
using FindIt_Infraestructura.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Infraestructura.Repositories
{
    public class ComunidadRepository : IComunidadRepository
    {
        private readonly FindItDbContext _context;

        public ComunidadRepository(FindItDbContext context)
        {
            _context = context;
        }

        // OBTENER TODAS LAS COMUNIDADES
        public async Task<List<Comunidad>> ObtenerTodasAsync()
        {
            return await _context.Comunidades
                .Include(c => c.Miembros)
                .Where(c => c.Activa)
                .ToListAsync();
        }

        // OBTENER UNA COMUNIDAD POR ID
        public async Task<Comunidad?> ObtenerPorIdAsync(int id)
        {
            return await _context.Comunidades
                .Include(c => c.Miembros)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        // CREAR COMUNIDAD
        public async Task<Comunidad> CrearAsync(Comunidad comunidad)
        {
            _context.Comunidades.Add(comunidad);

            await _context.SaveChangesAsync();

            return comunidad;
        }

        // ACTUALIZAR COMUNIDAD
        public async Task ActualizarAsync(Comunidad comunidad)
        {
            _context.Comunidades.Update(comunidad);

            await _context.SaveChangesAsync();
        }

        // ELIMINAR COMUNIDAD (ELIMINACION LOGICA)
        public async Task EliminarAsync(int id)
        {
            var comunidad = await _context.Comunidades
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comunidad != null)
            {
                comunidad.Activa = false;

                await _context.SaveChangesAsync();
            }
        }
    }
}


