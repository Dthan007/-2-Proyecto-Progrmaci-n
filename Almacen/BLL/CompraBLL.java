
package BLL;

import DAL.CompraDAL;
import Entity.NuevaCompra;
import Entity.DetalleCompra;

import java.util.ArrayList;
import java.util.List;

public class CompraBLL
{
    private CompraDAL compraDAL = new CompraDAL();
    private CompraValidacion validacion = new CompraValidacion();

    public String procesoTrama(String trama)
    {
        String[] datos = trama.split("\\|", -1);

        try
        {
            if (datos.length < 2 || !datos[0].equals("COMPRA"))
            {
                return "Operación no válida";
            }

            int tipoTransaccion = Integer.parseInt(datos[1]);

            switch (tipoTransaccion)
            {
                case 5:
                    return registrarCompra(datos);

                case 6:
                    if (datos.length != 2)
                    {
                        return "Trama de consulta de compras no válida";
                    }

                    return compraDAL.listarUltimasCompras();

                case 7:
                    if (datos.length != 3)
                    {
                        return "Trama de consulta de detalle no válida";
                    }

                    if (datos[2].isEmpty())
                    {
                        return "El número de ingreso está vacío";
                    }

                    if (!datos[2].matches("\\d{10}"))
                    {
                        return "El número de ingreso debe contener 10 dígitos";
                    }

                    return compraDAL.consultarDetalleCompra(datos[2]);

                default:
                    return "Tipo de transacción no válido";
            }
        }
        catch (NumberFormatException e)
        {
            return "Tipo de transacción no válido";
        }
        catch (Exception e)
        {
            return "ERROR: " + e.getMessage();
        }
    }

    // REGISTRAR COMPRA
    private String registrarCompra(String[] datos)
    {
        String resultadoValidacion = validacion.validar(datos);

        if (!resultadoValidacion.equals("OK"))
        {
            return resultadoValidacion;
        }

        try
        {
            String noIngreso = datos[2];
            String fechaCompra = datos[3];
            String idJuridica = datos[4];

            List<DetalleCompra> detalles = new ArrayList<>();

            for (int i = 5; i < datos.length; i += 2)
            {
                String noProducto = datos[i];

                int cantidad = Integer.parseInt(datos[i + 1]);

                DetalleCompra detalle = new DetalleCompra(
                    noProducto,
                    cantidad
                );

                detalles.add(detalle);
            }

            NuevaCompra compra = new NuevaCompra(
                noIngreso,
                fechaCompra,
                idJuridica,
                detalles
            );

            return compraDAL.insertarCompra(compra);
        }
        catch (NumberFormatException e)
        {
            return "ERROR: La cantidad de un producto no es válida";
        }
        catch (Exception e)
        {
            return "ERROR: " + e.getMessage();
        }
    }
}
