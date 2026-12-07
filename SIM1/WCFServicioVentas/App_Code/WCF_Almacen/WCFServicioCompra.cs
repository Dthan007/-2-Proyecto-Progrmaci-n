
using BLL;
using Entities;
using ServiciosEntities.Almacen;
using System;

public class WCFServicioCompra : IWCFServicioCompra
{
    // REGISTRAR COMPRA
    public RespuestaServicio MantenimientoCompra(Compra compra)
    {
        string trama =
            "COMPRA|5|" +
            compra.Ingreso + "|" +
            compra.Compra_ + "|" +
            compra.Juridica;

        if (compra.NoProductos != null && compra.NoProductos.Length > 0)
        {
            for (int i = 0; i < compra.NoProductos.Length; i++)
            {
                trama += "|" + compra.NoProductos[i] +
                         "|" + compra.Cantidades[i];
            }
        }
        else
        {
            trama += "|" + compra.NoProducto +
                     "|" + compra.Cantidad;
        }

        ConexionSocket socket = new ConexionSocket("127.0.0.1", 5000);

        try
        {
            if (!socket.Conectar())
            {
                return new RespuestaServicio
                {
                    Resultado = false,
                    Mensaje = "Problemas con la Compra. No se pudo conectar con Almacén."
                };
            }

            string respuesta = socket.EnviarYRecibir(trama).Trim();

            if (respuesta.Equals("EXITOSO", StringComparison.OrdinalIgnoreCase))
            {
                return new RespuestaServicio
                {
                    Resultado = true,
                    Mensaje = "Exitoso"
                };
            }

            return new RespuestaServicio
            {
                Resultado = false,
                Mensaje = "Problemas con la Compra. " + respuesta
            };
        }
        catch (Exception ex)
        {
            return new RespuestaServicio
            {
                Resultado = false,
                Mensaje = "Problemas con la Compra. " + ex.Message
            };
        }
        finally
        {
            socket.Desconectar();
        }
    }

    // CONSULTAR ÚLTIMAS 10 COMPRAS
    public string ConsultarUltimasCompras()
    {
        string trama = "COMPRA|6";

        ConexionSocket socket = new ConexionSocket("127.0.0.1", 5000);

        try
        {
            if (!socket.Conectar())
            {
                return "ERROR: No se pudo conectar con Almacén.";
            }

            string respuesta = socket.EnviarYRecibir(trama).Trim();

            if (respuesta.Equals("SIN_DATOS", StringComparison.OrdinalIgnoreCase))
            {
                return "";
            }

            return respuesta;
        }
        catch (Exception ex)
        {
            return "ERROR: " + ex.Message;
        }
        finally
        {
            socket.Desconectar();
        }
    }

    // CONSULTAR DETALLE DE UNA COMPRA
    public string ConsultarDetalleCompra(string noIngreso)
    {
        string trama = "COMPRA|7|" + noIngreso;

        ConexionSocket socket = new ConexionSocket("127.0.0.1", 5000);

        try
        {
            if (!socket.Conectar())
            {
                return "ERROR: No se pudo conectar con Almacén.";
            }

            return socket.EnviarYRecibir(trama).Trim();
        }
        catch (Exception ex)
        {
            return "ERROR: " + ex.Message;
        }
        finally
        {
            socket.Desconectar();
        }
    }
}
