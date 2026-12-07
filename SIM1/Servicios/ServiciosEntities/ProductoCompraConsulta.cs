
using System.Runtime.Serialization;

namespace Entities
{
    [DataContract]
    public class ProductoCompraConsulta
    {
        [DataMember]
        public string CodigoProducto { get; set; }

        [DataMember]
        public int Cantidad { get; set; }
    }
}
