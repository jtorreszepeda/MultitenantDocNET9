using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OCR.Domain.Interfaces;
using OCR.Infrastucture.DataContext;
using OCR.Infrastucture.Migrations;

namespace OCR.Infrastucture.Extensions
{
    public static class DatabaseExtensions
    {
        /// <summary>
        /// Ejecuta las migraciones pendientes e inicializa los datos básicos del sistema
        /// </summary>
        /// <param name="serviceProvider">Proveedor de servicios</param>
        /// <returns>Task</returns>
        public static async Task InicializarBaseDatos(this IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<OCRContext>();
            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<OCRContext>>();

            try
            {
                logger.LogInformation("Iniciando configuración de base de datos...");

                // Aplicar migraciones pendientes
                await context.Database.MigrateAsync();
                logger.LogInformation("Migraciones aplicadas correctamente.");

                // Inicializar datos básicos si no existen
                await SeedData.InicializarDatosAsync(context, passwordHasher, logger);

                logger.LogInformation("Base de datos configurada correctamente.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al configurar la base de datos");
                throw;
            }
        }

        /// <summary>
        /// Verifica si los datos iniciales ya existen en la base de datos
        /// </summary>
        /// <param name="serviceProvider">Proveedor de servicios</param>
        /// <returns>True si los datos existen, False si no</returns>
        public static async Task<bool> VerificarDatosIniciales(this IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<OCRContext>();

            return await SeedData.DatosIniciales_YaExisten(context);
        }

        /// <summary>
        /// Método para limpiar datos iniciales (solo para desarrollo/testing)
        /// USAR CON PRECAUCIÓN
        /// </summary>
        /// <param name="serviceProvider">Proveedor de servicios</param>
        /// <returns>Task</returns>
        public static async Task LimpiarDatosIniciales(this IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<OCRContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<OCRContext>>();

            await SeedData.LimpiarDatosIniciales(context, logger);
        }

        /// <summary>
        /// Verifica la conectividad con la base de datos
        /// </summary>
        /// <param name="serviceProvider">Proveedor de servicios</param>
        /// <returns>True si puede conectar, False si no</returns>
        public static async Task<bool> VerificarConectividad(this IServiceProvider serviceProvider)
        {
            try
            {
                using var scope = serviceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<OCRContext>();
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<OCRContext>>();

                await context.Database.CanConnectAsync();
                logger.LogInformation("Conectividad con la base de datos verificada correctamente.");
                return true;
            }
            catch (Exception ex)
            {
                using var scope = serviceProvider.CreateScope();
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<OCRContext>>();
                logger.LogError(ex, "Error al verificar conectividad con la base de datos");
                return false;
            }
        }
    }
} 