using System.ComponentModel.DataAnnotations.Schema;

namespace OCR.Domain.Entities
{
    public class UsuarioRol
    {
        public int UsuarioId { get; set; }
        public int RolId { get; set; }
        public DateTime FechaAsignacion { get; set; } = DateTime.UtcNow;

        // Propiedades de navegación
        [ForeignKey("UsuarioId")]
        public virtual Usuario Usuario { get; set; } = null!;
        
        [ForeignKey("RolId")]
        public virtual Rol Rol { get; set; } = null!;
    }
}