using Entities;
using ServiciosEntities.Almacen;
using System.Collections.Generic;
using System.ServiceModel;

[ServiceContract]
public interface IWCFServicioProducto
{
    [OperationContract]
    RespuestaServicio MantenimientoProducto(Producto producto);

    [OperationContract]
    List<Producto> ConsultarProductos();
}
