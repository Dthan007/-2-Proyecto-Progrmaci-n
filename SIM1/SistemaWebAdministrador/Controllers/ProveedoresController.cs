using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServicioProveedor;
using System.Text.RegularExpressions;

namespace SistemaWebAdministrador.Controllers
{
    public class ProveedoresController : Controller
    {
        public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context) //Validacion de sesion - Si no hay sesion iniciada redirige al login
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

        // MOSTRAR FORMULARIO PARA NUEVO PROVEEDOR
        [HttpGet]
        public IActionResult Nuevo()
        {
            return View();
        }

        // REGISTRAR PROVEEDOR
        [HttpPost]
        public IActionResult Registrar(
            string idJuridica,
            string nombreProveedor,
            string nombreContacto,
            string telefono,
            string correo)
        {
            if (string.IsNullOrWhiteSpace(idJuridica) ||
                !Regex.IsMatch(idJuridica, @"^\d{10}$"))
            {
                TempData["Error"] = "La cédula jurídica debe contener exactamente 10 dígitos.";
                return RedirectToAction("Nuevo");
            }

            if (string.IsNullOrWhiteSpace(nombreProveedor) ||
                nombreProveedor.Length > 100)
            {
                TempData["Error"] = "El nombre de la empresa es obligatorio y no puede superar los 100 caracteres.";
                return RedirectToAction("Nuevo");
            }

            if (string.IsNullOrWhiteSpace(nombreContacto) ||
                nombreContacto.Length > 75)
            {
                TempData["Error"] = "El contacto es obligatorio y no puede superar los 75 caracteres.";
                return RedirectToAction("Nuevo");
            }

            if (string.IsNullOrWhiteSpace(telefono) ||
                !Regex.IsMatch(telefono, @"^\d{8}$"))
            {
                TempData["Error"] = "El teléfono debe contener exactamente 8 dígitos.";
                return RedirectToAction("Nuevo");
            }

            if (string.IsNullOrWhiteSpace(correo) ||
                correo.Length > 75 ||
                !Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                TempData["Error"] = "Ingrese un correo válido de máximo 75 caracteres.";
                return RedirectToAction("Nuevo");
            }

            WCFServicioProveedorClient cliente =
                new WCFServicioProveedorClient();

            try
            {
                Proveedor proveedor = new Proveedor
                {
                    TipoTransaccion = 0,
                    IdJuridica = idJuridica,
                    NombreProveedor = nombreProveedor,
                    NombreContacto = nombreContacto,
                    Telefono = telefono,
                    Correo = correo,
                    Estado = 1
                };

                RespuestaServicio respuesta =
                    cliente.MantenimientoProveedor(proveedor);

                cliente.Close();

                if (respuesta.Resultado)
                {
                    TempData["Mensaje"] =
                        "¡Proceso finalizado de forma exitosa!";

                    return RedirectToAction("Index");
                }

                TempData["Error"] =
                    "Error al realizar el proceso. " + respuesta.Mensaje;

                return RedirectToAction("Nuevo");
            }
            catch (Exception ex)
            {
                cliente.Abort();

                TempData["Error"] =
                    "Error al realizar el proceso. " + ex.Message;

                return RedirectToAction("Nuevo");
            }
        }

        // CONSULTAR PROVEEDORES
        [HttpGet]
        public IActionResult Consultar(string buscar)
        {
            WCFServicioProveedorClient cliente =
                new WCFServicioProveedorClient();

            try
            {
                var proveedores = cliente.ConsultarProveedores();

                cliente.Close();

                if (!string.IsNullOrWhiteSpace(buscar))
                {
                    string filtro = buscar.Trim();

                    proveedores = proveedores
                        .Where(p =>
                            p.IdJuridica.Contains(filtro,
                                StringComparison.OrdinalIgnoreCase) ||
                            p.NombreProveedor.Contains(filtro,
                                StringComparison.OrdinalIgnoreCase) ||
                            p.NombreContacto.Contains(filtro,
                                StringComparison.OrdinalIgnoreCase) ||
                            p.Telefono.Contains(filtro,
                                StringComparison.OrdinalIgnoreCase) ||
                            p.Correo.Contains(filtro,
                                StringComparison.OrdinalIgnoreCase) ||
                            p.Estado.ToString().Contains(filtro))
                        .ToArray();
                }

                ViewBag.Buscar = buscar;

                return View("Index", proveedores);
            }
            catch (Exception ex)
            {
                cliente.Abort();

                TempData["Error"] =
                    "Error al consultar proveedores: " + ex.Message;

                return View("Index", Array.Empty<Proveedor>());
            }
        }

        // CARGAR PROVEEDOR PARA EDITAR
        [HttpGet]
        public IActionResult Editar(string idJuridica)
        {
            WCFServicioProveedorClient cliente =
                new WCFServicioProveedorClient();

            try
            {
                var proveedores = cliente.ConsultarProveedores();

                var proveedor = Array.Find(
                    proveedores,
                    p => p.IdJuridica == idJuridica
                );

                cliente.Close();

                if (proveedor == null)
                {
                    TempData["Error"] = "No se encontró el proveedor.";
                    return RedirectToAction("Index");
                }

                return View(proveedor);
            }
            catch (Exception ex)
            {
                cliente.Abort();

                TempData["Error"] =
                    "Error al consultar el proveedor: " + ex.Message;

                return RedirectToAction("Index");
            }
        }

        // MODIFICAR PROVEEDOR
        [HttpPost]
        public IActionResult Modificar(
            string idJuridica,
            string nombreProveedor,
            string nombreContacto,
            string telefono,
            string correo,
            int estado)
        {
            if (string.IsNullOrWhiteSpace(idJuridica) ||
                !Regex.IsMatch(idJuridica, @"^\d{10}$"))
            {
                TempData["Error"] = "La cédula jurídica no es válida.";
                return RedirectToAction("Editar", new { idJuridica });
            }

            if (string.IsNullOrWhiteSpace(nombreProveedor) ||
                nombreProveedor.Length > 100)
            {
                TempData["Error"] = "El nombre de la empresa es obligatorio y no puede superar los 100 caracteres.";
                return RedirectToAction("Editar", new { idJuridica });
            }

            if (string.IsNullOrWhiteSpace(nombreContacto) ||
                nombreContacto.Length > 75)
            {
                TempData["Error"] = "El contacto es obligatorio y no puede superar los 75 caracteres.";
                return RedirectToAction("Editar", new { idJuridica });
            }

            if (string.IsNullOrWhiteSpace(telefono) ||
                !Regex.IsMatch(telefono, @"^\d{8}$"))
            {
                TempData["Error"] = "El teléfono debe contener exactamente 8 dígitos.";
                return RedirectToAction("Editar", new { idJuridica });
            }

            if (string.IsNullOrWhiteSpace(correo) ||
                correo.Length > 75 ||
                !Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                TempData["Error"] = "Ingrese un correo válido de máximo 75 caracteres.";
                return RedirectToAction("Editar", new { idJuridica });
            }

            if (estado != 0 && estado != 1)
            {
                TempData["Error"] = "El estado seleccionado no es válido.";
                return RedirectToAction("Editar", new { idJuridica });
            }

            WCFServicioProveedorClient cliente =
                new WCFServicioProveedorClient();

            try
            {
                Proveedor proveedor = new Proveedor
                {
                    TipoTransaccion = 1,
                    IdJuridica = idJuridica,
                    NombreProveedor = nombreProveedor,
                    NombreContacto = nombreContacto,
                    Telefono = telefono,
                    Correo = correo,
                    Estado = estado
                };

                RespuestaServicio respuesta =
                    cliente.MantenimientoProveedor(proveedor);

                cliente.Close();

                if (respuesta.Resultado)
                {
                    TempData["Mensaje"] =
                        "¡Modificación finalizada de forma exitosa!";

                    return RedirectToAction("Index");
                }

                TempData["Error"] =
                    "Error al realizar el proceso. " + respuesta.Mensaje;

                return RedirectToAction("Editar", new { idJuridica });
            }
            catch (Exception ex)
            {
                cliente.Abort();

                TempData["Error"] =
                    "Error al realizar el proceso. " + ex.Message;

                return RedirectToAction("Editar", new { idJuridica });
            }
        }

        // INACTIVAR PROVEEDOR
        [HttpPost]
        public IActionResult Inactivar(string idJuridica)
        {
            WCFServicioProveedorClient cliente =
                new WCFServicioProveedorClient();

            try
            {
                var proveedores = cliente.ConsultarProveedores();

                var proveedor = Array.Find(
                    proveedores,
                    p => p.IdJuridica == idJuridica
                );

                if (proveedor == null)
                {
                    cliente.Close();

                    TempData["Error"] = "No se encontró el proveedor.";

                    return RedirectToAction("Index");
                }

                proveedor.TipoTransaccion = 1;
                proveedor.Estado = 0;

                RespuestaServicio respuesta =
                    cliente.MantenimientoProveedor(proveedor);

                cliente.Close();

                if (respuesta.Resultado)
                {
                    TempData["Mensaje"] =
                        "¡Proceso finalizado de forma exitosa!";
                }
                else
                {
                    TempData["Error"] =
                        "Error al realizar el proceso. " + respuesta.Mensaje;
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                cliente.Abort();

                TempData["Error"] =
                    "Error al realizar el proceso. " + ex.Message;

                return RedirectToAction("Index");
            }
        }
    }
}
