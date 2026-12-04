using FindIt_Dominio.Constants;
using FindIt_Dominio.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Infraestructura.Data
{
    public class AdminSistemaSeeder
    {
        public static async Task SeedAdminSistemaAsync(
                    UserManager<Usuario> userManager,
                    IConfiguration configuration)
        {
            var nombre = configuration["AdminSistema:NombreCompleto"];
            var email = configuration["AdminSistema:Email"];
            var password = configuration["AdminSistema:Password"];

            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "Faltan los datos del AdministradorSistema en la configuración.");
            }

            email = email.Trim().ToLowerInvariant();

            var usuario = await userManager.FindByEmailAsync(email);

            if (usuario == null)
            {
                usuario = new Usuario
                {
                    UserName = email,
                    Email = email,
                    NombreCompleto = nombre.Trim(),
                    Institucion = "FindIt",
                    ComunidadId = null,
                    Activo = true,
                    AdministradorPendiente = false,
                    EmailConfirmed = true,
                    FechaRegistro = DateTime.UtcNow
                };

                var resultado = await userManager.CreateAsync(
                    usuario,
                    password);

                if (!resultado.Succeeded)
                {
                    var errores = string.Join(
                        ", ",
                        resultado.Errors.Select(e => e.Description));

                    throw new Exception(
                        $"No se pudo crear el AdministradorSistema: {errores}");
                }
            }

            if (!await userManager.IsInRoleAsync(
                usuario,
                Roles.AdministradorSistema))
            {
                var resultadoRol = await userManager.AddToRoleAsync(
                    usuario,
                    Roles.AdministradorSistema);

                if (!resultadoRol.Succeeded)
                {
                    var errores = string.Join(
                        ", ",
                        resultadoRol.Errors.Select(e => e.Description));

                    throw new Exception(
                        $"No se pudo asignar el rol AdministradorSistema: {errores}");
                }
            }
        }
    }
}
