namespace OCR.Domain.Entities
{
    public class Rol
    {
        public int Id { get; set; }
        public string Clave { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public string? Descripcion { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaModificacion { get; set; }

        // Propiedades de navegación para relaciones
        public virtual ICollection<UsuarioRol> UsuarioRoles { get; set; } = null!;
        public virtual ICollection<RolPermiso> RolPermisos { get; set; } = null!;

        public Rol()
        {
            UsuarioRoles = new HashSet<UsuarioRol>();
            RolPermisos = new HashSet<RolPermiso>();
        }
    }
}