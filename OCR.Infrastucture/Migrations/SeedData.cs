using Microsoft.EntityFrameworkCore;
using OCR.Domain.Entities;
using OCR.Domain.Interfaces;
using OCR.Infrastucture.DataContext;
using Microsoft.Extensions.Logging;

namespace OCR.Infrastucture.Migrations
{
    public static class SeedData
    {
        /// <summary>
        /// Inicializa los datos básicos del sistema si no existen
        /// </summary>
        /// <param name="context">Contexto de la base de datos</param>
        /// <param name="passwordHasher">Servicio para hash de contraseñas</param>
        /// <param name="logger">Logger para registrar actividad</param>
        public static async Task InicializarDatosAsync(OCRContext context, IPasswordHasher passwordHasher, ILogger logger)
        {
            try
            {
                // Verificar si ya existen datos
                if (await context.Permisos.AnyAsync() || await context.Roles.AnyAsync())
                {
                    logger.LogInformation("Los datos iniciales ya han sido creados anteriormente.");
                    return;
                }

                logger.LogInformation("Iniciando la creación de datos iniciales...");

                // 1. Crear Permisos Básicos
                await CrearPermisosBasicos(context, logger);

                // 2. Crear Roles Predeterminados
                await CrearRolesPredeterminados(context, logger);

                // Guardar permisos y roles antes de crear relaciones
                await context.SaveChangesAsync();
                logger.LogInformation("Permisos y roles guardados correctamente.");

                // 3. Asignar Permisos a Roles
                await AsignarPermisosARoles(context, logger);

                // 4. Crear Tenant por Defecto
                await CrearTenantPorDefecto(context, logger);

                // 5. Crear Usuario Administrador del Sistema
                await CrearAdministradorSistema(context, passwordHasher, logger);

                // Guardar tenant y usuario antes de crear relaciones
                await context.SaveChangesAsync();
                logger.LogInformation("Tenant y usuario administrador guardados correctamente.");

                // 6. Asignar Roles y Tenant al Administrador
                await AsignarRolesYTenantAAdmin(context, logger);

                // Guardar todos los cambios finales
                await context.SaveChangesAsync();

                logger.LogInformation("Datos iniciales creados exitosamente.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al crear datos iniciales");
                throw;
            }
        }

        /// <summary>
        /// Crear permisos básicos del sistema
        /// </summary>
        private static async Task CrearPermisosBasicos(OCRContext context, ILogger logger)
        {
            logger.LogInformation("Creando permisos básicos...");

            var permisos = new List<Permiso>
            {
                // Permisos de Usuario
                new Permiso { Clave = "USUARIOS_LEER", Nombre = "Leer Usuarios", Descripcion = "Permite ver la lista de usuarios" },
                new Permiso { Clave = "USUARIOS_CREAR", Nombre = "Crear Usuarios", Descripcion = "Permite crear nuevos usuarios" },
                new Permiso { Clave = "USUARIOS_EDITAR", Nombre = "Editar Usuarios", Descripcion = "Permite modificar usuarios existentes" },
                new Permiso { Clave = "USUARIOS_ELIMINAR", Nombre = "Eliminar Usuarios", Descripcion = "Permite eliminar usuarios" },
                new Permiso { Clave = "USUARIOS_ASIGNAR_ROLES", Nombre = "Asignar Roles", Descripcion = "Permite asignar roles a usuarios" },

                // Permisos de Roles
                new Permiso { Clave = "ROLES_LEER", Nombre = "Leer Roles", Descripcion = "Permite ver la lista de roles" },
                new Permiso { Clave = "ROLES_CREAR", Nombre = "Crear Roles", Descripcion = "Permite crear nuevos roles" },
                new Permiso { Clave = "ROLES_EDITAR", Nombre = "Editar Roles", Descripcion = "Permite modificar roles existentes" },
                new Permiso { Clave = "ROLES_ELIMINAR", Nombre = "Eliminar Roles", Descripcion = "Permite eliminar roles" },

                // Permisos de Tenants
                new Permiso { Clave = "TENANTS_LEER", Nombre = "Leer Tenants", Descripcion = "Permite ver la lista de tenants" },
                new Permiso { Clave = "TENANTS_CREAR", Nombre = "Crear Tenants", Descripcion = "Permite crear nuevos tenants" },
                new Permiso { Clave = "TENANTS_EDITAR", Nombre = "Editar Tenants", Descripcion = "Permite modificar tenants existentes" },
                new Permiso { Clave = "TENANTS_ELIMINAR", Nombre = "Eliminar Tenants", Descripcion = "Permite eliminar tenants" },

                // Permisos de Recursos/OCR
                new Permiso { Clave = "RECURSOS_LEER", Nombre = "Leer Recursos", Descripcion = "Permite ver recursos de OCR" },
                new Permiso { Clave = "RECURSOS_CREAR", Nombre = "Crear Recursos", Descripcion = "Permite crear nuevos recursos de OCR" },
                new Permiso { Clave = "RECURSOS_EDITAR", Nombre = "Editar Recursos", Descripcion = "Permite modificar recursos de OCR" },
                new Permiso { Clave = "RECURSOS_ELIMINAR", Nombre = "Eliminar Recursos", Descripcion = "Permite eliminar recursos de OCR" },

                // Permisos Administrativos
                new Permiso { Clave = "ADMIN_SISTEMA", Nombre = "Administrador del Sistema", Descripcion = "Acceso total al sistema" },
                new Permiso { Clave = "CONFIGURACION_SISTEMA", Nombre = "Configuración del Sistema", Descripcion = "Permite modificar configuraciones del sistema" },

                // Permisos de Reportes
                new Permiso { Clave = "REPORTES_VER", Nombre = "Ver Reportes", Descripcion = "Permite ver reportes del sistema" },
                new Permiso { Clave = "REPORTES_EXPORTAR", Nombre = "Exportar Reportes", Descripcion = "Permite exportar reportes" }
            };

            await context.Permisos.AddRangeAsync(permisos);
            logger.LogInformation($"Creados {permisos.Count} permisos básicos.");
        }

        /// <summary>
        /// Crear roles predeterminados del sistema
        /// </summary>
        private static async Task CrearRolesPredeterminados(OCRContext context, ILogger logger)
        {
            logger.LogInformation("Creando roles predeterminados...");

            var roles = new List<Rol>
            {
                new Rol 
                { 
                    Clave = "SUPERADMIN", 
                    Nombre = "Super Administrador", 
                    Descripcion = "Administrador del sistema con acceso total. Puede gestionar todos los tenants." 
                },
                new Rol 
                { 
                    Clave = "ADMIN_TENANT", 
                    Nombre = "Administrador de Tenant", 
                    Descripcion = "Administrador de un tenant específico. Gestiona usuarios y recursos dentro de su tenant." 
                },
                new Rol 
                { 
                    Clave = "USUARIO_OPERADOR", 
                    Nombre = "Usuario Operador", 
                    Descripcion = "Usuario operativo que puede usar las funcionalidades de OCR." 
                },
                new Rol 
                { 
                    Clave = "USUARIO_CONSULTA", 
                    Nombre = "Usuario de Consulta", 
                    Descripcion = "Usuario con acceso de solo lectura a los recursos del tenant." 
                },
                new Rol 
                { 
                    Clave = "INVITADO", 
                    Nombre = "Invitado", 
                    Descripcion = "Acceso limitado para usuarios invitados." 
                }
            };

            await context.Roles.AddRangeAsync(roles);
            logger.LogInformation($"Creados {roles.Count} roles predeterminados.");
        }

        /// <summary>
        /// Asignar permisos a los roles creados
        /// </summary>
        private static async Task AsignarPermisosARoles(OCRContext context, ILogger logger)
        {
            logger.LogInformation("Asignando permisos a roles...");

            // Cargar todos los permisos y roles para hacer las asignaciones
            var permisos = await context.Permisos.ToListAsync();
            var roles = await context.Roles.ToListAsync();

            var rolPermisos = new List<RolPermiso>();

            // SuperAdmin - Todos los permisos
            var superAdminRol = roles.First(r => r.Clave == "SUPERADMIN");
            foreach (var permiso in permisos)
            {
                rolPermisos.Add(new RolPermiso { RolId = superAdminRol.Id, PermisoId = permiso.Id });
            }

            // Admin Tenant - Permisos de gestión dentro del tenant
            var adminTenantRol = roles.First(r => r.Clave == "ADMIN_TENANT");
            var permisosAdminTenant = new string[]
            {
                "USUARIOS_LEER", "USUARIOS_CREAR", "USUARIOS_EDITAR", "USUARIOS_ELIMINAR", "USUARIOS_ASIGNAR_ROLES",
                "ROLES_LEER", 
                "RECURSOS_LEER", "RECURSOS_CREAR", "RECURSOS_EDITAR", "RECURSOS_ELIMINAR",
                "REPORTES_VER", "REPORTES_EXPORTAR"
            };
            
            foreach (var clavePermiso in permisosAdminTenant)
            {
                var permiso = permisos.First(p => p.Clave == clavePermiso);
                rolPermisos.Add(new RolPermiso { RolId = adminTenantRol.Id, PermisoId = permiso.Id });
            }

            // Usuario Operador - Permisos operativos
            var operadorRol = roles.First(r => r.Clave == "USUARIO_OPERADOR");
            var permisosOperador = new string[]
            {
                "RECURSOS_LEER", "RECURSOS_CREAR", "RECURSOS_EDITAR",
                "REPORTES_VER"
            };
            
            foreach (var clavePermiso in permisosOperador)
            {
                var permiso = permisos.First(p => p.Clave == clavePermiso);
                rolPermisos.Add(new RolPermiso { RolId = operadorRol.Id, PermisoId = permiso.Id });
            }

            // Usuario Consulta - Solo lectura
            var consultaRol = roles.First(r => r.Clave == "USUARIO_CONSULTA");
            var permisosConsulta = new string[]
            {
                "RECURSOS_LEER",
                "REPORTES_VER"
            };
            
            foreach (var clavePermiso in permisosConsulta)
            {
                var permiso = permisos.First(p => p.Clave == clavePermiso);
                rolPermisos.Add(new RolPermiso { RolId = consultaRol.Id, PermisoId = permiso.Id });
            }

            // Invitado - Acceso muy limitado
            var invitadoRol = roles.First(r => r.Clave == "INVITADO");
            var permisosInvitado = new string[]
            {
                "RECURSOS_LEER"
            };
            
            foreach (var clavePermiso in permisosInvitado)
            {
                var permiso = permisos.First(p => p.Clave == clavePermiso);
                rolPermisos.Add(new RolPermiso { RolId = invitadoRol.Id, PermisoId = permiso.Id });
            }

            await context.RolesPermisos.AddRangeAsync(rolPermisos);
            logger.LogInformation($"Asignados {rolPermisos.Count} permisos a roles.");
        }

        /// <summary>
        /// Crear tenant por defecto del sistema
        /// </summary>
        private static async Task CrearTenantPorDefecto(OCRContext context, ILogger logger)
        {
            logger.LogInformation("Creando tenant por defecto...");

            var tenantDefault = new Tenant
            {
                Clave = "SISTEMA",
                Nombre = "Sistema OCR",
                Descripcion = "Tenant principal del sistema OCR para administración general",
                Activo = true,
                InformacionContacto = "admin@ocr.sistema"
            };

            await context.Tenants.AddAsync(tenantDefault);
            logger.LogInformation("Tenant por defecto creado.");
        }

        /// <summary>
        /// Crear usuario administrador del sistema
        /// </summary>
        private static async Task CrearAdministradorSistema(OCRContext context, IPasswordHasher passwordHasher, ILogger logger)
        {
            logger.LogInformation("Creando usuario administrador del sistema...");

            // Generar hash de contraseña para el admin (contraseña temporal: admin)
            var (passwordHash, passwordSalt) = passwordHasher.HashPassword("admin");

            var adminUser = new Usuario
            {
                Email = "admin@ocr.sistema",
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                Nombre = "Administrador",
                Apellido = "Sistema",
                Activo = true
            };

            await context.Usuarios.AddAsync(adminUser);
            logger.LogInformation("Usuario administrador creado con email: admin@ocr.sistema");
            logger.LogWarning("IMPORTANTE: La contraseña temporal es 'admin' - Cambiarla en el primer inicio de sesión");
        }

        /// <summary>
        /// Asignar roles y tenant al administrador creado
        /// </summary>
        private static async Task AsignarRolesYTenantAAdmin(OCRContext context, ILogger logger)
        {
            logger.LogInformation("Asignando roles y tenant al administrador...");

            // Cargar entidades necesarias
            var adminUser = await context.Usuarios.FirstAsync(u => u.Email == "admin@ocr.sistema");
            var superAdminRol = await context.Roles.FirstAsync(r => r.Clave == "SUPERADMIN");
            var tenantSistema = await context.Tenants.FirstAsync(t => t.Clave == "SISTEMA");

            // Asignar rol de SuperAdmin
            var usuarioRol = new UsuarioRol
            {
                UsuarioId = adminUser.Id,
                RolId = superAdminRol.Id,
                FechaAsignacion = DateTime.UtcNow
            };

            await context.UsuariosRoles.AddAsync(usuarioRol);

            // Asignar tenant del sistema
            var usuarioTenant = new UsuarioTenant
            {
                UsuarioId = adminUser.Id,
                TenantId = tenantSistema.Id,
                FechaAsignacion = DateTime.UtcNow,
                Activo = true
            };

            await context.UsuariosTenant.AddAsync(usuarioTenant);
            
            logger.LogInformation("Roles y tenant asignados al administrador correctamente.");
        }

        /// <summary>
        /// Verificar si los datos iniciales ya fueron creados
        /// </summary>
        /// <param name="context">Contexto de la base de datos</param>
        /// <returns>True si ya existen datos, False si no</returns>
        public static async Task<bool> DatosIniciales_YaExisten(OCRContext context)
        {
            return await context.Permisos.AnyAsync() && 
                   await context.Roles.AnyAsync() && 
                   await context.Tenants.AnyAsync() && 
                   await context.Usuarios.AnyAsync();
        }

        /// <summary>
        /// Método para limpiar datos iniciales (solo para desarrollo/testing)
        /// </summary>
        /// <param name="context">Contexto de la base de datos</param>
        /// <param name="logger">Logger para registrar actividad</param>
        public static async Task LimpiarDatosIniciales(OCRContext context, ILogger logger)
        {
            logger.LogWarning("ATENCIÓN: Limpiando datos iniciales del sistema...");

            // Eliminar en orden inverso por las relaciones de clave foránea
            context.UsuariosTenant.RemoveRange(context.UsuariosTenant);
            context.UsuariosRoles.RemoveRange(context.UsuariosRoles);
            context.RolesPermisos.RemoveRange(context.RolesPermisos);
            context.Usuarios.RemoveRange(context.Usuarios.Where(u => u.Email == "admin@ocr.sistema"));
            context.Tenants.RemoveRange(context.Tenants.Where(t => t.Clave == "SISTEMA"));
            context.Roles.RemoveRange(context.Roles);
            context.Permisos.RemoveRange(context.Permisos);

            await context.SaveChangesAsync();
            logger.LogWarning("Datos iniciales eliminados.");
        }
    }
} 