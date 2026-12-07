
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Entities
{
    [DataContract]
    public class RespuestaDetalleCompra : RespuestaServicio
    {
        [DataMember]
        public List<ProductoCompraConsulta> Productos { get; set; }
    }
}
