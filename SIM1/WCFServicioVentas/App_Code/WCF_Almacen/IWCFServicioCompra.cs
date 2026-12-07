
using Entities;
using ServiciosEntities.Almacen;
using System.ServiceModel;

[ServiceContract]
public interface IWCFServicioCompra
{
    [OperationContract]
    RespuestaServicio MantenimientoCompra(Compra compra);

    [OperationContract]
    string ConsultarUltimasCompras();

    [OperationContract]
    string ConsultarDetalleCompra(string noIngreso);
}
