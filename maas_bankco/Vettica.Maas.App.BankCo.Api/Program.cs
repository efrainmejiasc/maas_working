using Microsoft.OpenApi.Models;
using System.Reflection;
using Vettica.Maas.App.BankCo.Api.AppStart;
using Vettica.Maas.App.BankCo.Api.Filters;
using Vettica.Maas.App.Orchestrator.Api.Filters;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
builder.Services.RegisterDependecyInjectionConfig(configuration);

// Add services to the container.

builder.Services.AddControllers(options =>
{
    options.Filters.Add(typeof(ExceptionsFilter));
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.OperationFilter<RequireHeadersOperationFilter>();
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Vettica.Maas.App.BankCo.Api", Version = "v1" });
    options.CustomOperationIds(e => $"{e.ActionDescriptor.RouteValues["controller"]}_{e.ActionDescriptor.RouteValues["action"]}");

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);

});
var connectionString = configuration.GetEnvironmentConnectionString("DefaultConnection");

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Local")||app.Environment.IsProduction())
{
    app.UseSwagger();  
    app.UseSwaggerUI();
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogInformation("La aplicación está comenzando en el ambiente: {Environment}", Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"));
    logger.LogInformation("Cadena de conexión de base de datos: {ConectionString}", connectionString);
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
