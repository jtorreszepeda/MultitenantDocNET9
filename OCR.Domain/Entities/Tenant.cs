namespace OCR.Domain.Entities
{
    public class Tenant
    {
        public int Id { get; set; }
        public string Clave { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public bool Activo { get; set; } = true;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaModificacion { get; set; }
        public string? InformacionContacto { get; set; }
    }
}
