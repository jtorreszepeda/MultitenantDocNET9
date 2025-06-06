using System.ComponentModel.DataAnnotations;

namespace OCR.Shared.DTOs
{
    public class UsuarioModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es requerido")]
        [StringLength(50, ErrorMessage = "El apellido no puede exceder 50 caracteres")]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        public string Email { get; set; } = string.Empty;


        public bool Activo { get; set; } = true;
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime? FechaModificacion { get; set; }
        public string TenantNombre { get; set; } = string.Empty;
        public Dictionary<int, string> Roles { get; set; } = new();

        // Lista de IDs de roles para facilitar la actualización
        public List<int> RolesIds { get; set; } = new List<int>();

        // Contraseña opcional - solo requerida en el frontend durante registro
        public string Password { get; set; } = string.Empty;

        // Confirmación de contraseña opcional - solo requerida en el frontend durante registro
        public string PasswordConfirm { get; set; } = string.Empty;
    }
} 