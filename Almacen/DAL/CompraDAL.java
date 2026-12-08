
package DAL;

import Entity.NuevaCompra;
import Entity.DetalleCompra;

import com.microsoft.sqlserver.jdbc.SQLServerCallableStatement;
import com.microsoft.sqlserver.jdbc.SQLServerDataTable;

import java.sql.Connection;
import java.sql.CallableStatement;
import java.sql.ResultSet;
import java.sql.Date;
import java.time.LocalDate;
import java.time.format.DateTimeFormatter;

public class CompraDAL {

    // REGISTRAR COMPRA
    public String insertarCompra(NuevaCompra compra) {

        String sql = "{CALL SP_InsertarCompra(?, ?, ?, ?)}";

        try (
            Connection conexion = ConexionSQL.conectar();
            CallableStatement comando =
                conexion.prepareCall(sql)
        ) {

            DateTimeFormatter formato =
                DateTimeFormatter.ofPattern("yyyyMMdd");

            LocalDate fecha =
                LocalDate.parse(compra.getFechaCompra(), formato);

            Date fechaSQL = Date.valueOf(fecha);

            SQLServerDataTable detalles = new SQLServerDataTable();

            detalles.addColumnMetadata(
                "NoProducto",
                java.sql.Types.VARCHAR
            );

            detalles.addColumnMetadata(
                "Cantidad",
                java.sql.Types.INTEGER
            );

            for (DetalleCompra detalle : compra.getDetalles()) {

                detalles.addRow(
                    detalle.getNoProducto(),
                    detalle.getCantidad()
                );
            }

            comando.setString(1, compra.getNoIngreso());
            comando.setDate(2, fechaSQL);
            comando.setString(3, compra.getIdJuridica());

            SQLServerCallableStatement comandoSQL =
                comando.unwrap(SQLServerCallableStatement.class);

            comandoSQL.setStructured(
                4,
                "dbo.TipoDetalleCompra",
                detalles
            );

            try (ResultSet resultado = comando.executeQuery()) {

                if (resultado.next()) {
                    return resultado.getString("Resultado");
                }
            }

            return "ERROR: El procedimiento no devolvió respuesta.";

        } catch (Exception e) {

            return "ERROR: " + e.getMessage();
        }
    }

    // CONSULTAR LAS ÚLTIMAS 10 COMPRAS
    public String listarUltimasCompras() {

        String sql = "{CALL SP_ConsultarUltimasCompras()}";

        StringBuilder respuesta = new StringBuilder();

        try (
            Connection conexion = ConexionSQL.conectar();
            CallableStatement comando =
                conexion.prepareCall(sql);
            ResultSet resultado = comando.executeQuery()
        ) {

            while (resultado.next()) {

                if (respuesta.length() > 0) {
                    respuesta.append(";");
                }

                respuesta.append(
                    resultado.getString("Ingreso")
                ).append("|");

                respuesta.append(
                    resultado.getDate("FechaCompra")
                        .toLocalDate()
                        .format(DateTimeFormatter.ISO_LOCAL_DATE)
                ).append("|");

                respuesta.append(
                    resultado.getString("Juridica")
                ).append("|");

                respuesta.append(
                    resultado.getString("NombreEmpresa")
                );
            }

            if (respuesta.length() == 0) {
                return "SIN_DATOS";
            }

            return respuesta.toString();

        } catch (Exception e) {

            return "ERROR: " + e.getMessage();
        }
    }

    // CONSULTAR DETALLE DE UNA COMPRA
    public String consultarDetalleCompra(String noIngreso) {

        String sql = "{CALL SP_ConsultarDetalleCompra(?)}";

        StringBuilder respuesta = new StringBuilder();

        try (
            Connection conexion = ConexionSQL.conectar();
            CallableStatement comando =
                conexion.prepareCall(sql)
        ) {

            comando.setString(1, noIngreso);

            try (ResultSet resultado = comando.executeQuery()) {

                while (resultado.next()) {

                    if (respuesta.length() > 0) {
                        respuesta.append(";");
                    }

                    respuesta.append(
                        resultado.getString("Ingreso")
                    ).append("|");

                    respuesta.append(
                        resultado.getDate("FechaCompra")
                            .toLocalDate()
                            .format(DateTimeFormatter.ISO_LOCAL_DATE)
                    ).append("|");

                    respuesta.append(
                        resultado.getString("Juridica")
                    ).append("|");

                    respuesta.append(
                        resultado.getString("NombreEmpresa")
                    ).append("|");

                    respuesta.append(
                        resultado.getString("NoProducto")
                    ).append("|");

                    respuesta.append(
                        resultado.getString("NombreProducto")
                    ).append("|");

                    respuesta.append(
                        resultado.getInt("Cantidad")
                    );
                }
            }

            if (respuesta.length() == 0) {
                return "SIN_DATOS";
            }

            return respuesta.toString();

        } catch (Exception e) {

            return "ERROR: " + e.getMessage();
        }
    }
}
