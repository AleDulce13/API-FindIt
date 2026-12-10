using FindIt_Aplicacion.DTOs.Auth;
using FindIt_Aplicacion.Services;
using FindIt_Dominio.Constants;
using FindIt_Dominio.Entities;
using FindIt_Infraestructura.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace FindItAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<Usuario> _userManager;
        private readonly SignInManager<Usuario> _signInManager;
        private readonly FindItDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;

        public AuthController(
            UserManager<Usuario> userManager,
            SignInManager<Usuario> signInManager,
            FindItDbContext context,
            IConfiguration configuration,
            IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _configuration = configuration;
            _emailService = emailService;
        }


        // REGISTRO DE ADMINISTRADORES DE UNIVERSIDAD

        [HttpPost("registro-admin")]
        public async Task<IActionResult> RegistroAdmin(
            [FromBody] RegistroAdminDto dto)
        {
            // NORMALIZAR CORREO
            var correo = dto.Email.Trim().ToLowerInvariant();

            // COMPROBAR SI EL CORREO YA ESTÁ REGISTRADO
            var usuarioExistente =
                await _userManager.FindByEmailAsync(correo);

            if (usuarioExistente != null)
            {
                return BadRequest(new
                {
                    mensaje = "Este correo ya está registrado."
                });
            }

            // GENERAR CÓDIGO DE VERIFICACIÓN
            string codigo = RandomNumberGenerator
                .GetInt32(100000, 1000000)
                .ToString();

            string codigoHash = CalcularHash(codigo);

            // CREAR CUENTA DEL ADMINISTRADOR
            var usuario = new Usuario
            {
                UserName = correo,
                Email = correo,
                NombreCompleto = dto.NombreCompleto.Trim(),
                Institucion = dto.Institucion.Trim(),

                ComunidadId = null,

                FechaRegistro = DateTime.UtcNow,

                // CUENTA ACTIVA SIN AUTORIZACIÓN DEL SISTEMA
                Activo = true,
                AdministradorPendiente = false,

                // VERIFICACIÓN DE CORREO
                EmailConfirmed = false,
                CodigoVerificacionHash = codigoHash,
                CodigoVerificacionExpira =
                    DateTime.UtcNow.AddMinutes(10)
            };

            var resultado = await _userManager.CreateAsync(
                usuario,
                dto.Password
            );

            if (!resultado.Succeeded)
            {
                return BadRequest(new
                {
                    mensaje = "No fue posible registrar al administrador.",
                    errores = resultado.Errors.Select(e => e.Description)
                });
            }

            // ASIGNAR ROL DE ADMINISTRADOR UNIVERSITARIO
            var resultadoRol = await _userManager.AddToRoleAsync(
                usuario,
                Roles.AdministradorUniversidad
            );

            if (!resultadoRol.Succeeded)
            {
                await _userManager.DeleteAsync(usuario);

                return StatusCode(500, new
                {
                    mensaje = "No fue posible asignar el rol de administrador.",
                    errores = resultadoRol.Errors.Select(e => e.Description)
                });
            }

            // ENVIAR CÓDIGO DE VERIFICACIÓN (O MODO DESARROLLO SI NO HAY CLAVES DE RESEND)
            string? codigoDemo = null;
            var tieneResend = !string.IsNullOrWhiteSpace(_configuration["EmailSettings:ApiKey"]) &&
                              !string.IsNullOrWhiteSpace(_configuration["EmailSettings:Correo"]);

            if (tieneResend)
            {
                try
                {
                    await _emailService.EnviarCodigoVerificacionAsync(
                        correo,
                        codigo
                    );
                }
                catch
                {
                    await _userManager.DeleteAsync(usuario);

                    return StatusCode(500, new
                    {
                        mensaje = "No fue posible enviar el correo de verificación. Intenta registrarte nuevamente."
                    });
                }
            }
            else
            {
                codigoDemo = codigo;
                Console.WriteLine($"[FindIt DEV] Código de verificación para {correo}: {codigo}");
            }

            return Ok(new
            {
                mensaje = codigoDemo == null
                    ? "Registro realizado correctamente. Revisa tu correo e introduce el código de verificación para activar tu cuenta."
                    : "Registro realizado en modo desarrollo. Usa el código mostrado para verificar tu cuenta.",
                usuarioId = usuario.Id,
                email = usuario.Email,
                requiereVerificacion = true,
                requiereAutorizacion = false,
                codigoDemo
            });
        }


        // REGISTRO DE ALUMNOS

        [HttpPost("registro-alumno")]
        public async Task<IActionResult> RegistroAlumno(
            [FromBody] RegistroAlumnoDto dto)
        {
            var comunidad = await _context.Comunidades
                .FirstOrDefaultAsync(c =>
                    c.Id == dto.ComunidadId && c.Activa);

            if (comunidad == null)
            {
                return BadRequest(new
                {
                    mensaje = "La comunidad no existe o no está activa."
                });
            }

            // VALIDAR DOMINIO DEL CORREO

            var dominio = comunidad.DominioCorreo
                .Trim()
                .TrimStart('@')
                .ToLowerInvariant();

            var correo = dto.Email.Trim().ToLowerInvariant();

            var partesCorreo = correo.Split('@');

            if (partesCorreo.Length != 2 ||
                partesCorreo[1] != dominio)
            {
                return BadRequest(new
                {
                    mensaje = "Debes utilizar un correo institucional válido."
                });
            }

            // COMPROBAR SI EL CORREO YA ESTÁ REGISTRADO

            var usuarioExistente =
                await _userManager.FindByEmailAsync(correo);

            if (usuarioExistente != null)
            {
                return BadRequest(new
                {
                    mensaje = "Este correo ya está registrado."
                });
            }

            // GENERAR CÓDIGO DE 6 DÍGITOS

            string codigo = RandomNumberGenerator
                .GetInt32(100000, 1000000)
                .ToString();

            string codigoHash = CalcularHash(codigo);

            // CREAR USUARIO

            var usuario = new Usuario
            {
                UserName = correo,
                Email = correo,
                NombreCompleto = dto.NombreCompleto.Trim(),
                ComunidadId = comunidad.Id,
                FechaRegistro = DateTime.UtcNow,
                Activo = true,
                EmailConfirmed = false,
                CodigoVerificacionHash = codigoHash,
                CodigoVerificacionExpira = DateTime.UtcNow.AddMinutes(10)
            };

            var resultado = await _userManager.CreateAsync(
                usuario,
                dto.Password
            );

            if (!resultado.Succeeded)
            {
                return BadRequest(new
                {
                    mensaje = "No fue posible registrar al usuario.",
                    errores = resultado.Errors.Select(e => e.Description)
                });
            }

            // ASIGNAR ROL DE ALUMNO

            var resultadoRol = await _userManager.AddToRoleAsync(
                usuario,
                Roles.Alumno
            );

            if (!resultadoRol.Succeeded)
            {
                await _userManager.DeleteAsync(usuario);

                return StatusCode(500, new
                {
                    mensaje = "No fue posible asignar el rol de alumno.",
                    errores = resultadoRol.Errors.Select(e => e.Description)
                });
            }

            // ENVIAR CÓDIGO POR CORREO (O MODO DESARROLLO SI NO HAY CLAVES DE RESEND)
            string? codigoDemo = null;
            var tieneResend = !string.IsNullOrWhiteSpace(_configuration["EmailSettings:ApiKey"]) &&
                              !string.IsNullOrWhiteSpace(_configuration["EmailSettings:Correo"]);

            if (tieneResend)
            {
                try
                {
                    await _emailService.EnviarCodigoVerificacionAsync(
                        correo,
                        codigo
                    );
                }
                catch
                {
                    await _userManager.DeleteAsync(usuario);

                    return StatusCode(500, new
                    {
                        mensaje = "No fue posible enviar el correo de verificación. Intenta registrarte nuevamente."
                    });
                }
            }
            else
            {
                codigoDemo = codigo;
                Console.WriteLine($"[FindIt DEV] Código de verificación para {correo}: {codigo}");
            }

            return Ok(new
            {
                mensaje = codigoDemo == null
                    ? "Registro realizado. Revisa tu correo e introduce el código de verificación."
                    : "Registro realizado en modo desarrollo. Usa el código mostrado para verificar tu cuenta.",
                usuarioId = usuario.Id,
                email = usuario.Email,
                requiereVerificacion = true,
                codigoDemo
            });
        }

        // VERIFICAR CORREO ELECTRÓNICO

        [HttpPost("verificar-correo")]
        public async Task<IActionResult> VerificarCorreo(
            [FromBody] VerificarCorreoDto dto)
        {
            var correo = dto.Email.Trim().ToLowerInvariant();

            var usuario = await _userManager.FindByEmailAsync(correo);

            if (usuario == null)
            {
                return BadRequest(new
                {
                    mensaje = "No se encontró una cuenta con ese correo."
                });
            }

            if (usuario.EmailConfirmed)
            {
                return BadRequest(new
                {
                    mensaje = "El correo ya se encuentra verificado."
                });
            }

            // COMPROBAR QUE EXISTA UN CÓDIGO VIGENTE

            if (string.IsNullOrEmpty(usuario.CodigoVerificacionHash) ||
                usuario.CodigoVerificacionExpira == null ||
                usuario.CodigoVerificacionExpira <= DateTime.UtcNow)
            {
                return BadRequest(new
                {
                    mensaje = "El código ha expirado. Es necesario solicitar uno nuevo."
                });
            }

            // COMPARAR EL HASH DEL CÓDIGO

            string codigoHash = CalcularHash(dto.Codigo);

            byte[] hashGuardado = Convert.FromHexString(
                usuario.CodigoVerificacionHash
            );

            byte[] hashRecibido = Convert.FromHexString(codigoHash);

            if (!CryptographicOperations.FixedTimeEquals(
                hashGuardado,
                hashRecibido))
            {
                return BadRequest(new
                {
                    mensaje = "El código de verificación es incorrecto."
                });
            }

            // CONFIRMAR CORREO

            usuario.EmailConfirmed = true;
            usuario.CodigoVerificacionHash = null;
            usuario.CodigoVerificacionExpira = null;

            var resultado = await _userManager.UpdateAsync(usuario);

            if (!resultado.Succeeded)
            {
                return StatusCode(500, new
                {
                    mensaje = "No fue posible confirmar el correo."
                });
            }

            return Ok(new
            {
                mensaje = "¡Correo verificado correctamente! Ya puedes iniciar sesión."
            });
        }


        // INICIO DE SESIÓN

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginDto dto)
        {
            var correo = dto.Email.Trim().ToLowerInvariant();

            var usuario = await _userManager.FindByEmailAsync(correo);

            if (usuario == null)
            {
                return Unauthorized(new
                {
                    mensaje = "Correo o contraseña incorrectos."
                });
            }

            // VALIDAR CONTRASEÑA
            var resultado = await _signInManager.CheckPasswordSignInAsync(
                usuario,
                dto.Password,
                lockoutOnFailure: true
            );

            if (!resultado.Succeeded)
            {
                return Unauthorized(new
                {
                    mensaje = "Correo o contraseña incorrectos."
                });
            }

            // VALIDAR VERIFICACIÓN DEL CORREO
            if (!usuario.EmailConfirmed)
            {
                return StatusCode(403, new
                {
                    mensaje = "Debes verificar tu correo electrónico antes de iniciar sesión."
                });
            }

            // VALIDAR ESTADO DE LA CUENTA
            if (!usuario.Activo)
            {
                return Unauthorized(new
                {
                    mensaje = "Tu cuenta se encuentra desactivada. Contacta al administrador."
                });
            }

            // OBTENER ROLES
            var roles = await _userManager.GetRolesAsync(usuario);

            if (!roles.Any())
            {
                return Unauthorized(new
                {
                    mensaje = "El usuario no tiene un rol asignado."
                });
            }

            // VALIDACIONES PARA ALUMNOS
            if (roles.Contains(Roles.Alumno))
            {
                if (dto.ComunidadId == null)
                {
                    return BadRequest(new
                    {
                        mensaje = "Debes seleccionar una comunidad."
                    });
                }

                if (usuario.ComunidadId != dto.ComunidadId)
                {
                    return Unauthorized(new
                    {
                        mensaje = "No perteneces a la comunidad seleccionada."
                    });
                }

                var comunidad = await _context.Comunidades
                    .FirstOrDefaultAsync(c =>
                        c.Id == usuario.ComunidadId && c.Activa);

                if (comunidad == null)
                {
                    return Unauthorized(new
                    {
                        mensaje = "La comunidad no está disponible."
                    });
                }
            }
            // VALIDACIONES PARA ADMINISTRADORES INSTITUCIONALES
            else if (roles.Contains(Roles.AdministradorUniversidad))
            {
                if (usuario.ComunidadId.HasValue)
                {
                    var comunidad = await _context.Comunidades
                        .FirstOrDefaultAsync(c =>
                            c.Id == usuario.ComunidadId && c.Activa);

                    if (comunidad == null)
                    {
                        return Unauthorized(new
                        {
                            mensaje = "La comunidad del administrador no está disponible."
                        });
                    }
                }
            }
            // ADMINISTRADOR DEL SISTEMA
            else if (roles.Contains(Roles.AdministradorSistema))
            {
                // NO NECESITA PERTENECER A UNA COMUNIDAD.
            }
            else
            {
                return Unauthorized(new
                {
                    mensaje = "El usuario no tiene un rol autorizado para iniciar sesión."
                });
            }

            // GENERAR TOKEN JWT
            var token = GenerarToken(usuario, roles);

            return Ok(new AuthResponseDto
            {
                Token = token,
                UsuarioId = usuario.Id,
                NombreCompleto = usuario.NombreCompleto,
                Email = usuario.Email!,
                Rol = roles.First(),
                ComunidadId = usuario.ComunidadId
            });
        }


        // CALCULAR HASH DEL CÓDIGO

        private static string CalcularHash(string codigo)
        {
            byte[] bytes = SHA256.HashData(
                Encoding.UTF8.GetBytes(codigo)
            );

            return Convert.ToHexString(bytes);
        }


        // GENERAR TOKEN JWT

        private string GenerarToken(
            Usuario usuario,
            IList<string> roles)
        {
            var key = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException(
                    "No se encontró la clave JWT."
                );

            var issuer = _configuration["Jwt:Issuer"]
                ?? throw new InvalidOperationException(
                    "No se encontró Jwt:Issuer."
                );

            var audience = _configuration["Jwt:Audience"]
                ?? throw new InvalidOperationException(
                    "No se encontró Jwt:Audience."
                );

            var expiration = _configuration["Jwt:ExpirationMinutes"]
                ?? throw new InvalidOperationException(
                    "No se encontró Jwt:ExpirationMinutes."
                );

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, usuario.Id),
        new Claim(ClaimTypes.Name, usuario.NombreCompleto),
        new Claim(ClaimTypes.Email, usuario.Email!)
    };

            // AGREGAR ComunidadId SOLAMENTE SI EXISTE
            if (usuario.ComunidadId.HasValue)
            {
                claims.Add(new Claim(
                    "ComunidadId",
                    usuario.ComunidadId.Value.ToString()
                ));
            }

            foreach (var rol in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, rol));
            }

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key)
            );

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256
            );

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    Convert.ToDouble(expiration)
                ),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
    }
}