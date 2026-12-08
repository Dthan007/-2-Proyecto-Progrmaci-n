using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

namespace SistemaWebAdministrador.Servicios
{
    public class CorreoService
    {
        private readonly IConfiguration configuracion;

        public CorreoService(IConfiguration configuracion)
        {
            this.configuracion = configuracion;
        }

        public async Task EnviarContrasenaAsync(
            string correoDestino,
            string nombreUsuario,
            string contrasena)
        {
            string servidor = configuracion["Correo:Servidor"];
            int puerto = Convert.ToInt32(configuracion["Correo:Puerto"]);
            string correoRemitente = configuracion["Correo:CorreoRemitente"];
            string contrasenaAplicacion = configuracion["Correo:ContrasenaAplicacion"];
            string nombreRemitente = configuracion["Correo:NombreRemitente"];

            using (MailMessage mensaje = new MailMessage())
            {
                mensaje.From = new MailAddress(correoRemitente, nombreRemitente);
                mensaje.To.Add(correoDestino);
                mensaje.Subject = "Registro de usuario - Sistema de Ventas y Distribución";

                mensaje.Body =
                    $"Hola {nombreUsuario},\n\n" +
                    "Tu cuenta ha sido registrada correctamente en el Sistema de Ventas y Distribución.\n\n" +
                    $"Tu contraseña temporal es: {contrasena}\n\n" +
                    "Te recomendamos cambiarla después de iniciar sesión.\n\n" +
                    "Saludos,\nSistema de Ventas y Distribución";

                mensaje.IsBodyHtml = false;

                using (SmtpClient smtp = new SmtpClient(servidor, puerto))
                {
                    smtp.Credentials = new NetworkCredential(
                        correoRemitente,
                        contrasenaAplicacion
                    );

                    smtp.EnableSsl = true;

                    await smtp.SendMailAsync(mensaje);
                }
            }
        }
    }
}
