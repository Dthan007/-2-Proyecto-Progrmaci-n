
package BLL;

import DAL.ProveedorDAL;
import Entity.NuevoProveedor;

public class ProveedorBLL
{
    private ProveedorDAL proveedorDAL = new ProveedorDAL();
    private ProveedorValidacion validacion = new ProveedorValidacion();

    public String procesoTrama(String trama)
    {
        String[] datos = trama.split("\\|", -1);

        String resultadoValidacion = validacion.validar(datos);

        if (!resultadoValidacion.equals("OK"))
        {
            return resultadoValidacion;
        }

        try
        {
            int transaccion = Integer.parseInt(datos[1]);

            // CONSULTAR PROVEEDORES
            if (transaccion == 2)
            {
                java.util.List<NuevoProveedor> proveedores =
                    proveedorDAL.listarProveedores();

                if (proveedores == null || proveedores.isEmpty())
                {
                    return "SIN_DATOS";
                }

                return proveedores.stream()
                    .map(p -> p.getIDJuridica() + "|" +
                            p.getNombreEmpresa() + "|" +
                            p.getNombreContacto() + "|" +
                            p.getTelefono() + "|" +
                            p.getCorreo() + "|" +
                            p.getEstado())
                    .collect(java.util.stream.Collectors.joining(";"));
            }

            NuevoProveedor proveedor = new NuevoProveedor(
                transaccion,
                datos[2],
                datos[3],
                datos[4],
                datos[5],
                datos[6],
                Integer.parseInt(datos[7])
            );

            // INSERTAR PROVEEDOR
            if (transaccion == 0)
            {
                return proveedorDAL.insertarProveedor(proveedor);
            }

            // MODIFICAR PROVEEDOR
            if (transaccion == 1)
            {
                NuevoProveedor existente =
                    proveedorDAL.consultarProveedor(proveedor.getIDJuridica());

                if (existente == null)
                {
                    return "NO_EXISTE: El proveedor no existe";
                }

                return proveedorDAL.modificarProveedor(proveedor);
            }

            return "ERROR: Transacción no válida";
        }
        catch (NumberFormatException e)
        {
            return "ERROR: Los datos numéricos no son válidos";
        }
        catch (Exception e)
        {
            return "ERROR: " + e.getMessage();
        }
    }
}
