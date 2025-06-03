using System.ComponentModel.DataAnnotations;

namespace OCR.Shared.DTOs
{
    public class TenantRegistroModel
    {
        // Información del Tenant
        [Required(ErrorMessage = "El nombre de la organización es requerido")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string TenantNombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La clave de la organización es requerida")]
        [StringLength(50, ErrorMessage = "La clave no puede exceder 50 caracteres")]
        [RegularExpression(@"^[a-z0-9-]+$", ErrorMessage = "La clave solo puede contener letras minúsculas, números y guiones")]
        public string TenantClave { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres")]
        public string TenantDescripcion { get; set; } = string.Empty;

        // Información del Administrador
        [Required(ErrorMessage = "El nombre del administrador es requerido")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        public string AdminNombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido del administrador es requerido")]
        [StringLength(50, ErrorMessage = "El apellido no puede exceder 50 caracteres")]
        public string AdminApellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email del administrador es requerido")]
        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        public string AdminEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es requerida")]
        //TODO: Descomentar y ajustar las reglas de validación según sea necesario
        //[StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 100 caracteres")]
        //[RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]",
        //ErrorMessage = "La contraseña debe contener al menos: 1 minúscula, 1 mayúscula, 1 número y 1 carácter especial")]
        public string AdminPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "La confirmación de contraseña es requerida")]
        public string AdminPasswordConfirm { get; set; } = string.Empty;
    }
}