using AspNetCoreRateLimit;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Json;
using Serilog.Templates;
using Serilog.Templates.Themes;
using System.Reflection;
using Vettica.Maas.App.MTParking.Api.AppStart;
using Vettica.Maas.App.MTParking.Common.ObservabilityLogs;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;
using Vettica.Maas.App.MTParking.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
var isProduction = builder.Environment.IsProduction();

// ===================== LOGGING =====================
builder.Logging.ClearProviders();

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Is(isProduction ? LogEventLevel.Information: LogEventLevel.Debug)

    // Reducir ruido
    .MinimumLevel.Override("Microsoft", LogEventLevel.Error)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
    .MinimumLevel.Override("System", LogEventLevel.Error)
    .MinimumLevel.Override("Quartz", LogEventLevel.Error)

    // API KEY
    .MinimumLevel.Override("Vettica.Maas.App.MTParking.Api.AppStart.ApiKeyAuthenticationHandler", LogEventLevel.Error)

    // EF Core
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Error)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command", LogEventLevel.Error)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Infrastructure", LogEventLevel.Error)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Model.Validation", LogEventLevel.Error)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Update", LogEventLevel.Error)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Query", LogEventLevel.Error)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Diagnostics", LogEventLevel.Error)

    .Enrich.FromLogContext()
    .Enrich.WithProperty("service", builder.Environment.ApplicationName)
    .WriteTo.Console(new JsonFormatter())

    .CreateLogger();

builder.Host.UseSerilog();

// ===================== MIDDLEWARES =====================
builder.Services.AddTransient<RequestIdMiddleware>();
builder.Services.AddTransient<HttpLoggingMiddleware>();
builder.Services.AddTransient<HttpLoggingHandler>();

// ===================== HTTP CLIENT =====================
builder.Services.AddHttpClient("HttpClient")
    .AddHttpMessageHandler<HttpLoggingHandler>();

builder.Services.AddHttpClient<IAllyHttpRequestServices, AllyHttpRequestServices>().AddHttpMessageHandler<HttpLoggingHandler>();
builder.Services.AddHttpClient<IMTHttpRequestService, MTHttpRequestService>().AddHttpMessageHandler<HttpLoggingHandler>();
builder.Services.AddHttpClient<IMaasHttpRequestService, MaasHttpRequestService>().AddHttpMessageHandler<HttpLoggingHandler>();

// ===================== RATE LIMIT =====================
builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(configuration.GetSection("IpRateLimiting"));
builder.Services.Configure<IpRateLimitPolicies>(configuration.GetSection("IpRateLimitPolicies"));
builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
builder.Services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();

// ===================== DEPENDENCIES =====================
builder.Services.RegisterDependecyInjectionConfig(configuration);

// ===================== CONTROLLERS =====================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ===================== SWAGGER =====================
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Vettica.Maas.App.MTParking.Api",
        Version = "v1",
        Description = "API para el manejo de parqueaderos"
    });

    options.SupportNonNullableReferenceTypes();
    options.UseAllOfToExtendReferenceSchemas();

    var apiXmlPath = Path.Combine(AppContext.BaseDirectory,$"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
    var dtoXmlPath = Path.Combine(AppContext.BaseDirectory,"Vettica.Maas.App.MTParking.Dtos.xml");

    if (File.Exists(apiXmlPath))
        options.IncludeXmlComments(apiXmlPath, true);
    else
        Console.WriteLine($"ADVERTENCIA: No se encontr� el archivo XML de documentaci�n de la API en: {apiXmlPath}");

    if (File.Exists(dtoXmlPath))
        options.IncludeXmlComments(dtoXmlPath);
    else
        Console.WriteLine($"ADVERTENCIA: No se encontr� el archivo XML de documentaci�n de DTOs en: {dtoXmlPath}");

    options.CustomOperationIds(e =>
        $"{e.ActionDescriptor.RouteValues["controller"]}_{e.ActionDescriptor.RouteValues["action"]}");

    options.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Name = "api-key",
        Type = SecuritySchemeType.ApiKey,
        Description = "Clave API para autenticar las solicitudes"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ===================== BUILD =====================
var connectionString = DependencyInjectionConfig.GetEnvironment(configuration,"ConnectionStrings","DefaultConnection");
var app = builder.Build();

// ===================== PIPELINE =====================

// 🔥 1. PRIMERO: RequestId (correlación)
app.UseMiddleware<RequestIdMiddleware>();

// 🔥 2. SEGUNDO: Logging (envuelve todo)
app.UseMiddleware<HttpLoggingMiddleware>();

//UseSwagger y UseSwaggerUI solo en entornos de desarrollo, local o producción (según lo solicitado)
if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Local") || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Logs iniciales
var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Aplicación iniciando en: {Environment}",Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"));
logger.LogInformation("ConnectionString configurada");

// Middlewares estándar
app.UseHttpsRedirection();
app.UseIpRateLimiting();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
await app.RunAsync();