using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components.Authorization;
using Blazored.LocalStorage;
using OCR.ClientWASM.Components;
using OCR.ClientWASM.Services;
using OCR.ClientWASM.ViewModels;
using Mapster;
using MapsterMapper;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Habilitar debugging en desarrollo
#if DEBUG
builder.Logging.SetMinimumLevel(LogLevel.Debug);
#endif

builder.RootComponents.Add<App>("#app");

// Configurar Mapster
builder.Services.AddSingleton(TypeAdapterConfig.GlobalSettings);
builder.Services.AddScoped<IMapper, ServiceMapper>();

// Configurar LocalStorage
builder.Services.AddBlazoredLocalStorage();

// Configurar servicios de autenticación
builder.Services.AddScoped<CustomAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(provider => 
    provider.GetRequiredService<CustomAuthStateProvider>());
builder.Services.AddScoped<IAuthService, AuthService>();

// Configurar autorización
builder.Services.AddAuthorizationCore();

// Configurar HttpClient con handler de autorización
builder.Services.AddScoped<HttpClientAuthorizationHandler>();
builder.Services.AddHttpClient("OCRAPI", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7238");
}).AddHttpMessageHandler<HttpClientAuthorizationHandler>();

// Registrar los servicios para comunicación con la API
builder.Services.AddScoped<IRecursoService, RecursoService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<ITenantService, TenantService>();
builder.Services.AddScoped<IRolService, RolService>();
builder.Services.AddScoped<IPermisoService, PermisoService>();

// Registrar ViewModels
builder.Services.AddScoped<LoginViewModel>();
builder.Services.AddScoped<HomeViewModel>();
builder.Services.AddScoped<TenantRegistroViewModel>();
builder.Services.AddScoped<UsuariosRegistroViewModel>();
builder.Services.AddScoped<UsuariosIndexViewModel>();
builder.Services.AddScoped<UsuarioEditViewModel>();
builder.Services.AddScoped<TenantsIndexViewModel>();
builder.Services.AddScoped<TenantEditViewModel>();
builder.Services.AddScoped<TenantCreateViewModel>();
builder.Services.AddScoped<RecursosViewModel>();
builder.Services.AddScoped<RecursoFormViewModel>();
builder.Services.AddScoped<RolesIndexViewModel>();
builder.Services.AddScoped<RolCreateViewModel>();
builder.Services.AddScoped<RolEditViewModel>();
builder.Services.AddScoped<PermisosIndexViewModel>();
builder.Services.AddScoped<PermisoCreateViewModel>();
builder.Services.AddScoped<PermisoEditViewModel>();

var app = builder.Build();

// Inicializar el servicio de autenticación
var authService = app.Services.GetRequiredService<IAuthService>();
if (authService is AuthService authServiceImpl)
{
    await authServiceImpl.InitializeAsync();
}

await app.RunAsync();
