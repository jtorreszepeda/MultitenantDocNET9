using Mapster;
using MapsterMapper;

namespace OCR.WebAPI.Mappers
{
    public static class MapsterExtensions
    {
        public static IServiceCollection AddMapster(this IServiceCollection services)
        {
            // Registrar Mapster
            services.AddSingleton(TypeAdapterConfig.GlobalSettings);
            services.AddScoped<IMapper, ServiceMapper>();
            
            // Configurar mapeos que NO requieren dependencias
            EntityToDtoMappingConfig.Configure();
            DtoToEntityMappingConfig.Configure();
            
            return services;
        }
    }
}
