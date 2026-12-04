using FindIt_Dominio.Constants;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Infraestructura.Data
{
    public static class RoleSeeder
    {
        public static async Task SeedRolesAsync(
            RoleManager<IdentityRole> roleManager)
        {
            string[] roles =
            {
                Roles.Alumno,
                Roles.AdministradorUniversidad,
                Roles.AdministradorSistema
            };

            foreach (var role in roles)
            {
                bool existe = await roleManager.RoleExistsAsync(role);

                if (!existe)
                {
                    var resultado = await roleManager.CreateAsync(
                        new IdentityRole(role)
                    );

                    if (!resultado.Succeeded)
                    {
                        var errores = string.Join(
                            ", ",
                            resultado.Errors.Select(e => e.Description)
                        );

                        throw new Exception(
                            $"Error al crear el rol {role}: {errores}"
                        );
                    }
                }
            }
        }
    }
}
