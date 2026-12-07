using BLL;
using Entities;
using ServiciosEntities.Almacen;
using System;

public class WCFServicioProveedor : IWCFServicioProveedor
{
    public RespuestaServicio MantenimientoProveedor(Proveedor proveedor)
    {
        string trama =
            "PROVEEDOR|" +
            proveedor.TipoTransaccion + "|" +
            proveedor.IdJuridica + "|" +
            proveedor.NombreProveedor + "|" +
            proveedor.NombreContacto + "|" +
            proveedor.Telefono + "|" +
            proveedor.Correo + "|" +
            proveedor.Estado;
        ConexionSocket socket = new ConexionSocket("127.0.0.1", 5000);

        try
        {
            if (!socket.Conectar())
            {
                return new RespuestaServicio
                {
                    Resultado = false,
                    Mensaje = "Problemas con el Proveedor. No se pudo conectar con Almacén."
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
                Mensaje = "Problemas con el Proveedor. " + respuesta
            };
        }
        catch (Exception ex)
        {
            return new RespuestaServicio
            {
                Resultado = false,
                Mensaje = "Problemas con el Proveedor. " + ex.Message
            };
        }
        finally
        {
            socket.Desconectar();
        }
    }


    public Proveedor[] ConsultarProveedores()
    {
        ConexionSocket socket = new ConexionSocket("127.0.0.1", 5000);

        try
        {
            if (!socket.Conectar())
            {
                Consola.Error("No se pudo conectar con Almacén.");
                return Array.Empty<Proveedor>();
            }

            string respuesta = socket.EnviarYRecibir("PROVEEDOR|2").Trim();

            if (respuesta.Equals("SIN_DATOS", StringComparison.OrdinalIgnoreCase))
            {
                return Array.Empty<Proveedor>();
            }

            if (string.IsNullOrWhiteSpace(respuesta) ||
                respuesta.StartsWith("ERROR", StringComparison.OrdinalIgnoreCase))
            {
                Consola.Error("Error al consultar proveedores: " + respuesta);
                return Array.Empty<Proveedor>();
            }

            string[] registros = respuesta.Split(';');
            Proveedor[] proveedores = new Proveedor[registros.Length];

            for (int i = 0; i < registros.Length; i++)
            {
                string[] datos = registros[i].Split('|');

                if (datos.Length != 6)
                {
                    Consola.Error("Formato de respuesta incorrecto.");
                    return Array.Empty<Proveedor>();
                }

                proveedores[i] = new Proveedor
                {
                    IdJuridica = datos[0],
                    NombreProveedor = datos[1],
                    NombreContacto = datos[2],
                    Telefono = datos[3],
                    Correo = datos[4],
                    Estado = int.Parse(datos[5])
                };
            }

            return proveedores;
        }
        catch (Exception ex)
        {
            Consola.Error("Problemas al consultar proveedores en Almacén: ", ex);
            return Array.Empty<Proveedor>();
        }
        finally
        {
            socket.Desconectar();
        }
    }

}
