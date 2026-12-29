using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Events;
using Serilog.Formatting;
using Serilog.Formatting.Compact;
using Serilog.Formatting.Json;
using Serilog.Templates;
using Serilog.Templates.Themes;
using System.Reflection;
using Vettica.Maas.App.PWPaymentsCard.Api.AppStart;
using Vettica.Maas.App.PWPaymentsCard.Common.ObservabilityLogs;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
var isProduction = builder.Environment.IsProduction();

// ===================== LOGGING =====================
builder.Logging.ClearProviders();
//Desarrollo

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Is(isProduction ? LogEventLevel.Information : LogEventLevel.Debug)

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
builder.Services.AddHttpClient<IPWHttpRequestService, PWHttpRequestService>().AddHttpMessageHandler<HttpLoggingHandler>().ConfigureHttpClient(client => client.Timeout = TimeSpan.FromSeconds(150));
builder.Services.AddHttpClient<IMaasHttpRequestService, MaasHttpRequestService>().AddHttpMessageHandler<HttpLoggingHandler>();
builder.Services.AddTransient<HttpLoggingHandler>();

// ===================== HTTP CLIENT =====================
builder.Services.AddHttpClient("HttpClient")
    .AddHttpMessageHandler<HttpLoggingHandler>();

// Inyección de dependencias
builder.Services.RegisterDependecyInjectionConfig(configuration);

// ===================== CACHE EN MEMORIA =====================
builder.Services.AddMemoryCache();

builder.Services.AddControllers();

// Configuraci�n Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Vettica.Maas.App.PWPaymentsCard.Api",
        Version = "v1",
        Description = "API para el manejo de pagos con tarjeta"
    });

    // Configuraci�n para mostrar los modelos y sus propiedades
    options.SupportNonNullableReferenceTypes();
    options.UseAllOfToExtendReferenceSchemas();

    // Configuraci�n de rutas de los archivos XML
    var apiXmlPath = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
    var dtoXmlPath = Path.Combine(AppContext.BaseDirectory, "Vettica.Maas.App.PWPaymentsCard.Dtos.xml");

    // Incluir comentarios XML de la API
    if (File.Exists(apiXmlPath))
        options.IncludeXmlComments(apiXmlPath, includeControllerXmlComments: true);
    else
        Console.WriteLine($"ADVERTENCIA: No se encontr� el archivo XML de documentaci�n de la API en: {apiXmlPath}");
    // Incluir comentarios XML de los DTOs
    if (File.Exists(dtoXmlPath))
        options.IncludeXmlComments(dtoXmlPath);
    else
        Console.WriteLine($"ADVERTENCIA: No se encontr� el archivo XML de documentaci�n de DTOs en: {dtoXmlPath}");

    // ID de operaci�n personalizado
    options.CustomOperationIds(e => $"{e.ActionDescriptor.RouteValues["controller"]}_{e.ActionDescriptor.RouteValues["action"]}");
});

var connectionString = DependencyInjectionConfig.GetEnvironment(configuration, "ConnectionStrings", "DefaultConnection");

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

var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("La aplicaci�n est� comenzando en el ambiente: {Environment}", Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"));
logger.LogInformation("Cadena de conexi�n de base de datos: {ConectionString}", connectionString);

// Middlewares estándar
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseCors();
app.MapControllers();
await app.RunAsync();
