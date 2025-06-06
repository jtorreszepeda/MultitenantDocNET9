using System.ComponentModel.DataAnnotations;

namespace OCR.Shared.DTOs
{
    public class RolModel
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "El nombre del rol es requerido")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "La descripción del rol es requerida")]
        [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres")]
        public string Descripcion { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "La clave del rol es requerida")]
        [StringLength(50, ErrorMessage = "La clave no puede exceder 50 caracteres")]
        [RegularExpression(@"^[A-Z_]+$", ErrorMessage = "La clave debe contener solo letras mayúsculas y guiones bajos")]
        public string Clave { get; set; } = string.Empty;

        // Propiedades para manejar permisos asociados
        public List<PermisoModel> Permisos { get; set; } = new List<PermisoModel>();
        
        // Lista de IDs de permisos para facilitar la actualización
        public List<int> PermisosIds { get; set; } = new List<int>();
    }
} 