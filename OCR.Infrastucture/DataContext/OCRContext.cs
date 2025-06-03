using Microsoft.EntityFrameworkCore;
using OCR.Domain.Entities;
using OCR.Infrastucture.Services;

namespace OCR.Infrastucture.DataContext
{
    public class OCRContext : DbContext
    {
        private readonly ITenantContextService _tenantContextService;

        // Propiedad para obtener el TenantId actual desde el servicio de contexto
        public int? CurrentTenantId => _tenantContextService?.CurrentTenantId;

        public OCRContext(DbContextOptions<OCRContext> options, ITenantContextService tenantContextService = null) 
            : base(options)
        {
            _tenantContextService = tenantContextService;
        }

        // DbSets para todas las entidades
        public DbSet<Permiso> Permisos { get; set; }
        public DbSet<Recurso> Recursos { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<RolPermiso> RolesPermisos { get; set; }
        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<UsuarioRol> UsuariosRoles { get; set; }
        public DbSet<UsuarioTenant> UsuariosTenant { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de la entidad Tenant
            ConfigureTenant(modelBuilder);

            // Configuración de la entidad Usuario
            ConfigureUsuario(modelBuilder);

            // Configuración de la entidad Rol
            ConfigureRol(modelBuilder);

            // Configuración de la entidad Permiso
            ConfigurePermiso(modelBuilder);

            // Configuración de la entidad Recurso
            ConfigureRecurso(modelBuilder);

            // Configuración de relaciones muchos a muchos
            ConfigureUsuarioRol(modelBuilder);
            ConfigureRolPermiso(modelBuilder);
            ConfigureUsuarioTenant(modelBuilder);

            // Configurar filtros globales para multitenancy
            ConfigureGlobalFilters(modelBuilder);

            // Configurar índices para mejor rendimiento
            ConfigureIndexes(modelBuilder);
        }

        private void ConfigureTenant(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tenant>(entity =>
            {
                entity.HasKey(t => t.Id);
                
                entity.Property(t => t.Nombre)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(t => t.Descripcion)
                    .HasMaxLength(500);

                entity.Property(t => t.Clave)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(t => t.Activo)
                    .IsRequired()
                    .HasDefaultValue(true);

                entity.Property(t => t.FechaCreacion)
                    .IsRequired()
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(t => t.FechaModificacion);

                entity.Property(t => t.InformacionContacto)
                    .HasMaxLength(1000);

                // Índices únicos
                entity.HasIndex(t => t.Nombre)
                    .IsUnique()
                    .HasDatabaseName("IX_Tenant_Nombre");

                entity.HasIndex(t => t.Clave)
                    .IsUnique()
                    .HasDatabaseName("IX_Tenant_Clave");
            });
        }

        private void ConfigureUsuario(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasKey(u => u.Id);

                entity.Property(u => u.Email)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(u => u.PasswordHash)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(u => u.PasswordSalt)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(u => u.Nombre)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(u => u.Apellido)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(u => u.Activo)
                    .IsRequired()
                    .HasDefaultValue(true);

                entity.Property(u => u.FechaCreacion)
                    .IsRequired()
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                // Índice único para el email
                entity.HasIndex(u => u.Email)
                    .IsUnique()
                    .HasDatabaseName("IX_Usuario_Email");
            });
        }

        private void ConfigureRol(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Rol>(entity =>
            {
                entity.HasKey(r => r.Id);

                entity.Property(r => r.Nombre)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(r => r.Descripcion)
                    .HasMaxLength(500);

                entity.Property(r => r.Clave)
                    .IsRequired()
                    .HasMaxLength(50);

                // Índice único para la clave del rol
                entity.HasIndex(r => r.Clave)
                    .IsUnique()
                    .HasDatabaseName("IX_Rol_Clave");
            });
        }

        private void ConfigurePermiso(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Permiso>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Nombre)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(p => p.Descripcion)
                    .HasMaxLength(500);

                entity.Property(p => p.Clave)
                    .IsRequired()
                    .HasMaxLength(50);

                // Índice único para la clave del permiso
                entity.HasIndex(p => p.Clave)
                    .IsUnique()
                    .HasDatabaseName("IX_Permiso_Clave");
            });
        }

        private void ConfigureRecurso(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Recurso>(entity =>
            {
                entity.HasKey(r => r.Id);

                entity.Property(r => r.Clave)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(r => r.Descripcion)
                    .HasMaxLength(500);

                entity.Property(r => r.TenantId)
                    .IsRequired();

                // Relación con Tenant
                //entity.HasOne(r => r.Tenant)
                //    .WithMany()
                //    .HasForeignKey(r => r.TenantId)
                //    .OnDelete(DeleteBehavior.Cascade);

                // Índice para TenantId para mejor rendimiento en consultas
                entity.HasIndex(r => r.TenantId)
                    .HasDatabaseName("IX_Recurso_TenantId");

                // Índice único para la clave del recurso por tenant
                entity.HasIndex(r => new { r.TenantId, r.Clave })
                    .IsUnique()
                    .HasDatabaseName("IX_Recurso_TenantId_Clave");
            });
        }

        private void ConfigureUsuarioRol(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UsuarioRol>(entity =>
            {
                // Clave primaria compuesta
                entity.HasKey(ur => new { ur.UsuarioId, ur.RolId });

                entity.Property(ur => ur.FechaAsignacion)
                    .IsRequired()
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                // Índices para mejor rendimiento
                entity.HasIndex(ur => ur.UsuarioId)
                    .HasDatabaseName("IX_UsuarioRol_UsuarioId");

                entity.HasIndex(ur => ur.RolId)
                    .HasDatabaseName("IX_UsuarioRol_RolId");
            });
        }

        private void ConfigureRolPermiso(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RolPermiso>(entity =>
            {
                // Clave primaria compuesta
                entity.HasKey(rp => new { rp.RolId, rp.PermisoId });

                // Índices para mejor rendimiento
                entity.HasIndex(rp => rp.RolId)
                    .HasDatabaseName("IX_RolPermiso_RolId");

                entity.HasIndex(rp => rp.PermisoId)
                    .HasDatabaseName("IX_RolPermiso_PermisoId");
            });
        }

        private void ConfigureUsuarioTenant(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UsuarioTenant>(entity =>
            {
                // Clave primaria compuesta
                entity.HasKey(ut => new { ut.UsuarioId, ut.TenantId });

                entity.Property(ut => ut.FechaAsignacion)
                    .IsRequired()
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(ut => ut.Activo)
                    .IsRequired()
                    .HasDefaultValue(true);

                // Índices para mejor rendimiento
                entity.HasIndex(ut => ut.UsuarioId)
                    .HasDatabaseName("IX_UsuarioTenant_UsuarioId");

                entity.HasIndex(ut => ut.TenantId)
                    .HasDatabaseName("IX_UsuarioTenant_TenantId");

                entity.HasIndex(ut => new { ut.TenantId, ut.Activo })
                    .HasDatabaseName("IX_UsuarioTenant_TenantId_Activo");
            });
        }

        private void ConfigureGlobalFilters(ModelBuilder modelBuilder)
        {
            // Filtro global para multitenancy en la entidad Recurso
            // Solo se aplica si CurrentTenantId tiene valor (usuario autenticado)
            modelBuilder.Entity<Recurso>()
                .HasQueryFilter(r => CurrentTenantId == null || r.TenantId == CurrentTenantId);

            // Nota: No aplicamos filtro global a Usuario porque necesitamos poder
            // consultar usuarios para autenticación antes de tener TenantId
            // El filtrado de usuarios se manejará en los repositorios específicos
        }

        private void ConfigureIndexes(ModelBuilder modelBuilder)
        {
            // Índices adicionales para mejorar el rendimiento de consultas comunes

            // Índice compuesto para UsuarioTenant activos por tenant
            modelBuilder.Entity<UsuarioTenant>()
                .HasIndex(ut => new { ut.TenantId, ut.Activo, ut.UsuarioId })
                .HasDatabaseName("IX_UsuarioTenant_Composite");
        }

        public override int SaveChanges()
        {
            // Aplicar TenantId automáticamente a entidades que lo requieran
            ApplyTenantIdToEntities();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Aplicar TenantId automáticamente a entidades que lo requieran
            ApplyTenantIdToEntities();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void ApplyTenantIdToEntities()
        {
            if (CurrentTenantId.HasValue)
            {
                var entries = ChangeTracker.Entries()
                    .Where(e => e.State == EntityState.Added && e.Entity is Recurso);

                foreach (var entry in entries)
                {
                    if (entry.Entity is Recurso recurso && recurso.TenantId == 0)
                    {
                        recurso.TenantId = CurrentTenantId.Value;
                    }
                }
            }
        }
    }
}
