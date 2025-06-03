namespace OCR.Domain.Entities
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string PasswordSalt { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public string? Apellido { get; set; }
        public bool Activo { get; set; } = true;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaModificacion { get; set; }

        // Propiedades de navegación para relaciones (opcionales en esta fase)
        public virtual ICollection<UsuarioRol> UsuarioRoles { get; set; } = null!;
        public virtual ICollection<UsuarioTenant> UsuarioTenants { get; set; } = null!;

        public Usuario()
        {
            UsuarioRoles = new HashSet<UsuarioRol>();
            UsuarioTenants = new HashSet<UsuarioTenant>();
        }
    }
}