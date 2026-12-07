using System.ServiceModel;
using Entities;

[ServiceContract]
public interface IConsultasVerificadorService
{
    [OperationContract]
    RespuestaComprasCliente ConsultarComprasCliente(string identificacion);

    [OperationContract]
    RespuestaDetalleCompra ConsultarDetalleCompra(string numeroCompra);
}
