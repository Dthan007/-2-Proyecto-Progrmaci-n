
using System.ComponentModel.DataAnnotations;

namespace SistemaWebAdministrador.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Ingrese su usuario")]
        public string Usuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese su contraseña")]
        [DataType(DataType.Password)]
        public string Contrasena { get; set; } = string.Empty;
    }
}
