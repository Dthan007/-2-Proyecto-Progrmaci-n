
using System.ComponentModel.DataAnnotations;

namespace SistemaWebClientes.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Debe ingresar su usuario.")] //evita enviar campos vacios
        public string Usuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar su contraseña.")]//Required: evita enviar campos vacios
        [DataType(DataType.Password)] //identifica la contraseña como un campo de tipo contraseña.
        public string Contrasena { get; set; } = string.Empty;

        //aqui no se cifra
    }
}
