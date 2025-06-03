using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OCR.Application;
using OCR.Domain.Interfaces;
using OCR.Infrastucture.DataContext;
using OCR.Infrastucture.Repositories;
using OCR.Infrastucture.Services;

namespace OCR.Infrastucture
{
    public static class DependencyContainer
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<OCRContext>(options => options.UseNpgsql(configuration.GetConnectionString("OCR")));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ITenantRepository, TenantRepository>();
            services.AddScoped<IRecursoRepository, RecursoRepository>();
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IRolRepository, RolRepository>();
            services.AddScoped<IPermisoRepository, PermisoRepository>();
            services.AddScoped<IAuthRepository, AuthRepository>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<IJwtGenerator, JwtGenerator>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddUseCaseService();
            return services;
        }
    }
}
