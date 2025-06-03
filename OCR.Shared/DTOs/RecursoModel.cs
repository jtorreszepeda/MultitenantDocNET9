namespace OCR.Shared.DTOs
{
    public class RecursoModel
    {
        public int Id { get; set; }
        public string Clave { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int TenantId { get; set; }
    }
} 