using System.ComponentModel.DataAnnotations;

namespace OCR.Domain.Entities
{
    public class Login
    {
        [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es requerida")]
        [MinLength(5, ErrorMessage = "La contraseña debe tener al menos 5 caracteres")]
        public string Password { get; set; } = string.Empty;
    }
}
