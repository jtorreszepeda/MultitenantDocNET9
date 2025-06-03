using System.ComponentModel.DataAnnotations;

namespace OCR.Shared.DTOs
{
    public class TenantModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la organización es requerido")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;


        [Required(ErrorMessage = "La clave de la organización es requerida")]
        [StringLength(50, ErrorMessage = "La clave no puede exceder 50 caracteres")]
        [RegularExpression(@"^[a-z0-9-]+$", ErrorMessage = "La clave solo puede contener letras minúsculas, números y guiones")]
        public string Clave { get; set; } = string.Empty;


        [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres")]
        public string Descripcion { get; set; } = string.Empty;


        public bool Activo { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public int CantidadUsuarios { get; set; } = 0;
    }
} 