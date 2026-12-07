using System.Collections.Generic;
using ServicioConsultasVerificador;

namespace SistemaWebClientes.Models
{
    public class DetalleCompraViewModel
    {
        public string NumeroCompra { get; set; } = string.Empty;

        public List<ProductoCompraConsulta> Productos { get; set; }
            = new List<ProductoCompraConsulta>();
    }
}