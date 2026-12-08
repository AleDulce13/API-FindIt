using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using FindIt_Aplicacion.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindIt_Infraestructura.Services
{
    public class CloudinaryStorageService : IAlmacenamientoArchivos
    {
        private readonly Cloudinary _cloudinary;

        public CloudinaryStorageService(IConfiguration configuration)
        {
            var cloudName = configuration["Cloudinary:CloudName"];
            var apiKey = configuration["Cloudinary:ApiKey"];
            var apiSecret = configuration["Cloudinary:ApiSecret"];

            if (string.IsNullOrWhiteSpace(cloudName) ||
                string.IsNullOrWhiteSpace(apiKey) ||
                string.IsNullOrWhiteSpace(apiSecret))
            {
                throw new InvalidOperationException(
                    "Faltan las credenciales de Cloudinary."
                );
            }

            var account = new Account(
                cloudName,
                apiKey,
                apiSecret
            );

            _cloudinary = new Cloudinary(account)
            {
                Api =
                {
                    Secure = true
                }
            };
        }

        public async Task<string> SubirImagenAsync(
            Stream archivo,
            string nombreArchivo,
            string carpeta)
        {
            var parametros = new ImageUploadParams
            {
                File = new FileDescription(nombreArchivo, archivo),
                Folder = carpeta == "reportes"
                    ? "findit/reportes"
                    : $"findit/comunidades/{carpeta}"
            };

            var resultado = await _cloudinary.UploadAsync(parametros);

            if (resultado.Error != null)
            {
                throw new InvalidOperationException(
                    $"Error al subir imagen: {resultado.Error.Message}"
                );
            }

            return resultado.SecureUrl.ToString();
        }

        public async Task EliminarImagenAsync(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return;

            var uri = new Uri(url);
            var ruta = uri.AbsolutePath;

            // Obtener la parte posterior a /upload/
            var partes = ruta.Split(
                "/upload/",
                StringSplitOptions.RemoveEmptyEntries
            );

            if (partes.Length < 2)
                return;

            var publicIdConVersion = partes[1];

            // Quitar la versión de Cloudinary (por ejemplo, v123456/)
            var segmentos = publicIdConVersion.Split('/');

            if (segmentos.Length > 1 &&
                segmentos[0].StartsWith("v") &&
                long.TryParse(segmentos[0].Substring(1), out _))
            {
                publicIdConVersion = string.Join(
                    "/",
                    segmentos.Skip(1)
                );
            }

            // Quitar la extensión
            var publicId = Path.ChangeExtension(
                publicIdConVersion,
                null
            );

            var resultado = await _cloudinary.DestroyAsync(
                new DeletionParams(publicId)
            );

            if (resultado.Result != "ok" &&
                resultado.Result != "not found")
            {
                throw new InvalidOperationException(
                    $"No se pudo eliminar la imagen de Cloudinary: {resultado.Result}"
                );
            }
        }
    }
}

