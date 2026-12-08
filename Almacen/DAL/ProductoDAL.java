
package DAL;

import Entity.NuevoProducto;

import java.sql.Connection;
import java.sql.CallableStatement;
import java.sql.ResultSet;
import java.util.ArrayList;
import java.util.List;

public class ProductoDAL {

    public String guardarProducto(NuevoProducto producto) {

        String sql = "{CALL SP_InsertarNuevoProducto(?, ?, ?, ?)}";

        try (
            Connection conexion = ConexionSQL.conectar();
            CallableStatement comando = conexion.prepareCall(sql)
        ) {

            comando.setString(1, producto.getProducto());
            comando.setInt(2, producto.getTransaccion());
            comando.setString(3, producto.getNombre());
            comando.setDouble(4, producto.getPrecio());

            try (ResultSet resultado = comando.executeQuery()) {

                if (resultado.next()) {
                    return resultado.getString("Resultado");
                }
            }

            return "ERROR";

        } catch (Exception e) {

            System.out.println(
                "Error al guardar producto: " + e.getMessage()
            );

            return "ERROR";
        }
    }

    public String modificarProducto(NuevoProducto producto) {

        String sql = "{CALL SP_ModificarProducto(?, ?, ?)}";

        try (
            Connection conexion = ConexionSQL.conectar();
            CallableStatement comando = conexion.prepareCall(sql)
        ) {

            comando.setString(1, producto.getProducto());
            comando.setString(2, producto.getNombre());
            comando.setDouble(3, producto.getPrecio());

            try (ResultSet resultado = comando.executeQuery()) {

                if (resultado.next()) {
                    return resultado.getString("Resultado");
                }
            }

            return "ERROR";

        } catch (Exception e) {

            System.out.println(
                "Error al modificar producto: " + e.getMessage()
            );

            return "ERROR";
        }
    }

    public List<NuevoProducto> listarProductos() {

        List<NuevoProducto> productos = new ArrayList<>();

        String sql = "{CALL SP_ListarProductos()}";

        try (
            Connection conexion = ConexionSQL.conectar();
            CallableStatement comando = conexion.prepareCall(sql);
            ResultSet resultado = comando.executeQuery()
        ) {

            while (resultado.next()) {

                NuevoProducto producto = new NuevoProducto(
                    0,
                    resultado.getString("NumeroProducto"),
                    resultado.getString("NombreProducto"),
                    resultado.getDouble("Precio")
                );

                productos.add(producto);
            }

            return productos;

        } catch (Exception e) {

            System.out.println(
                "Error al consultar productos: " + e.getMessage()
            );

            throw new RuntimeException(
                "No se pudieron consultar los productos.", e
            );
        }
    }

}
