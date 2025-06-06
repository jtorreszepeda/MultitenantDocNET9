using Mapster;
using OCR.Domain.Entities;
using OCR.Shared.DTOs;

namespace OCR.WebAPI.Mappers
{
    public static class EntityToDtoMappingConfig
    {
        public static void Configure()
        {
            // Usuario Entity -> UsuarioModel
            TypeAdapterConfig<Usuario, UsuarioModel>
                .NewConfig()
                .Map(dest => dest.Email, src => src.Email ?? string.Empty)
                .Map(dest => dest.Nombre, src => src.Nombre ?? string.Empty)
                .Map(dest => dest.Apellido, src => src.Apellido ?? string.Empty)
                .Map(dest => dest.TenantNombre, src => src.UsuarioTenants != null 
                    ? src.UsuarioTenants
                        .Where(ut => ut.Activo && ut.Tenant != null)
                        .Select(ut => ut.Tenant.Nombre)
                        .FirstOrDefault() ?? string.Empty
                    : string.Empty)
                .Map(dest => dest.Roles, src => src.UsuarioRoles != null 
                    ? src.UsuarioRoles
                        .Where(ur => ur.Rol != null)
                        .ToDictionary(ur => ur.Rol.Id, ur => ur.Rol.Nombre ?? string.Empty)
                    : new Dictionary<int, string>())
                .Map(dest => dest.RolesIds, src => src.UsuarioRoles != null 
                    ? src.UsuarioRoles
                        .Where(ur => ur.Rol != null)
                        .Select(ur => ur.Rol.Id)
                        .ToList()
                    : new List<int>())
                .Ignore(dest => dest.Password) // Solo se usa para entrada de datos
                .Ignore(dest => dest.PasswordConfirm); // Solo se usa para entrada de datos

            // Tenant Entity -> TenantModel
            TypeAdapterConfig<Tenant, TenantModel>
                .NewConfig()
                .Ignore(dest => dest.CantidadUsuarios); // Se calculará por separado cuando sea necesario

            // Rol Entity -> RolModel
            TypeAdapterConfig<Rol, RolModel>
                .NewConfig()
                .Map(dest => dest.Descripcion, src => src.Descripcion ?? string.Empty)
                .Map(dest => dest.Permisos, src => src.RolPermisos != null 
                    ? src.RolPermisos
                        .Where(rp => rp.Permiso != null)
                        .Select(rp => rp.Permiso.Adapt<PermisoModel>())
                        .ToList()
                    : new List<PermisoModel>())
                .Map(dest => dest.PermisosIds, src => src.RolPermisos != null 
                    ? src.RolPermisos
                        .Where(rp => rp.Permiso != null)
                        .Select(rp => rp.Permiso.Id)
                        .ToList()
                    : new List<int>());

            // Permiso Entity -> PermisoModel
            TypeAdapterConfig<Permiso, PermisoModel>
                .NewConfig()
                .Map(dest => dest.Descripcion, src => src.Descripcion ?? string.Empty);

            // Recurso Entity -> RecursoModel
            TypeAdapterConfig<Recurso, RecursoModel>
                .NewConfig()
                .Map(dest => dest.Descripcion, src => src.Descripcion ?? string.Empty);

            // UsuarioRol Entity -> RolModel (para obtener roles de un usuario)
            TypeAdapterConfig<UsuarioRol, RolModel>
                .NewConfig()
                .Map(dest => dest.Id, src => src.Rol != null ? src.Rol.Id : 0)
                .Map(dest => dest.Nombre, src => src.Rol != null ? src.Rol.Nombre ?? string.Empty : string.Empty)
                .Map(dest => dest.Descripcion, src => src.Rol != null ? src.Rol.Descripcion ?? string.Empty : string.Empty)
                .Map(dest => dest.Clave, src => src.Rol != null ? src.Rol.Clave ?? string.Empty : string.Empty);

            // UsuarioTenant Entity -> TenantModel (para obtener tenants de un usuario)
            TypeAdapterConfig<UsuarioTenant, TenantModel>
                .NewConfig()
                .Map(dest => dest.Id, src => src.Tenant != null ? src.Tenant.Id : 0)
                .Map(dest => dest.Nombre, src => src.Tenant != null ? src.Tenant.Nombre ?? string.Empty : string.Empty)
                .Map(dest => dest.Clave, src => src.Tenant != null ? src.Tenant.Clave ?? string.Empty : string.Empty)
                .Map(dest => dest.Descripcion, src => src.Tenant != null ? src.Tenant.Descripcion ?? string.Empty : string.Empty)
                .Map(dest => dest.Activo, src => src.Tenant != null ? src.Tenant.Activo : false)
                .Map(dest => dest.FechaCreacion, src => src.Tenant != null ? src.Tenant.FechaCreacion : DateTime.MinValue)
                .Ignore(dest => dest.CantidadUsuarios); // Se calculará por separado si es necesario

            // Configuración global para ignorar propiedades de auditoría comunes
            TypeAdapterConfig.GlobalSettings.Default
                .IgnoreNullValues(true)
                .PreserveReference(true);
        }
    }
}
