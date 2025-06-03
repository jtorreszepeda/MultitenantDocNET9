using Mapster;
using MapsterMapper;

namespace OCR.WebAPI.Mappers
{
    public static class MapsterExtensions
    {
        public static IServiceCollection AddMapster(this IServiceCollection services)
        {
            // Configurar mapeos
            EntityToDtoMappingConfig.Configure();
            DtoToEntityMappingConfig.Configure();
            
            // Registrar Mapster
            services.AddSingleton(TypeAdapterConfig.GlobalSettings);
            services.AddScoped<IMapper, ServiceMapper>();
            
            return services;
        }
    }
}
