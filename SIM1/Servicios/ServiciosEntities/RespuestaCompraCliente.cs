
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Entities
{
    [DataContract]
    public class RespuestaComprasCliente : RespuestaServicio
    {
        [DataMember]
        public List<CompraConsulta> Compras { get; set; }
    }
}
