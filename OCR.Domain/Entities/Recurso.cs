using System.Text.Json.Serialization;

namespace OCR.Domain.Entities
{
    public class Recurso
    {
        public int Id { get; set; }
        public string Clave { get; set; } = null!;
        public string? Descripcion { get; set; } = null!;
        public int TenantId { get; set; }

        // Propiedad de navegación
        //public virtual Tenant Tenant { get; set; } = null!;
    }
}
