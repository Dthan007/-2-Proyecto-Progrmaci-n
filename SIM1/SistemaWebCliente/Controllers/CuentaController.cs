
using Microsoft.AspNetCore.Mvc;
using SistemaWebClientes.Models;
using Sistema_de_Ventas_y_Distribución;
using ServicioAutenticacion;
using BLL;
using System.Linq;
using System.Collections.Generic;

namespace SistemaWebCliente.Controllers
{
    public class CuentaController : Controller
    {
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel modelo, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ReturnUrl = returnUrl;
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

                RespuestaAutenticacion respuesta =
                    ClienteAutenticacion.AutenticarUsuario(solicitud);

                if (respuesta != null && respuesta.Resultado)
                {
                    if (respuesta.Tipo != 2)
                    {
                        ModelState.AddModelError("", "Esta plataforma es exclusiva para clientes.");
                        ViewBag.ReturnUrl = returnUrl;
                        return View(modelo);
                    }

                    HttpContext.Session.SetString("IdUsuario", respuesta.Id);
                    HttpContext.Session.SetString("Usuario", modelo.Usuario.Trim());

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }

                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", respuesta?.Mensaje ?? "No se pudo iniciar sesión.");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Ocurrió un error al intentar iniciar sesión.");
            }

            ViewBag.ReturnUrl = returnUrl;
            return View(modelo);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Index", "Home");
        }


        [HttpGet]
        public IActionResult Registro()
        {
            return View(new RegistroViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Registro(RegistroViewModel modelo) //registrar
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            try
            {
                if (!ValidacionesUsuario.EsIdentificacionValida(modelo.Identificacion))
                {
                    ModelState.AddModelError("Identificacion", "La identificación debe contener solamente números.");
                }

                if (!ValidacionesUsuario.EsNombreValido(modelo.Nombre))
                {
                    ModelState.AddModelError("Nombre", "El nombre no puede contener números.");
                }

                if (!ValidacionesUsuario.EsNombreValido(modelo.PrimerApellido))
                {
                    ModelState.AddModelError("PrimerApellido", "El primer apellido no puede contener números.");
                }

                if (!ValidacionesUsuario.EsNombreValido(modelo.SegundoApellido))
                {
                    ModelState.AddModelError("SegundoApellido", "El segundo apellido no puede contener números.");
                }

                if (!ValidacionesUsuario.EsCorreoValido(modelo.CorreoElectronico))
                {
                    ModelState.AddModelError("CorreoElectronico", "El correo electrónico no es válido.");
                }

                if (!ValidacionesUsuario.EsUsuarioValido(modelo.Usuario))
                {
                    ModelState.AddModelError("Usuario", "Debe ingresar un usuario válido.");
                }

                if (!ValidacionesUsuario.EsContrasenaValida(modelo.Contrasena))
                {
                    ModelState.AddModelError("Contrasena", "La contraseña debe tener exactamente 14 caracteres e incluir mayúsculas, minúsculas, números y caracteres especiales.");
                }

                if (!ModelState.IsValid)
                {
                    return View(modelo);
                }

                SolicitudCrearUsuario solicitud = new SolicitudCrearUsuario
                {
                    Identificacion = modelo.Identificacion.Trim(),
                    Nombre = modelo.Nombre.Trim(),
                    PrimerApellido = modelo.PrimerApellido.Trim(),
                    SegundoApellido = modelo.SegundoApellido.Trim(),
                    CorreoElectronico = modelo.CorreoElectronico.Trim(),
                    Usuario = Cifrado.Cifrar(modelo.Usuario.Trim()),
                    Contrasena = Cifrado.Cifrar(modelo.Contrasena),
                    Estado = "activo",
                    Tipo = "2"
                };

                RespuestaServicio respuesta = ClienteAutenticacion.CrearUsuario(solicitud);

                if (respuesta != null && respuesta.Resultado)
                {
                    TempData["MensajeRegistro"] = "La cuenta se creó correctamente. Ya puedes iniciar sesión.";
                    return RedirectToAction("Login");
                }

                ModelState.AddModelError("", respuesta?.Mensaje ?? "No se pudo registrar el cliente.");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Ocurrió un error al intentar registrar la cuenta.");
            }

            return View(modelo);
        }


        [HttpGet]
        [ClienteAutorizado]
        public IActionResult Editar() //editar
        {
            try
            {
                string identificacion = HttpContext.Session.GetString("IdUsuario");

                if (string.IsNullOrEmpty(identificacion))
                {
                    return RedirectToAction("Login");
                }

                var respuesta = ClienteAutenticacion.ObtenerUsuarioPorIdentificacion(identificacion);

                if (respuesta == null || !respuesta.Resultado || respuesta.Usuario == null)
                {
                    TempData["ErrorPerfil"] = respuesta?.Mensaje ?? "No se pudieron cargar los datos del cliente.";
                    return RedirectToAction("Index", "Home");
                }

                EditarClienteViewModel modelo = new EditarClienteViewModel
                {
                    Identificacion = respuesta.Usuario.Identificacion,
                    Nombre = respuesta.Usuario.Nombre,
                    PrimerApellido = respuesta.Usuario.PrimerApellido,
                    SegundoApellido = respuesta.Usuario.SegundoApellido,
                    CorreoElectronico = respuesta.Usuario.CorreoElectronico,
                    Usuario = respuesta.Usuario.Usuario
                };

                return View(modelo);
            }
            catch (Exception)
            {
                TempData["ErrorPerfil"] = "Ocurrió un error al consultar los datos del cliente.";
                return RedirectToAction("Index", "Home");
            }
        }//fin get editar


        [HttpPost]
        [ValidateAntiForgeryToken]
        [ClienteAutorizado]
        public IActionResult Editar(EditarClienteViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            try
            {
                if (!ValidacionesUsuario.EsNombreValido(modelo.Nombre))
                {
                    ModelState.AddModelError("Nombre", "El nombre no puede contener números.");
                }

                if (!ValidacionesUsuario.EsNombreValido(modelo.PrimerApellido))
                {
                    ModelState.AddModelError("PrimerApellido", "El primer apellido no puede contener números.");
                }

                if (!ValidacionesUsuario.EsNombreValido(modelo.SegundoApellido))
                {
                    ModelState.AddModelError("SegundoApellido", "El segundo apellido no puede contener números.");
                }

                if (!ValidacionesUsuario.EsCorreoValido(modelo.CorreoElectronico))
                {
                    ModelState.AddModelError("CorreoElectronico", "El correo electrónico no es válido.");
                }

                if (!ValidacionesUsuario.EsUsuarioValido(modelo.Usuario))
                {
                    ModelState.AddModelError("Usuario", "Debe ingresar un usuario válido.");
                }

                if (!string.IsNullOrWhiteSpace(modelo.Contrasena) &&
                    !ValidacionesUsuario.EsContrasenaValida(modelo.Contrasena))
                {
                    ModelState.AddModelError("Contrasena", "La contraseña debe tener exactamente 14 caracteres e incluir mayúsculas, minúsculas, números y caracteres especiales.");
                }

                if (!ModelState.IsValid)
                {
                    return View(modelo);
                }

                DatosUsuario solicitud = new DatosUsuario
                {
                    Identificacion = modelo.Identificacion,
                    Nombre = modelo.Nombre.Trim(),
                    PrimerApellido = modelo.PrimerApellido.Trim(),
                    SegundoApellido = modelo.SegundoApellido.Trim(),
                    CorreoElectronico = modelo.CorreoElectronico.Trim(),
                    Usuario = Cifrado.Cifrar(modelo.Usuario.Trim()),
                    Contrasena = string.IsNullOrWhiteSpace(modelo.Contrasena)
                        ? ""
                        : Cifrado.Cifrar(modelo.Contrasena)
                };

                RespuestaServicio respuesta = ClienteAutenticacion.ModificarUsuario(solicitud);

                if (respuesta != null && respuesta.Resultado)
                {
                    HttpContext.Session.SetString("Usuario", modelo.Usuario.Trim());

                    TempData["MensajePerfil"] = "Los datos del perfil se actualizaron correctamente.";

                    return RedirectToAction("Editar");
                }

                ModelState.AddModelError("", respuesta?.Mensaje ?? "No se pudieron actualizar los datos.");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Ocurrió un error al actualizar el perfil.");
            }

            return View(modelo);
        }//fin post editar

        [HttpGet]
        [ClienteAutorizado]
        public IActionResult Historial()
        {
               /*
                Comprueba que el cliente tenga una sesión activa.
                Obtiene su identificación desde Session.
                Consulta sus compras mediante ClienteConsultasVerificador.
                Guarda los resultados en HistorialComprasViewModel.
                Si ocurre un error o no hay compras, prepara un mensaje para la vista.
                */
            try
            {
                string identificacion = HttpContext.Session.GetString("IdUsuario");

                if (string.IsNullOrEmpty(identificacion))
                {
                    return RedirectToAction("Login");
                }

                var respuesta = ClienteConsultasVerificador
                    .ConsultarComprasCliente(identificacion);

                HistorialComprasViewModel modelo = new HistorialComprasViewModel
                {
                    Compras = respuesta?.Compras?.ToList()
                        ?? new List<ServicioConsultasVerificador.CompraConsulta>()
                };

                if (respuesta == null || !respuesta.Resultado)
                {
                    ViewBag.Mensaje = respuesta?.Mensaje
                        ?? "No se pudo consultar el historial de compras.";
                }

                return View(modelo);
            }
            catch (Exception)
            {
                ViewBag.Mensaje = "Ocurrió un error al consultar el historial de compras.";

                return View(new HistorialComprasViewModel());
            }
        }//fin historial

        [HttpGet]
        [ClienteAutorizado]
        public IActionResult DetalleCompra(string numeroCompra)
        {
            try
            {
                if (string.IsNullOrEmpty(numeroCompra))
                {
                    return RedirectToAction("Historial");
                }

                string identificacion = HttpContext.Session.GetString("IdUsuario");

                if (string.IsNullOrEmpty(identificacion))
                {
                    return RedirectToAction("Login");
                }

                var compras = ClienteConsultasVerificador
                    .ConsultarComprasCliente(identificacion);

                bool compraPerteneceAlCliente = compras?.Compras != null &&
                    compras.Compras.Any(c => c.NumeroCompra == numeroCompra);

                if (!compraPerteneceAlCliente)
                {
                    TempData["ErrorHistorial"] = "La compra solicitada no pertenece a tu cuenta.";
                    return RedirectToAction("Historial");
                }

                var respuesta = ClienteConsultasVerificador
                    .ConsultarDetalleCompra(numeroCompra);

                DetalleCompraViewModel modelo = new DetalleCompraViewModel
                {
                    NumeroCompra = numeroCompra,
                    Productos = respuesta?.Productos?.ToList()
                        ?? new List<ServicioConsultasVerificador.ProductoCompraConsulta>()
                };

                if (respuesta == null || !respuesta.Resultado)
                {
                    ViewBag.Mensaje = respuesta?.Mensaje
                        ?? "No se pudo consultar el detalle de la compra.";
                }

                return View(modelo);
            }
            catch (Exception)
            {
                TempData["ErrorHistorial"] = "Ocurrió un error al consultar el detalle de la compra.";
                return RedirectToAction("Historial");
            }
        }//fin get Detalle compra
    }
}
