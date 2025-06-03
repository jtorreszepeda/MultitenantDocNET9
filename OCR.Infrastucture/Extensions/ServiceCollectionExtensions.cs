using Microsoft.Extensions.DependencyInjection;
using OCR.Infrastucture.Services;

namespace OCR.Infrastucture.Extensions
{
    /// <summary>
    /// Extensiones para configurar servicios de infraestructura
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Registra los servicios de infraestructura necesarios para multitenancy
        /// </summary>
        /// <param name="services">Colección de servicios</param>
        /// <returns>La colección de servicios modificada</returns>
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            // Registrar el servicio de contexto de tenant como scoped
            // para que sea único por solicitud HTTP
            services.AddScoped<ITenantContextService, TenantContextService>();

            return services;
        }
    }
}