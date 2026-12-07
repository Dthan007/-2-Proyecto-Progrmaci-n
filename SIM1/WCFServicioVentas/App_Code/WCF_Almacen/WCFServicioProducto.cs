using BLL;
using Entities;
using ServiciosEntities.Almacen;
using System;
using System.Collections.Generic;
using System.Globalization;  //CultureInfo.InvariantCulture

public class WCFServicioProducto : IWCFServicioProducto
    {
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
                        Mensaje = "Problemas con el Producto. No se pudo conectar con Almacén."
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
                    Mensaje = "Problemas con el Producto. " + respuesta
                };
            }
            catch (Exception ex)
            {
                return new RespuestaServicio
                {
                    Resultado = false,
                    Mensaje = "Problemas con el Producto. " + ex.Message
                };
            }
            finally
            {
                socket.Desconectar();
            }
        }


    public List<Producto> ConsultarProductos()
    {
        List<Producto> productos = new List<Producto>();

        ConexionSocket socket = new ConexionSocket("127.0.0.1", 5000);

        try
        {
            if (!socket.Conectar())
            {
                throw new Exception("No se pudo conectar con Almacén.");
            }

            string respuesta = socket.EnviarYRecibir("PRODUCTO|2").Trim();

            if (string.IsNullOrEmpty(respuesta))
            {
                return productos;
            }

            if (respuesta.StartsWith("ERROR", StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception(respuesta);
            }

            string[] registros = respuesta.Split(';');

            foreach (string registro in registros)
            {
                string[] datos = registro.Split('|');

                if (datos.Length != 3)
                {
                    throw new Exception("Formato de respuesta incorrecto.");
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
        finally
        {
            socket.Desconectar();
        }
    }

}
