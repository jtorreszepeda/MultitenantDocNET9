using Mapster;
using OCR.Domain.Entities;
using OCR.Shared.DTOs;
using OCR.Domain.Interfaces;

namespace OCR.WebAPI.Mappers
{
    public static class DtoToEntityMappingConfig
    {
        public static void Configure()
        {
            // UsuarioModel -> Usuario (configuración sin hash de contraseña)
            TypeAdapterConfig<UsuarioModel, Usuario>
                .NewConfig()
                .Map(dest => dest.Apellido, src => src.Apellido ?? string.Empty)  // Transformación: manejo de nulos
                .Map(dest => dest.Email, src => src.Email ?? string.Empty)       // Asegurar que Email no sea null
                .Map(dest => dest.Nombre, src => src.Nombre ?? string.Empty)     // Asegurar que Nombre no sea null
                .Ignore(dest => dest.PasswordHash)        // Se manejará manualmente donde se necesite
                .Ignore(dest => dest.PasswordSalt)        // Se manejará manualmente donde se necesite
                .Map(dest => dest.FechaCreacion, src => DateTime.UtcNow)       // Forzar UTC para PostgreSQL
                .Ignore(dest => dest.FechaModificacion)   // Se asigna automáticamente en el repositorio
                .Ignore(dest => dest.UsuarioRoles)        // Relaciones se manejan por separado
                .Ignore(dest => dest.UsuarioTenants);     // Relaciones se manejan por separado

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

            // RecursoModel -> Recurso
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

        /// <summary>
        /// Configura el mapeo de UsuarioModel a Usuario con hash de contraseña
        /// Este método debe usarse cuando se tiene acceso al IPasswordHasher
        /// </summary>
        /// <param name="passwordHasher">Servicio de hash de contraseñas</param>
        /// <param name="usuarioModel">Modelo de usuario de entrada</param>
        /// <param name="usuario">Entidad de usuario de salida</param>
        public static void MapUsuarioWithPassword(IPasswordHasher passwordHasher, UsuarioModel usuarioModel, Usuario usuario)
        {
            // Aplicar el mapeo base
            usuarioModel.Adapt(usuario);
            
            // Configurar fechas en UTC para evitar problemas con PostgreSQL
            if (usuarioModel.Id == 0) // Es una creación
            {
                usuario.FechaCreacion = DateTime.UtcNow;
                usuario.FechaModificacion = null;
            }
            else // Es una actualización
            {
                // No modificar FechaCreacion en actualizaciones
                // FechaModificacion se establecerá en el interactor
                usuario.FechaModificacion = DateTime.UtcNow;
            }
            
            // Configurar hash de contraseña si se proporciona
            if (!string.IsNullOrEmpty(usuarioModel.Password))
            {
                var (passwordHash, passwordSalt) = passwordHasher.HashPassword(usuarioModel.Password);
                usuario.PasswordHash = passwordHash;
                usuario.PasswordSalt = passwordSalt;
            }
            else
            {
                usuario.PasswordHash = string.Empty;
                usuario.PasswordSalt = string.Empty;
            }
        }
    }
}
