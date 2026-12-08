using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServicioAutenticacion;
using System.Linq;
using System.Security.Cryptography;
using BLL;
using SistemaWebAdministrador.Models;
using SistemaWebAdministrador.Servicios;
using System;
using System.Threading.Tasks;

namespace SistemaWebAdministrador.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly CorreoService correoService;

        public UsuariosController(CorreoService correoService)
        {
            this.correoService = correoService;
        }

        // Validación de sesión
        public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("IdUsuario")))
            {
                context.Result = RedirectToAction("Login", "Cuenta");
                return;
            }

            base.OnActionExecuting(context);
        }

        public IActionResult Index()
        {
            return RedirectToAction("Consultar");
        }

        // Consultar todos los usuarios
        [HttpGet]
        public IActionResult Consultar(string buscar)
        {
            ViewBag.Buscar = buscar;

            AutenticacionServiceClient cliente = new AutenticacionServiceClient();

            try
            {
                var respuesta = cliente.ListarUsuarios();

                cliente.Close();

                if (respuesta.Resultado)
                {
                    var usuarios = respuesta.Usuarios ?? Array.Empty<DatosUsuarioListado>();

                    if (!string.IsNullOrWhiteSpace(buscar))
                    {
                        buscar = buscar.Trim();

                        usuarios = usuarios.Where(usuario =>
                            (usuario.Identificacion ?? "").Contains(buscar, StringComparison.OrdinalIgnoreCase) ||
                            (usuario.Nombre ?? "").Contains(buscar, StringComparison.OrdinalIgnoreCase) ||
                            (usuario.PrimerApellido ?? "").Contains(buscar, StringComparison.OrdinalIgnoreCase) ||
                            (usuario.SegundoApellido ?? "").Contains(buscar, StringComparison.OrdinalIgnoreCase) ||
                            (usuario.CorreoElectronico ?? "").Contains(buscar, StringComparison.OrdinalIgnoreCase)
                        ).ToArray();
                    }

                    return View("Index", usuarios);
                }

                TempData["Error"] = "Error al consultar usuarios. " + respuesta.Mensaje;

                return View("Index", respuesta.Usuarios);
            }
            catch (Exception ex)
            {
                cliente.Abort();

                TempData["Error"] = "Error al consultar usuarios: " + ex.Message;

                return View("Index");
            }
        }//fin consultar()


                       // Inactivar usuario
        /*
            Recibe la identificación del usuario.
            Solicita al servicio cambiar su estado a "inactivo".
            Muestra un mensaje según el resultado.
            Regresa al listado de usuarios.
         */
        [HttpPost]
        public IActionResult Inactivar(string identificacion)
        {
            AutenticacionServiceClient cliente = new AutenticacionServiceClient();

            try
            {
                SolicitudCambioEstado solicitud = new SolicitudCambioEstado
                {
                    Identificacion = identificacion,
                    Estado = "inactivo"
                };

                RespuestaServicio respuesta = cliente.CambiarEstadoUsuario(solicitud);

                cliente.Close();

                if (respuesta.Resultado)
                {
                    TempData["Mensaje"] = "Usuario inactivado correctamente.";
                    return RedirectToAction("Index");
                }

                TempData["Error"] = "Error al inactivar el usuario. " + respuesta.Mensaje;
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                cliente.Abort();

                TempData["Error"] = "Error al inactivar el usuario: " + ex.Message;

                return RedirectToAction("Index");
            }
        }//fin inactivar usuario


        [HttpGet]
        public IActionResult Nuevo()
        {
            return View(new RegistrarUsuarioViewModel());
        }

            /*
            Generar contraseña.
            Cifrar usuario y contraseña.
            Registrar en MongoDB mediante WCF.
            Si el registro funciona, enviar el correo mediante Gmail.
            Si Gmail falla, guardar temporalmente la contraseña en TempData.
           */

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Nuevo(RegistrarUsuarioViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            string contrasena = GenerarContrasena();

            SolicitudCrearUsuario solicitud = new SolicitudCrearUsuario
            {
                Identificacion = modelo.Identificacion.Trim(),
                Nombre = modelo.Nombre.Trim(),
                PrimerApellido = modelo.PrimerApellido.Trim(),
                SegundoApellido = modelo.SegundoApellido.Trim(),
                CorreoElectronico = modelo.CorreoElectronico.Trim(),
                Usuario = Cifrado.Cifrar(modelo.Usuario.Trim()),
                Contrasena = Cifrado.Cifrar(contrasena),
                Estado = "activo",
                Tipo = modelo.Tipo
            };

            AutenticacionServiceClient cliente = new AutenticacionServiceClient();

            try
            {
                RespuestaServicio respuesta = cliente.CrearUsuario(solicitud);

                cliente.Close();

                if (!respuesta.Resultado)
                {
                    ModelState.AddModelError("", respuesta.Mensaje);
                    return View(modelo);
                }
            }
            catch (Exception ex)
            {
                cliente.Abort();

                ModelState.AddModelError("", "Error al registrar el usuario: " + ex.Message);
                return View(modelo);
            }

            try
            {
                await correoService.EnviarContrasenaAsync(
                    modelo.CorreoElectronico,
                    modelo.Usuario,
                    contrasena
                );

                TempData["Mensaje"] = "Usuario registrado correctamente. Se envió la contraseña al correo electrónico indicado.";
            }
            catch (Exception)
            {
                TempData["Advertencia"] = "El usuario fue registrado, pero no se pudo enviar el correo. La contraseña temporal se muestra a continuación para que pueda comunicarla al usuario de forma segura.";

                TempData["ContrasenaTemporal"] = contrasena;
                TempData["UsuarioTemporal"] = modelo.Usuario;
            }

            return RedirectToAction("Index");
        }//fin Nuevo


        private string GenerarContrasena()
        {
            const string mayusculas = "ABCDEFGHJKLMNPQRSTUVWXYZ";
            const string minusculas = "abcdefghijkmnopqrstuvwxyz";
            const string numeros = "23456789";
            const string especiales = "!@#$%&*?";

            string todos = mayusculas + minusculas + numeros + especiales;

            char[] contrasena = new char[14];

            contrasena[0] = mayusculas[RandomNumberGenerator.GetInt32(mayusculas.Length)];
            contrasena[1] = minusculas[RandomNumberGenerator.GetInt32(minusculas.Length)];
            contrasena[2] = numeros[RandomNumberGenerator.GetInt32(numeros.Length)];
            contrasena[3] = especiales[RandomNumberGenerator.GetInt32(especiales.Length)];

            for (int i = 4; i < contrasena.Length; i++)
            {
                contrasena[i] = todos[RandomNumberGenerator.GetInt32(todos.Length)];
            }

            // Mezclar los caracteres para evitar un orden predecible.
            for (int i = contrasena.Length - 1; i > 0; i--)
            {
                int posicion = RandomNumberGenerator.GetInt32(i + 1);

                char temporal = contrasena[i];
                contrasena[i] = contrasena[posicion];
                contrasena[posicion] = temporal;
            }

            return new string(contrasena);
        }


    }
}
