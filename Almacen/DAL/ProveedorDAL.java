
package DAL;

import Entity.NuevoProveedor;

import java.sql.CallableStatement;
import java.sql.Connection;
import java.sql.ResultSet;
import java.util.ArrayList;
import java.util.List;

public class ProveedorDAL {

    public String insertarProveedor(NuevoProveedor proveedor) {

        String sql = "{CALL SP_InsertarProveedor(?, ?, ?, ?, ?, ?, ?)}";

        try (
            Connection conexion = ConexionSQL.conectar();
            CallableStatement comando = conexion.prepareCall(sql)
        ) {

            comando.setString(1, proveedor.getIDJuridica());
            comando.setInt(2, proveedor.getTipoTransaccion());
            comando.setString(3, proveedor.getNombreEmpresa());
            comando.setString(4, proveedor.getNombreContacto());
            comando.setString(5, proveedor.getTelefono());
            comando.setString(6, proveedor.getCorreo());
            comando.setInt(7, proveedor.getEstado());

            try (ResultSet resultado = comando.executeQuery()) {

                if (resultado.next()) {
                    return resultado.getString("Resultado");
                }
            }

            return "ERROR";

        } catch (Exception e) {

            System.out.println(
                "Error al insertar proveedor: " + e.getMessage()
            );

            return "ERROR";
        }
    }

    public List<NuevoProveedor> listarProveedores() {

        String sql = "{CALL SP_ListarProveedores()}";

        List<NuevoProveedor> proveedores = new ArrayList<>();

        try (
            Connection conexion = ConexionSQL.conectar();
            CallableStatement comando = conexion.prepareCall(sql);
            ResultSet resultado = comando.executeQuery()
        ) {

            while (resultado.next()) {

                NuevoProveedor proveedor = new NuevoProveedor(
                    2,
                    resultado.getString("ID_JURIDICA"),
                    resultado.getString("NOMBREEMPRESA"),
                    resultado.getString("NOMBRECONTACTO"),
                    resultado.getString("TELEFONO"),
                    resultado.getString("CORREO"),
                    resultado.getInt("ESTADO")
                );

                proveedores.add(proveedor);
            }

            if (proveedores.isEmpty()) {
                return null;
            }

            return proveedores;

        } catch (Exception e) {

            System.out.println(
                "Error al listar proveedores: " + e.getMessage()
            );

            throw new RuntimeException(
                "No se pudieron consultar los proveedores.", e
            );
        }
    }

    public NuevoProveedor consultarProveedor(String idJuridica) {

        String sql = "{CALL SP_ConsultarProveedor(?)}";

        try (
            Connection conexion = ConexionSQL.conectar();
            CallableStatement comando = conexion.prepareCall(sql)
        ) {

            comando.setString(1, idJuridica);

            try (ResultSet resultado = comando.executeQuery()) {

                if (resultado.next()) {

                    return new NuevoProveedor(
                        2,
                        resultado.getString("ID_JURIDICA"),
                        resultado.getString("NOMBREEMPRESA"),
                        resultado.getString("NOMBRECONTACTO"),
                        resultado.getString("TELEFONO"),
                        resultado.getString("CORREO"),
                        resultado.getInt("ESTADO")
                    );
                }

                return null;
            }

        } catch (Exception e) {

            System.out.println(
                "Error al consultar proveedor: " + e.getMessage()
            );

            throw new RuntimeException(
                "No se pudo consultar el proveedor.", e
            );
        }
    }
    

    public String modificarProveedor(NuevoProveedor proveedor) {

        String sql = "{CALL SP_ModificarProveedor(?, ?, ?, ?, ?, ?)}";

        try (
            Connection conexion = ConexionSQL.conectar();
            CallableStatement comando = conexion.prepareCall(sql)
        ) {

            comando.setString(1, proveedor.getIDJuridica());
            comando.setString(2, proveedor.getNombreEmpresa());
            comando.setString(3, proveedor.getNombreContacto());
            comando.setString(4, proveedor.getTelefono());
            comando.setString(5, proveedor.getCorreo());
            comando.setInt(6, proveedor.getEstado());

            try (ResultSet resultado = comando.executeQuery()) {

                if (resultado.next()) {
                    return resultado.getString("Resultado");
                }
            }

            return "ERROR";

        } catch (Exception e) {

            System.out.println(
                "Error al modificar proveedor: " + e.getMessage()
            );

            return "ERROR";
        }
    }
}
