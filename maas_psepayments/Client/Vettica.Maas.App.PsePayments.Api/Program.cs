using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Events;
using Serilog.Formatting;
using Serilog.Formatting.Compact;
using Serilog.Templates;
using Serilog.Templates.Themes;
using System.Reflection;
using Vettica.Maas.App.Infrastructure.Logging.Identity;
using Vettica.Maas.App.Infrastructure.Logging.Logging;
using Vettica.Maas.App.PsePayments.Api.AppStart;
using Vettica.Maas.App.PsePayments.Core.Constants;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
var isProduction = builder.Environment.IsProduction();

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Is(isProduction ? LogEventLevel.Information : LogEventLevel.Debug)
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)           // Oculta DBG e INF de .NET
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information) // Deja solo el inicio/fin
    .MinimumLevel.Override("System", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("service", builder.Environment.ApplicationName)
    // Producción: JSON compacto, una línea por log — consumido por el agregador.
    // Desarrollo: output con colores y timestamps legibles en terminal.
    .WriteTo.Console(isProduction
        ? (ITextFormatter)new CompactJsonFormatter()
        : new ExpressionTemplate(
            "[{@t:HH:mm:ss} {@l:u3}] {@m}\nContexto: {@p}\n{@x}",
            theme: TemplateTheme.Code))
    .CreateLogger();

builder.Host.UseSerilog();
// En la sección de configuración de servicios
builder.Services.AddTransient<RequestIdMiddleware>();
builder.Services.AddTransient<HttpLoggingMiddleware>();

builder.Services.AddTransient<HttpLoggingHandler>();
// Cliente 1
builder.Services.AddHttpClient("PWService", client =>
{
    client.BaseAddress = new Uri(Variable.URL_BASE_PW);
})
.AddHttpMessageHandler<HttpLoggingHandler>();

// Cliente 2
builder.Services.AddHttpClient("CardService", client =>
{
    client.BaseAddress = new Uri(Variable.URL_CASHINCARD);
})
.AddHttpMessageHandler<HttpLoggingHandler>();

// Add services to the container.
builder.Services.AddAutoMapper(typeof(Program));
builder.Services.RegisterDependecyInjectionConfig(configuration);
builder.Services.AddHttpContextAccessor();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

// agregar servicio de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
                "http://localhost:4321",        // frontend local
                "*" // cambiar por seguridad a https://recargasweb.tullaveplus.gov.co/
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials(); // si usas cookies o autenticación
    });
});

builder.Services.AddMemoryCache();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Vettica.Maas.App.PsePayments.Api", Version = "v1" });
    options.CustomOperationIds(e => $"{e.ActionDescriptor.RouteValues["controller"]}_{e.ActionDescriptor.RouteValues["action"]}");

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);

});
var connectionString = DependencyInjectionConfig.GetEnviroment(configuration, "ConnectionStrings", "DefaultConnection");
var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Local") || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogInformation("La aplicaci�n est� comenzando en el ambiente: {Environment}", Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"));
    logger.LogInformation("Cadena de conexi�n de base de datos: {ConectionString}", connectionString);
}

// activar CORS
app.UseCors("AllowFrontend");
app.UseHttpsRedirection();
app.UseMiddleware<RequestIdMiddleware>();
app.UseMiddleware<HttpLoggingMiddleware>();
app.MapControllers();
app.Run();
