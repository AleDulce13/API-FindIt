using FindIt_Aplicacion.Services;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Infraestructura.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task EnviarCodigoVerificacionAsync(
            string correo,
            string codigo)
        {
            string correoEmisor = _configuration[
                "EmailSettings:Correo"];

            string password = _configuration[
                "EmailSettings:PasswordAplicacion"];

            if (string.IsNullOrWhiteSpace(correoEmisor))
                throw new Exception(
                    "No se encontró EmailSettings:Correo en la configuración.");

            if (string.IsNullOrWhiteSpace(password))
                throw new Exception(
                    "No se encontró EmailSettings:PasswordAplicacion en la configuración.");

            try
            {
                using var mensaje = new MailMessage();

                mensaje.From = new MailAddress(correoEmisor);
                mensaje.To.Add(correo);
                mensaje.Subject = "Código de verificación - FindIt";

                mensaje.Body = $@"
                    <h2>Bienvenido a FindIt</h2>
                    <p>Tu código de verificación es:</p>
                    <h1>{codigo}</h1>
                    <p>Este código es válido durante 10 minutos.</p>";

                mensaje.IsBodyHtml = true;

                using var smtp = new SmtpClient(
                    "smtp.gmail.com", 587);

                smtp.Credentials = new NetworkCredential(
                    correoEmisor,
                    password.Trim()
                );

                smtp.EnableSsl = true;
                smtp.Timeout = 30000;

                await smtp.SendMailAsync(mensaje);
            }
            catch (SmtpException ex)
            {
                Console.WriteLine(
                    $"ERROR SMTP: {ex}");

                throw new Exception(
                    $"Error de Gmail SMTP: {ex.Message}", ex);
            }
        }
    }
}