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
                .Map(dest => dest.Roles, src => src.UsuarioRoles.Select(ur => ur.Rol.Nombre))
                .Map(dest => dest.TenantNombre, src => src.UsuarioTenants
                    .Where(ut => ut.Activo)
                    .Select(ut => ut.Tenant.Nombre)
                    .FirstOrDefault() ?? string.Empty)
                .Ignore(dest => dest.UltimoAcceso); // Se manejará por separado en la lógica de negocio

            // Tenant Entity -> TenantModel
            TypeAdapterConfig<Tenant, TenantModel>
                .NewConfig()
                .Ignore(dest => dest.CantidadUsuarios); // Se calculará por separado cuando sea necesario

            // Rol Entity -> RolModel
            TypeAdapterConfig<Rol, RolModel>
                .NewConfig()
                .Map(dest => dest.Descripcion, src => src.Descripcion ?? string.Empty);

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
                .Map(dest => dest.Id, src => src.Rol.Id)
                .Map(dest => dest.Nombre, src => src.Rol.Nombre)
                .Map(dest => dest.Descripcion, src => src.Rol.Descripcion ?? string.Empty)
                .Map(dest => dest.Clave, src => src.Rol.Clave);

            // UsuarioTenant Entity -> TenantModel (para obtener tenants de un usuario)
            TypeAdapterConfig<UsuarioTenant, TenantModel>
                .NewConfig()
                .Map(dest => dest.Id, src => src.Tenant.Id)
                .Map(dest => dest.Nombre, src => src.Tenant.Nombre)
                .Map(dest => dest.Clave, src => src.Tenant.Clave)
                .Map(dest => dest.Descripcion, src => src.Tenant.Descripcion)
                .Map(dest => dest.Activo, src => src.Tenant.Activo)
                .Map(dest => dest.FechaCreacion, src => src.Tenant.FechaCreacion)
                .Ignore(dest => dest.CantidadUsuarios); // Se calculará por separado si es necesario

            // Configuración global para ignorar propiedades de auditoría comunes
            TypeAdapterConfig.GlobalSettings.Default
                .IgnoreNullValues(true)
                .PreserveReference(true);
        }
    }
}
