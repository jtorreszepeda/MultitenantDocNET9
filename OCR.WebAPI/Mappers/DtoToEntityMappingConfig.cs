using Mapster;
using OCR.Domain.Entities;
using OCR.Shared.DTOs;

namespace OCR.WebAPI.Mappers
{
    public static class DtoToEntityMappingConfig
    {
        public static void Configure()
        {
            // UsuarioRegistroModel -> Usuario
            TypeAdapterConfig<UsuarioRegistroModel, Usuario>
                .NewConfig()
                .Ignore(dest => dest.Id)
                .Ignore(dest => dest.PasswordHash)
                .Ignore(dest => dest.PasswordSalt)
                .Ignore(dest => dest.FechaCreacion)
                .Ignore(dest => dest.FechaModificacion)
                .Ignore(dest => dest.UsuarioRoles)
                .Ignore(dest => dest.UsuarioTenants)
                .Map(dest => dest.Apellido, src => src.Apellido ?? string.Empty);

            // TenantRegistroModel -> Tenant (mapeo especial por nombres diferentes)
            TypeAdapterConfig<TenantRegistroModel, Tenant>
                .NewConfig()
                .Ignore(dest => dest.Id)
                .Map(dest => dest.Nombre, src => src.TenantNombre)
                .Map(dest => dest.Clave, src => src.TenantClave)
                .Map(dest => dest.Descripcion, src => src.TenantDescripcion)
                .Map(dest => dest.FechaCreacion, src => DateTime.UtcNow)
                .Ignore(dest => dest.FechaModificacion)
                .Map(dest => dest.Activo, src => true)
                .Ignore(dest => dest.InformacionContacto);

            // RolModel -> Rol (para creación/edición de roles)
            TypeAdapterConfig<RolModel, Rol>
                .NewConfig()
                .Ignore(dest => dest.Id)
                .Map(dest => dest.FechaCreacion, src => DateTime.UtcNow)
                .Ignore(dest => dest.FechaModificacion)
                .Ignore(dest => dest.UsuarioRoles)
                .Ignore(dest => dest.RolPermisos);

            // PermisoModel -> Permiso (para creación/edición de permisos)
            TypeAdapterConfig<PermisoModel, Permiso>
                .NewConfig()
                .Ignore(dest => dest.Id)
                .Map(dest => dest.FechaCreacion, src => DateTime.UtcNow)
                .Ignore(dest => dest.FechaModificacion)
                .Ignore(dest => dest.RolPermisos);

            // LoginDto -> Recurso
            TypeAdapterConfig<RecursoModel, Recurso>
                .NewConfig()
                .Ignore(dest => dest.Id);

            // LoginDto -> Usuario (solo para validación de email)
            TypeAdapterConfig<LoginDto, Usuario>
                .NewConfig()
                .Ignore(dest => dest.Id)
                .Ignore(dest => dest.Nombre)
                .Ignore(dest => dest.Apellido)
                .Ignore(dest => dest.PasswordHash)
                .Ignore(dest => dest.PasswordSalt)
                .Ignore(dest => dest.Activo)
                .Ignore(dest => dest.FechaCreacion)
                .Ignore(dest => dest.FechaModificacion)
                .Ignore(dest => dest.UsuarioRoles)
                .Ignore(dest => dest.UsuarioTenants);

            // UsuarioModel -> Usuario (para actualizaciones parciales)
            TypeAdapterConfig<UsuarioModel, Usuario>
                .NewConfig()
                .Ignore(dest => dest.PasswordHash)
                .Ignore(dest => dest.PasswordSalt)
                .Ignore(dest => dest.FechaCreacion)
                .Map(dest => dest.FechaModificacion, src => DateTime.UtcNow)
                .Ignore(dest => dest.UsuarioRoles)
                .Ignore(dest => dest.UsuarioTenants);

            // TenantModel -> Tenant (para actualizaciones parciales)
            TypeAdapterConfig<TenantModel, Tenant>
                .NewConfig()
                .Ignore(dest => dest.FechaCreacion)
                .Map(dest => dest.FechaModificacion, src => DateTime.UtcNow)
                .Ignore(dest => dest.InformacionContacto);

            // Configuración global para propiedades de auditoría
            TypeAdapterConfig.GlobalSettings.Default
                .IgnoreNullValues(true)
                .PreserveReference(true);
        }
    }
}
