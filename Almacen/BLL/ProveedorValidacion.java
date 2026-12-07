package BLL;

public class ProveedorValidacion
{
    public String validar(String[] datos)
    {
        if (datos == null || datos.length < 2)
        {
            return "La trama está incompleta";
        }

        // Identificador
        if (!datos[0].equals("PROVEEDOR"))
        {
            return "Operación no válida";
        }

        // Transacción
        if (!datos[1].equals("0") &&
            !datos[1].equals("1") &&
            !datos[1].equals("2"))
        {
            return "La transacción debe ser 0, 1 o 2";
        }

        // CONSULTAR PROVEEDORES
        if (datos[1].equals("2"))
        {
            if (datos.length != 2)
            {
                return "La trama de consulta es incorrecta";
            }

            return "OK";
        }

        // REGISTRO Y MODIFICACIÓN
        if (datos.length != 8)
        {
            return "La trama debe contener 8 datos";
        }

        // ID Jurídica
        if (datos[2].isEmpty() ||
            !datos[2].matches("\\d{10}"))
        {
            return "La identificación jurídica debe contener 10 números";
        }

        // Nombre empresa
        if (datos[3].isEmpty() || datos[3].length() > 100)
        {
            return "El nombre de la empresa no puede superar 100 caracteres";
        }

        // Nombre contacto
        if (datos[4].isEmpty() || datos[4].length() > 75)
        {
            return "El nombre del contacto no puede superar 75 caracteres";
        }

        // Teléfono
        if (!datos[5].matches("\\d{8}"))
        {
            return "El teléfono debe contener 8 números";
        }

        // Correo
        if (datos[6].isEmpty() ||
            datos[6].length() > 75 ||
            !datos[6].matches("^[A-Za-z0-9+_.-]+@[A-Za-z0-9.-]+$"))
        {
            return "El correo no tiene un formato válido";
        }

        // Estado
        if (!datos[7].equals("0") && !datos[7].equals("1"))
        {
            return "El estado debe ser 0 o 1";
        }

        return "OK";
    }
}//ProveedorValidacion.