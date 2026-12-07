
using System;
using System.ServiceModel;
using ServicioConsultasVerificador;

namespace Sistema_de_Ventas_y_Distribución
{
    public static class ClienteConsultasVerificador
    {
        public static RespuestaComprasCliente ConsultarComprasCliente(string identificacion)
        {
            return Ejecutar(
                cliente => cliente.ConsultarComprasCliente(identificacion),
                () => new RespuestaComprasCliente
                {
                    Resultado = false,
                    Mensaje = "No se pudo consultar el historial de compras.",
                    Compras = new CompraConsulta[0]
                }
            );
        }

        public static RespuestaDetalleCompra ConsultarDetalleCompra(string numeroCompra)
        {
            return Ejecutar(
                cliente => cliente.ConsultarDetalleCompra(numeroCompra),
                () => new RespuestaDetalleCompra
                {
                    Resultado = false,
                    Mensaje = "No se pudo consultar el detalle de la compra.",
                    Productos = new ProductoCompraConsulta[0]
                }
            );
        }

        private static T Ejecutar<T>(
            Func<ConsultasVerificadorServiceClient, T> operacion,
            Func<T> respuestaError)
        {
            ConsultasVerificadorServiceClient cliente =
                new ConsultasVerificadorServiceClient();

            try
            {
                T respuesta = operacion(cliente);
                cliente.Close();

                return respuesta;
            }
            catch (CommunicationException)
            {
                cliente.Abort();
                return respuestaError();
            }
            catch (TimeoutException)
            {
                cliente.Abort();
                return respuestaError();
            }
            catch (Exception)
            {
                cliente.Abort();
                return respuestaError();
            }
        }
    }
}
