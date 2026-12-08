using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Entities
{
    [DataContract] //Devolver los usuarios como lista para adm5
    public class RespuestaListaUsuarios : RespuestaServicio
    {
        [DataMember]
        public List<DatosUsuarioListado> Usuarios { get; set; }
    }
}