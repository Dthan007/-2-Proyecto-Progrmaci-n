
package BLL;

public class ProductoValidacion
{
    public String validar(String[] datos)
    {
        if (datos == null || datos.length < 2)
        {
            return "DATO INVÁLIDO: Trama incompleta.";
        }

        if (datos[0] == null || !datos[0].equals("PRODUCTO"))
        {
            return "DATO INVÁLIDO: Tipo de operación incorrecto.";
        }

        if (datos[1] == null || datos[1].isEmpty())
        {
            return "DATO INVÁLIDO: Transacción vacía.";
        }

        // TRANSACCIÓN
        if (!datos[1].equals("0") &&
            !datos[1].equals("1") &&
            !datos[1].equals("2"))
        {
            return "DATO INVÁLIDO: Transacción no válida.";
        }

        // CONSULTAR PRODUCTOS
        if (datos[1].equals("2"))
        {
            if (datos.length != 2)
            {
                return "DATO INVÁLIDO: Trama de consulta incorrecta.";
            }

            return "OK";
        }

        // REGISTRO Y MODIFICACIÓN
        if (datos.length != 5)
        {
            return "DATO INVÁLIDO: Debe completar todos los campos.";
        }

        // PRODUCTO
        if (datos[2] == null || !datos[2].matches("\\d{10}") ||
            datos[2].equals("0000000000"))
        {
            return "DATO INVÁLIDO: Código de producto incorrecto.";
        }

        // NOMBRE
        if (datos[3] == null || datos[3].trim().isEmpty())
        {
            return "DATO INVÁLIDO: Nombre incorrecto.";
        }

        if (!datos[3].matches(".*[a-zA-ZáéíóúÁÉÍÓÚñÑ].*"))
        {
            return "DATO INVÁLIDO: El nombre debe contener al menos una letra.";
        }

        // PRECIO
        if (datos[4] == null || !datos[4].matches("\\d{8}") ||
            datos[4].equals("00000000"))
        {
            return "DATO INVÁLIDO: Precio incorrecto.";
        }

        return "OK";
    }
}
