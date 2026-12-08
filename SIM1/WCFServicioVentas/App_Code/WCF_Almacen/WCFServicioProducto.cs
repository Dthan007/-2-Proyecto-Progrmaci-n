
using BLL;
using Entities;
using ServiciosEntities.Almacen;
using System;
using System.Collections.Generic;
using System.Globalization;

public class WCFServicioProducto : IWCFServicioProducto
{
    // REGISTRAR, MODIFICAR O ELIMINAR PRODUCTO
    public RespuestaServicio MantenimientoProducto(Producto producto)
    {
        string precio = (producto.Precio * 100).ToString(
            "00000000",
            CultureInfo.InvariantCulture
        );

        string trama =
            "PRODUCTO|" +
            producto.TipoTransaccion + "|" +
            producto.NumeroProducto + "|" +
            producto.NombreProducto + "|" +
            precio;

        ConexionSocket socket = new ConexionSocket("127.0.0.1", 5000);

        try
        {
            if (!socket.Conectar())
            {
                return new RespuestaServicio
                {
                    Resultado = false,
                    Mensaje = "ERROR: No se pudo conectar con Almacén."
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
                Mensaje = "ERROR: " + respuesta
            };
        }
        catch (Exception ex)
        {
            return new RespuestaServicio
            {
                Resultado = false,
                Mensaje = "ERROR: " + ex.Message
            };
        }
        finally
        {
            socket.Desconectar();
        }
    }

    // CONSULTAR PRODUCTOS
    public List<Producto> ConsultarProductos()
    {
        List<Producto> productos = new List<Producto>();

        string trama = "PRODUCTO|2";

        ConexionSocket socket = new ConexionSocket("127.0.0.1", 5000);

        try
        {
            if (!socket.Conectar())
            {
                Consola.Error("ERROR: No se pudo conectar con Almacén.");
                return productos;
            }

            string respuesta = socket.EnviarYRecibir(trama).Trim();

            if (respuesta.Equals("SIN_DATOS", StringComparison.OrdinalIgnoreCase))
            {
                return productos;
            }

            if (string.IsNullOrWhiteSpace(respuesta))
            {
                Consola.Error("El servidor no devolvió una respuesta.");
                return productos;
            }

            if (respuesta.StartsWith("ERROR", StringComparison.OrdinalIgnoreCase))
            {
                Consola.Error(respuesta);
                return productos;
            }

            string[] registros = respuesta.Split(';');

            foreach (string registro in registros)
            {
                string[] datos = registro.Split('|');

                if (datos.Length != 3)
                {
                    Consola.Error("Formato de respuesta incorrecto.");
                    return new List<Producto>();
                }

                productos.Add(new Producto
                {
                    NumeroProducto = datos[0],
                    NombreProducto = datos[1],
                    Precio = double.Parse(datos[2], CultureInfo.InvariantCulture),
                    TipoTransaccion = 0
                });
            }

            return productos;
        }
        catch (Exception ex)
        {
            Consola.Error("ERROR al consultar productos: ", ex);
            return new List<Producto>();
        }
        finally
        {
            socket.Desconectar();
        }
    }
}
