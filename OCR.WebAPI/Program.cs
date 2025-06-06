using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using OCR.Infrastucture;
using OCR.Infrastucture.Extensions;
using OCR.WebAPI.Middleware;
using System.Text;
using OCR.WebAPI.Mappers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddOpenApi();
builder.Services.AddInfrastructureServices();

// Configurar Mapster ANTES de configurar autenticación
builder.Services.AddMapster();

// Configurar autenticación JWT
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];
var issuer = jwtSettings["Issuer"];
var audience = jwtSettings["Audience"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.Zero
    };
    
    // Configurar eventos para logging
    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogWarning("Falló la autenticación JWT: {Error}", context.Exception.Message);
            return Task.CompletedTask;
        },
        OnTokenValidated = context =>
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogDebug("Token JWT validado exitosamente para el usuario: {User}", 
                context.Principal?.Identity?.Name);
            return Task.CompletedTask;
        }
    };
});

// Configurar autorización con políticas basadas en roles
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminSistema", policy =>
        policy.RequireRole("SUPERADMIN"));
    
    options.AddPolicy("AdminTenant", policy =>
        policy.RequireRole("ADMIN_TENANT", "SUPERADMIN"));
    
    options.AddPolicy("Usuario", policy =>
        policy.RequireRole("USUARIO_OPERADOR", "USUARIO_CONSULTA", "ADMIN_TENANT", "SUPERADMIN"));
    
    options.AddPolicy("RequiresTenant", policy =>
        policy.RequireClaim("tenant_id"));
});

// Configurar autorización con políticas basadas en permisos
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequiresUsuariosCrear", policy =>
        policy.RequireClaim("USUARIOS_CREAR"));
});

// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClientApp", builder =>
    {
        builder.WithOrigins("https://localhost:7027", "http://localhost:5239")
               .AllowAnyMethod()
               .AllowAnyHeader()
               .AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Inicializar base de datos y datos iniciales
try
{
    if (!await app.Services.VerificarDatosIniciales())
    {
        await app.Services.InicializarBaseDatos();
        app.Logger.LogInformation("Base de datos inicializada correctamente.");
    }
}
catch (Exception ex)
{
    app.Logger.LogError(ex, "Error al inicializar la base de datos");
    throw;
}

app.UseHttpsRedirection();

// Habilitar CORS antes de autenticación
app.UseCors("AllowClientApp");

// Middleware de autenticación y autorización
app.UseAuthentication();
app.UseAuthorization();

// Middleware personalizado para extraer tenant del JWT
app.UseTenantMiddleware();

app.MapControllers();

app.Run();

// Hacer la clase Program pública para las pruebas de integración
public partial class Program { }
