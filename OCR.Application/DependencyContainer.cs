using Microsoft.Extensions.DependencyInjection;
using OCR.Application.Interfaces;

namespace OCR.Application
{
    public static class DependencyContainer
    {
        public static IServiceCollection AddUseCaseService(this IServiceCollection services)
        {
            services.AddTransient<ITenantInteractor, TenantInteractor>();
            services.AddTransient<IRecursoInteractor, RecursoInteractor>();
            services.AddTransient<IAuthInteractor, AuthInteractor>();
            services.AddTransient<IUsuarioInteractor, UsuarioInteractor>();
            services.AddTransient<IRolInteractor, RolInteractor>();
            services.AddTransient<IPermisoInteractor, PermisoInteractor>();
            return services;
        }
    }
}
