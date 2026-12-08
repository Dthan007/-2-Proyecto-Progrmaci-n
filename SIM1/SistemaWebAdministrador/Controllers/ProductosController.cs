using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServicioProducto;
using System.Globalization;
using System.Text.RegularExpressions;

namespace SistemaWebAdministrador.Controllers
{
    public class ProductosController : Controller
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

        // MOSTRAR FORMULARIO PARA NUEVO PRODUCTO
        [HttpGet]
        public IActionResult Nuevo()
        {
            return View();
        }

        // Registrar producto
        [HttpPost]
        public IActionResult Registrar(string numeroProducto, string nombreProducto, string precio)
        {
            if (!TryConvertirPrecio(precio, out double precioConvertido) || precioConvertido <= 0)
            {
                TempData["Error"] = "Ingrese un precio válido mayor que cero.";
                return RedirectToAction("Nuevo");
            }

            if (string.IsNullOrWhiteSpace(numeroProducto) ||
                !Regex.IsMatch(numeroProducto, @"^\d{10}$"))
            {
                TempData["Error"] = "El número de producto debe contener exactamente 10 dígitos.";
                return RedirectToAction("Nuevo");
            }

            if (string.IsNullOrWhiteSpace(nombreProducto) || nombreProducto.Length > 100)
            {
                TempData["Error"] = "El nombre es obligatorio y no puede superar los 100 caracteres.";
                return RedirectToAction("Nuevo");
            }

            WCFServicioProductoClient cliente = new WCFServicioProductoClient();

            try
            {
                Producto producto = new Producto
                {
                    TipoTransaccion = 0,
                    NumeroProducto = numeroProducto,
                    NombreProducto = nombreProducto,
                    Precio = precioConvertido
                };

                RespuestaServicio respuesta = cliente.MantenimientoProducto(producto);

                cliente.Close();

                if (respuesta.Resultado)
                {
                    TempData["Mensaje"] = "¡Proceso finalizado de forma exitosa!";
                    return RedirectToAction("Index");
                }

                TempData["Error"] = "Error al realizar el proceso. " + respuesta.Mensaje;
                return RedirectToAction("Nuevo");
            }
            catch (Exception ex)
            {
                cliente.Abort();
                TempData["Error"] = "Error al realizar el proceso. " + ex.Message;

                return RedirectToAction("Nuevo");
            }
        }

        // Consultar productos
        [HttpGet]
        public IActionResult Consultar()
        {
            WCFServicioProductoClient cliente = new WCFServicioProductoClient();

            try
            {
                var productos = cliente.ConsultarProductos();

                cliente.Close();

                return View("Index", productos);
            }
            catch (Exception ex)
            {
                cliente.Abort();
                TempData["Error"] = "Error al consultar productos: " + ex.Message;

                return RedirectToAction("Index");
            }
        }

        // Cargar producto para editar
        [HttpGet]
        public IActionResult Editar(string numeroProducto)
        {
            WCFServicioProductoClient cliente = new WCFServicioProductoClient();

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
                    TempData["Error"] = "No se encontró el producto.";
                    return RedirectToAction("Index");
                }

                return View(producto);
            }
            catch (Exception ex)
            {
                cliente.Abort();
                TempData["Error"] = "Error al consultar el producto: " + ex.Message;

                return RedirectToAction("Index");
            }
        }

        // Modificar producto
        [HttpPost]
        public IActionResult Modificar(string numeroProducto, string nombreProducto, string precio)
        {
            if (string.IsNullOrWhiteSpace(numeroProducto) ||
                !Regex.IsMatch(numeroProducto, @"^\d{10}$"))
            {
                TempData["Error"] = "El número de producto debe contener exactamente 10 dígitos.";
                return RedirectToAction("Editar", new { numeroProducto });
            }

            if (string.IsNullOrWhiteSpace(nombreProducto) || nombreProducto.Length > 100)
            {
                TempData["Error"] = "El nombre es obligatorio y no puede superar los 100 caracteres.";
                return RedirectToAction("Editar", new { numeroProducto });
            }

            if (!TryConvertirPrecio(precio, out double precioConvertido) || precioConvertido <= 0)
            {
                TempData["Error"] = "Ingrese un precio válido mayor que cero.";
                return RedirectToAction("Editar", new { numeroProducto });
            }

            WCFServicioProductoClient cliente = new WCFServicioProductoClient();

            try
            {
                Producto producto = new Producto
                {
                    TipoTransaccion = 1,
                    NumeroProducto = numeroProducto,
                    NombreProducto = nombreProducto,
                    Precio = precioConvertido
                };

                RespuestaServicio respuesta = cliente.MantenimientoProducto(producto);

                cliente.Close();

                if (respuesta.Resultado)
                {
                    TempData["Mensaje"] = "¡Proceso finalizado de forma exitosa!";
                    return RedirectToAction("Index");
                }

                TempData["Error"] = "Error al realizar el proceso. " + respuesta.Mensaje;
                return RedirectToAction("Editar", new { numeroProducto });
            }
            catch (Exception ex)
            {
                cliente.Abort();

                TempData["Error"] = "Error al realizar el proceso. " + ex.Message;

                return RedirectToAction("Editar", new { numeroProducto });
            }
        }

        // Convertir el precio ingresado a double, considerando que puede venir con coma o punto decimal
        private bool TryConvertirPrecio(string valor, out double precio)
        {
            valor = valor?.Trim().Replace(',', '.') ?? "";

            return double.TryParse(
                valor,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out precio
            );
        }
    }
}
