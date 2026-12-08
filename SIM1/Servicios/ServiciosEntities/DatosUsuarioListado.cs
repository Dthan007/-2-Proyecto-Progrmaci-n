using System.Runtime.Serialization;

namespace Entities
{
    [DataContract]  //Cada usuario en adm5
    public class DatosUsuarioListado
    {
        [DataMember]
        public string Identificacion { get; set; }

        [DataMember]
        public string Nombre { get; set; }

        [DataMember]
        public string PrimerApellido { get; set; }

        [DataMember]
        public string SegundoApellido { get; set; }

        [DataMember]
        public string CorreoElectronico { get; set; }

        [DataMember]
        public string Estado { get; set; }

        [DataMember]
        public int Tipo { get; set; }
    }
}