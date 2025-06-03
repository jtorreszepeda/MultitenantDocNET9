using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OCR.Infrastucture.DataContext;
using OCR.WebAPI;

namespace OCR.IntegrationTests.Common
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remover el DbContext existente y sus opciones
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<OCRContext>));
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                var contextDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(OCRContext));
                if (contextDescriptor != null)
                {
                    services.Remove(contextDescriptor);
                }

                // Agregar DbContext en memoria para pruebas
                services.AddDbContext<OCRContext>(options =>
                {
                    options.UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}");
                });
            });

            builder.UseEnvironment("Testing");
        }
    }

    public class IntegrationTestBase : IClassFixture<CustomWebApplicationFactory>
    {
        protected readonly CustomWebApplicationFactory _factory;
        protected readonly HttpClient _client;

        public IntegrationTestBase(CustomWebApplicationFactory factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
            
            // Inicializar la base de datos con datos de prueba
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var scope = _factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<OCRContext>();
            
            // Asegurar que la base de datos esté creada
            context.Database.EnsureCreated();
            
            // Sembrar datos de prueba
            SeedTestData(context);
        }

        protected virtual void SeedTestData(OCRContext context)
        {
            // Método virtual que puede ser sobrescrito por las clases derivadas
            // para sembrar datos específicos de prueba
        }

        protected async Task<OCRContext> GetDbContextAsync()
        {
            var scope = _factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<OCRContext>();
            return context;
        }

        protected async Task ExecuteDbContextAsync(Func<OCRContext, Task> action)
        {
            using var scope = _factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<OCRContext>();
            await action(context);
        }

        protected async Task<T> ExecuteDbContextAsync<T>(Func<OCRContext, Task<T>> action)
        {
            using var scope = _factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<OCRContext>();
            return await action(context);
        }
    }
} 