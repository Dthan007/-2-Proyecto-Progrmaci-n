
using System.ComponentModel.DataAnnotations;

namespace SistemaWebClientes.Models
{
    public class RegistroViewModel
    {
        [Required(ErrorMessage = "Debe ingresar su identificación.")]
        public string Identificacion { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar su nombre.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar su primer apellido.")]
        public string PrimerApellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar su segundo apellido.")]
        public string SegundoApellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar su correo electrónico.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
        public string CorreoElectronico { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar un usuario.")]
        public string Usuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar una contraseña.")]
        [DataType(DataType.Password)]
        public string Contrasena { get; set; } = string.Empty;
    }
}
