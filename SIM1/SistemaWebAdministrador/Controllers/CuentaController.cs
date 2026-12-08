
using Microsoft.AspNetCore.Mvc;
using SistemaWebAdministrador.Models;
using ServicioAutenticacion;
using BLL;

namespace SistemaWebAdministrador.Controllers
{
    public class CuentaController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            try
            {
                SolicitudLogin solicitud = new SolicitudLogin
                {
                    Usuario = Cifrado.Cifrar(modelo.Usuario.Trim()),
                    Contrasena = Cifrado.Cifrar(modelo.Contrasena),
                    Tipo = ""
                };

                AutenticacionServiceClient cliente = new AutenticacionServiceClient();

                RespuestaAutenticacion respuesta;

                try
                {
                    respuesta = cliente.AutenticarUsuario(solicitud);
                    cliente.Close();
                }
                catch
                {
                    cliente.Abort();
                    throw;
                }

                if (respuesta != null &&
                    respuesta.Resultado &&
                    respuesta.Tipo == 1) //Solo tipo 1 = administradores
                {
                    HttpContext.Session.SetString("IdUsuario", respuesta.Id);
                    HttpContext.Session.SetString("Usuario", modelo.Usuario.Trim());

                    return RedirectToAction("Index", "Home");                       //("Index", "Productos"); adm2      ---     //("Index", "Home");  Menu
                }

                ModelState.AddModelError(
                    string.Empty,
                    "Usuario y/o contraseña incorrectos"
                );

                return View(modelo);
            }
            catch
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No fue posible conectar con el servicio de autenticación."
                );

                return View(modelo);
            }
        }

    }
}
