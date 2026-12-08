using FindIt_Aplicacion.Services;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Infraestructura.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public EmailService(
            IConfiguration configuration,
            HttpClient httpClient)
        {
            _configuration = configuration;
            _httpClient = httpClient;
        }

        public async Task EnviarCodigoVerificacionAsync(
            string correo,
            string codigo)
        {
            string apiKey = _configuration[
                "EmailSettings:ApiKey"];

            string correoEmisor = _configuration[
                "EmailSettings:Correo"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new Exception(
                    "No se encontró EmailSettings:ApiKey.");
            }

            if (string.IsNullOrWhiteSpace(correoEmisor))
            {
                throw new Exception(
                    "No se encontró EmailSettings:Correo.");
            }

            try
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        apiKey.Trim());

                var mensaje = new
                {
                    from = $"FindIt <{correoEmisor}>",
                    to = new[] { correo },
                    subject = "Código de verificación - FindIt",
                    html = $@"
                        <div style='font-family: Arial, sans-serif;
                                    padding: 20px;
                                    text-align: center;'>
                            <h2>¡Bienvenido a FindIt!</h2>

                            <p>Tu código de verificación es:</p>

                            <h1 style='color: #5b5bd6;
                                       letter-spacing: 8px;'>
                                {System.Net.WebUtility.HtmlEncode(codigo)}
                            </h1>

                            <p>
                                Este código es válido durante
                                10 minutos.
                            </p>

                            <p>Gracias por utilizar FindIt.</p>
                        </div>"
                };

                var respuesta = await _httpClient.PostAsJsonAsync(
                    "https://api.resend.com/emails",
                    mensaje);

                if (!respuesta.IsSuccessStatusCode)
                {
                    string error = await respuesta.Content.ReadAsStringAsync();

                    Console.WriteLine(
                        $"ERROR RESEND: {respuesta.StatusCode} - {error}");

                    throw new Exception(
                        $"Resend rechazó el envío del correo: {error}");
                }

                Console.WriteLine(
                    $"Correo de verificación enviado correctamente a {correo}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"ERROR AL ENVIAR CORREO CON RESEND: {ex}");

                throw;
            }
        }
    }
}