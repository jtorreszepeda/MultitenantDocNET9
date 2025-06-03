using System.ComponentModel.DataAnnotations.Schema;

namespace OCR.Domain.Entities
{
    public class UsuarioTenant
    {
        public int UsuarioId { get; set; }
        public int TenantId { get; set; }
        public DateTime FechaAsignacion { get; set; } = DateTime.UtcNow;
        public bool Activo { get; set; } = true;

        // Propiedades de navegación
        [ForeignKey("UsuarioId")]
        public virtual Usuario Usuario { get; set; } = null!;
        [ForeignKey("TenantId")]
        public virtual Tenant Tenant { get; set; } = null!;
    }
}