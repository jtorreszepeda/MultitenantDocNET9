using System.ComponentModel.DataAnnotations;

namespace OCR.Shared.DTOs
{
    public class PermisoModel
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "El nombre del permiso es requerido")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "La descripción del permiso es requerida")]
        [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres")]
        public string Descripcion { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "La clave del permiso es requerida")]
        [StringLength(50, ErrorMessage = "La clave no puede exceder 50 caracteres")]
        [RegularExpression(@"^[A-Z_]+$", ErrorMessage = "La clave debe contener solo letras mayúsculas y guiones bajos")]
        public string Clave { get; set; } = string.Empty;
        
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
} 