using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServicioCompra;
using ServicioProveedor;
using ServicioProducto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Text.RegularExpressions;

namespace SistemaWebAdministrador.Controllers
{
    public class ComprasController : Controller
    {
        public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context) // Validacion de sesion - Si no hay sesion iniciada redirige al login
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("IdUsuario")))
            {
                context.Result = RedirectToAction("Login", "Cuenta");
                return;
            }

            base.OnActionExecuting(context);
        }

        // LISTADO DE LAS ÚLTIMAS 10 COMPRAS
        public IActionResult Index()
        {
            try
            {
                using (var servicio = new WCFServicioCompraClient())
                {
                    string respuesta = servicio.ConsultarUltimasCompras();

                    if (string.IsNullOrWhiteSpace(respuesta))
                    {
                        return View(new List<string[]>());
                    }

                    if (respuesta.StartsWith("ERROR:", StringComparison.OrdinalIgnoreCase))
                    {
                        TempData["Error"] = respuesta;
                        return View(new List<string[]>());
                    }

                    var compras = respuesta
                        .Split(';', StringSplitOptions.RemoveEmptyEntries)
                        .Select(x => x.Split('|'))
                        .ToList();

                    return View(compras);
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al consultar las compras: " + ex.Message;
                return View(new List<string[]>());
            }
        }

        // DETALLE DE UNA COMPRA
        public IActionResult Detalle(string ingreso)
        {
            try
            {
                using (var servicio = new WCFServicioCompraClient())
                {
                    string respuesta = servicio.ConsultarDetalleCompra(ingreso);

                    if (string.IsNullOrWhiteSpace(respuesta))
                    {
                        TempData["Error"] = "No se encontró el detalle de la compra.";
                        return RedirectToAction("Index");
                    }

                    if (respuesta.StartsWith("ERROR:", StringComparison.OrdinalIgnoreCase))
                    {
                        TempData["Error"] = respuesta;
                        return RedirectToAction("Index");
                    }

                    var detalles = respuesta
                        .Split(';', StringSplitOptions.RemoveEmptyEntries)
                        .Select(x => x.Split('|'))
                        .ToList();

                    return View(detalles);
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al consultar el detalle: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // MOSTRAR FORMULARIO DE NUEVA COMPRA
        [HttpGet]
        public IActionResult Nuevo()
        {
            return View();
        }

        // REGISTRAR COMPRA
        [HttpPost]
        public IActionResult Agregar(
            string ingreso,
            string fecha,
            string juridica,
            string[] noProductos,
            string[] cantidades)
        {
            // VALIDAR FECHA
            if (!DateTime.TryParseExact(
                fecha,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime fechaConvertida))
            {
                TempData["Error"] = "La fecha de compra no es válida.";
                return RedirectToAction("Nuevo");
            }

            string fechaJava = fechaConvertida.ToString("yyyyMMdd");

            // VALIDAR NÚMERO DE INGRESO
            if (string.IsNullOrWhiteSpace(ingreso) ||
                !Regex.IsMatch(ingreso, @"^\d{10}$"))
            {
                TempData["Error"] =
                    "El número de ingreso debe contener exactamente 10 dígitos.";

                return RedirectToAction("Nuevo");
            }

            // VALIDAR CÉDULA JURÍDICA
            if (string.IsNullOrWhiteSpace(juridica) ||
                !Regex.IsMatch(juridica, @"^\d{10}$"))
            {
                TempData["Error"] =
                    "La cédula jurídica debe contener exactamente 10 dígitos.";

                return RedirectToAction("Nuevo");
            }

            // VALIDAR QUE EXISTAN PRODUCTOS
            if (noProductos == null ||
                cantidades == null ||
                noProductos.Length == 0 ||
                noProductos.Length != cantidades.Length)
            {
                TempData["Error"] =
                    "Debe agregar al menos un producto con su cantidad.";

                return RedirectToAction("Nuevo");
            }

            // VALIDAR CÓDIGOS DE PRODUCTOS
            foreach (string codigo in noProductos)
            {
                if (string.IsNullOrWhiteSpace(codigo) ||
                    !Regex.IsMatch(codigo, @"^\d{10}$"))
                {
                    TempData["Error"] =
                        "Cada código de producto debe contener exactamente 10 dígitos.";

                    return RedirectToAction("Nuevo");
                }
            }

            // VALIDAR Y FORMATEAR CANTIDADES
            for (int i = 0; i < cantidades.Length; i++)
            {
                string cantidad = cantidades[i]?.Trim();

                if (string.IsNullOrWhiteSpace(cantidad) ||
                    !Regex.IsMatch(cantidad, @"^\d{1,7}$") ||
                    !int.TryParse(cantidad, out int valor) ||
                    valor <= 0)
                {
                    TempData["Error"] =
                        "Las cantidades deben ser números positivos de máximo 7 dígitos.";

                    return RedirectToAction("Nuevo");
                }

                // Java requiere exactamente 7 dígitos.
                cantidades[i] = cantidad.PadLeft(7, '0');
            }

            // ENVIAR COMPRA AL SERVICIO WCF
            try
            {
                using (var servicio = new WCFServicioCompraClient())
                {
                    var compra = new Compra
                    {
                        TipoTransaccion = 5,
                        Ingreso = ingreso,
                        Compra_ = fechaJava,
                        Juridica = juridica,
                        NoProductos = noProductos,
                        Cantidades = cantidades
                    };

                    var respuesta = servicio.MantenimientoCompra(compra);

                    if (respuesta != null && respuesta.Resultado)
                    {
                        TempData["Mensaje"] =
                            "¡Proceso finalizado de forma exitosa!";

                        return RedirectToAction("Index");
                    }

                    TempData["Error"] =
                        "Error al realizar el proceso. " +
                        (respuesta?.Mensaje ?? "El servicio no devolvió una respuesta.");

                    return RedirectToAction("Nuevo");
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] =
                    "Error al realizar el proceso. " + ex.Message;

                return RedirectToAction("Nuevo");
            }
        }

        // BUSCAR PROVEEDOR POR CÉDULA JURÍDICA
        [HttpGet]
        public IActionResult BuscarProveedor(string idJuridica)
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
                    return Json(new
                    {
                        encontrado = false,
                        mensaje = "No se encontró el proveedor."
                    });
                }

                return Json(new
                {
                    encontrado = true,
                    nombre = proveedor.NombreProveedor
                });
            }
            catch (Exception ex)
            {
                cliente.Abort();

                return Json(new
                {
                    encontrado = false,
                    mensaje = ex.Message
                });
            }
        }

        // BUSCAR PRODUCTO POR CÓDIGO
        [HttpGet]
        public IActionResult BuscarProducto(string numeroProducto)
        {
            WCFServicioProductoClient cliente =
                new WCFServicioProductoClient();

            try
            {
                var productos = cliente.ConsultarProductos();

                var producto = Array.Find(
                    productos,
                    p => p.NumeroProducto == numeroProducto
                );

                cliente.Close();

                if (producto == null)
                {
                    return Json(new
                    {
                        encontrado = false,
                        mensaje = "No se encontró el producto."
                    });
                }

                return Json(new
                {
                    encontrado = true,
                    nombre = producto.NombreProducto
                });
            }
            catch (Exception ex)
            {
                cliente.Abort();

                return Json(new
                {
                    encontrado = false,
                    mensaje = ex.Message
                });
            }
        }
    }
}
