using FindIt_Dominio.Constants;
using FindIt_Dominio.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace FindIt_Infraestructura.Data
{
    /// <summary>
    /// Crea la comunidad inicial (Comunidad UTS) y una cuenta de alumno verificada de prueba
    /// si todavía no existen en la base de datos.
    /// </summary>
    public static class ComunidadSeeder
    {
        public static async Task SeedComunidadInicialAsync(
            FindItDbContext context,
            UserManager<Usuario> userManager)
        {
            var comunidad = await context.Comunidades.FirstOrDefaultAsync(c => c.Activa);

            if (comunidad == null)
            {
                comunidad = new Comunidad
                {
                    Nombre = "Comunidad UTS",
                    Institucion = "Universidad Tecnológica de Salamanca",
                    DominioCorreo = "correcaminos.uts.edu.mx",
                    Ubicacion = "Campus UTS",
                    Latitud = 20.5739,
                    Longitud = -101.2016,
                    Descripcion = "Objetos perdidos y encontrados del campus",
                    Activa = true
                };

                context.Comunidades.Add(comunidad);
                await context.SaveChangesAsync();
            }

            // Cuenta de alumno verificada de prueba para poder iniciar sesión y probar reportes al instante
            const string emailAlumno = "5323100074@correcaminos.uts.edu.mx";
            var alumno = await userManager.FindByEmailAsync(emailAlumno);

            if (alumno == null)
            {
                alumno = new Usuario
                {
                    UserName = emailAlumno,
                    Email = emailAlumno,
                    NombreCompleto = "Alumno Demo",
                    Institucion = comunidad.Institucion,
                    ComunidadId = comunidad.Id,
                    FechaRegistro = DateTime.UtcNow,
                    Activo = true,
                    EmailConfirmed = true
                };

                var res = await userManager.CreateAsync(alumno, "Dulce_13");
                if (res.Succeeded)
                {
                    await userManager.AddToRoleAsync(alumno, Roles.Alumno);
                }
            }
            else if (alumno.ComunidadId == null)
            {
                alumno.ComunidadId = comunidad.Id;
                alumno.EmailConfirmed = true;
                await userManager.UpdateAsync(alumno);
                if (!await userManager.IsInRoleAsync(alumno, Roles.Alumno))
                {
                    await userManager.AddToRoleAsync(alumno, Roles.Alumno);
                }
            }
        }
    }
}
