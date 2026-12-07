
using System.Runtime.Serialization;

namespace Entities
{
    [DataContract]
    public class CompraConsulta
    {
        [DataMember]
        public string NumeroCompra { get; set; }

        [DataMember]
        public string FechaCompra { get; set; }

        [DataMember]
        public decimal TotalCompra { get; set; }

        [DataMember]
        public string Estado { get; set; }
    }
}
