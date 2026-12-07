using Microsoft.AspNetCore.Mvc;
using SistemaWebCliente.Models;
using SistemaWebClientes.Models;
using System.Diagnostics;
using Sistema_de_Ventas_y_Distribución;

namespace SistemaWebCliente.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ClienteAutorizado] //Soloun usuario logeado puede acceder
        public IActionResult ProbarConsultas()
        {
            var compras = ClienteConsultasVerificador
                .ConsultarComprasCliente("305260546");

            var detalle = ClienteConsultasVerificador
                .ConsultarDetalleCompra("2526202003");

            string resultado = "=== HISTORIAL DE COMPRAS ===\n";

            resultado += "Resultado: " + compras.Resultado + "\n";
            resultado += "Mensaje: " + compras.Mensaje + "\n\n";

            if (compras.Compras != null)
            {
                foreach (var compra in compras.Compras)
                {
                    resultado +=
                        $"Compra: {compra.NumeroCompra} | " +
                        $"Fecha: {compra.FechaCompra} | " +
                        $"Total: {compra.TotalCompra} | " +
                        $"Estado: {compra.Estado}\n";
                }
            }

            resultado += "\n=== DETALLE DE COMPRA ===\n";

            resultado += "Resultado: " + detalle.Resultado + "\n";
            resultado += "Mensaje: " + detalle.Mensaje + "\n\n";

            if (detalle.Productos != null)
            {
                foreach (var producto in detalle.Productos)
                {
                    resultado +=
                        $"Producto: {producto.CodigoProducto} | " +
                        $"Cantidad: {producto.Cantidad}\n";
                }
            }

            return Content(resultado, "text/plain");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
