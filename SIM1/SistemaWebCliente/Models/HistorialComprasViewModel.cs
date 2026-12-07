using System.Collections.Generic;
using ServicioConsultasVerificador;

namespace SistemaWebClientes.Models
{
    public class HistorialComprasViewModel
    {
        public List<CompraConsulta> Compras { get; set; }
            = new List<CompraConsulta>();
    }
}