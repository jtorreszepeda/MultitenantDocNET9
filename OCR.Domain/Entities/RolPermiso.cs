using System.ComponentModel.DataAnnotations.Schema;

namespace OCR.Domain.Entities
{
    public class RolPermiso
    {
        public int RolId { get; set; }
        public int PermisoId { get; set; }

        // Propiedades de navegación
        [ForeignKey("RolId")]
        public Rol Rol { get; set; } = null!;

        [ForeignKey("PermisoId")]
        public Permiso Permiso { get; set; } = null!;
    }
}