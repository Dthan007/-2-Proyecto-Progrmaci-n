
using Entities;
using MySql.Data.MySqlClient;
using System;
using System.Configuration;

public class ConsultasVerificadorService : IConsultasVerificadorService
{
    private MySqlConnection CrearConexion() //reutiliza la misma configuración en ambas consultas
    {
        string cadenaConexion = ConfigurationManager //lee la config de web.config para mysql
            .ConnectionStrings["VerificadorConnection"]
            .ConnectionString;

        return new MySqlConnection(cadenaConexion); //crea la conexion con mysql
    }


    public RespuestaComprasCliente ConsultarComprasCliente(string identificacion)
        /*
        Recibe la identificación del cliente
        Consulta la tabla compras
        Recupera número, fecha, total y estado
        Ordena las compras de más reciente a más antigua
        Devuelve una lista de objetos CompraConsulta
        */
    {
        RespuestaComprasCliente respuesta = new RespuestaComprasCliente
        {
            Resultado = false,
            Mensaje = "No se encontraron compras para este cliente.",
            Compras = new System.Collections.Generic.List<CompraConsulta>()
        };

        try
        {
            using (MySqlConnection conexion = CrearConexion())
            {
                conexion.Open();

                string consulta = "sp_consultar_compras_cliente";

                using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                {
                    comando.CommandType = System.Data.CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("p_identificacion", identificacion);

                    using (MySqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            CompraConsulta compra = new CompraConsulta
                            {
                                NumeroCompra = lector["numero_compra"].ToString(),
                                FechaCompra = Convert.ToDateTime(lector["fecha_compra"])
                                    .ToString("yyyy-MM-dd"),
                                TotalCompra = Convert.ToDecimal(lector["total_compra"]),
                                Estado = lector["estado"].ToString()
                            };

                            respuesta.Compras.Add(compra);
                        }
                    }
                }
            }

            if (respuesta.Compras.Count > 0)
            {
                respuesta.Resultado = true;
                respuesta.Mensaje = "Compras consultadas correctamente.";
            }
        }
        catch (Exception ex)
        {
            respuesta.Resultado = false;
            respuesta.Mensaje = "Error al consultar las compras: " + ex.Message;
        }

        return respuesta;
    }


    public RespuestaDetalleCompra ConsultarDetalleCompra(string numeroCompra)
    {
        RespuestaDetalleCompra respuesta = new RespuestaDetalleCompra
        {
            Resultado = false,
            Mensaje = "No se encontraron productos para esta compra.",
            Productos = new System.Collections.Generic.List<ProductoCompraConsulta>()
        };

        try
        {
            using (MySqlConnection conexion = CrearConexion())
            {
                conexion.Open();

                string consulta = "sp_consultar_detalle_compra";

                using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                {
                    comando.CommandType = System.Data.CommandType.StoredProcedure;
                    comando.Parameters.AddWithValue("p_numero_compra", numeroCompra);

                    using (MySqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            ProductoCompraConsulta producto = new ProductoCompraConsulta
                            {
                                CodigoProducto = lector["codigo_producto"].ToString(),
                                Cantidad = Convert.ToInt32(lector["cantidad"])
                            };

                            respuesta.Productos.Add(producto);
                        }
                    }
                }
            }

            if (respuesta.Productos.Count > 0)
            {
                respuesta.Resultado = true;
                respuesta.Mensaje = "Detalle de compra consultado correctamente.";
            }
        }
        catch (Exception ex)
        {
            respuesta.Resultado = false;
            respuesta.Mensaje = "Error al consultar el detalle: " + ex.Message;
        }

        return respuesta;
    }//fin metodo

}
