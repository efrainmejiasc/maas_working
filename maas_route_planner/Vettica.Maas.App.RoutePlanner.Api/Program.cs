using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Configuration;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using ttica.Maas.App.RoutePlanner.Api.AppStart;
using Vettica.Maas.App.RoutePlanner.Api.AppStart;
using Vettica.Maas.App.RoutePlanner.Api.Attributes;
using Vettica.Maas.App.RoutePlanner.Api.SecurityToken;
using Vettica.Maas.App.RoutePlanner.Business.IBusiness;
using Vettica.Maas.App.RoutePlanner.Common.Application;
using Vettica.Maas.App.RoutePlanner.Constants.ConfigSectionClass;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole(options =>
{
    // Formato de la fecha (opcional)
    options.TimestampFormat = "yyyy-MM-dd HH:mm:ss ";
    // IMPORTANTE: Indented = false
    // CloudWatch interpreta cada línea como un evento de log distinto.
    // Si usas 'true', un solo log ocupará varias líneas y se romperá en CloudWatch.
    options.JsonWriterOptions = new System.Text.Json.JsonWriterOptions
    {
        Indented = false
    };
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

builder.Services.AddControllers();

var configuration = builder.Configuration;
builder.Services.RegisterDependecyInjectionConfig(configuration);

var appScopeClientSettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new AppScopeClientSettings(), "AppScopeClientSettings", configuration);
builder.Services.AddSingleton(appScopeClientSettings);
var jwtBearerTokenSettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new JwtBearerTokenSettings(), "JwtBearerTokenSettings", configuration);
builder.Services.AddSingleton(jwtBearerTokenSettings);

var rsaPublic = RSA.Create();
var publiKeyText = Utilities.GetPublicKey(jwtBearerTokenSettings.PublicKey);
rsaPublic.ImportFromPem(publiKeyText.ToCharArray());


builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
   .AddJwtBearer(options =>
   {
       options.RequireHttpsMetadata = false;
       options.SaveToken = true;
       options.TokenValidationParameters = new TokenValidationParameters()
       {
           ValidateIssuer = true,
           ValidateAudience = true,
           ValidateIssuerSigningKey = true,
           ValidateLifetime = true,
           ClockSkew = TimeSpan.Zero,
           ValidIssuer = jwtBearerTokenSettings.Issuer,
           ValidAudience = jwtBearerTokenSettings.Audience,
           IssuerSigningKey = new RsaSecurityKey(rsaPublic)
       };

       options.Events = new JwtBearerEvents
       {
           OnAuthenticationFailed = context =>
           {
               Console.WriteLine("program.cs line 54 - Authentication failed: " + context.Exception.Message);
               return Task.CompletedTask;
           }
       };
   });

//opciones de autenticacion ambientes
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("BoardPolicy", policy => policy.RequireClaim("Scope", appScopeClientSettings.BoardPolicy));
    options.AddPolicy("CustomerPolicy", policy => policy.RequireClaim("Scope", appScopeClientSettings.CustomerPolicy));
    options.AddPolicy("GisPolicy", policy => policy.RequireClaim("Scope", appScopeClientSettings.GisPolicy));
    options.AddPolicy("InformationPolicy", policy => policy.RequireClaim("Scope", appScopeClientSettings.InformationPolicy));
    options.AddPolicy("LocationPolicy", policy => policy.RequireClaim("Scope", appScopeClientSettings.LocationPolicy));
    options.AddPolicy("TripPolicy", policy => policy.RequireClaim("Scope", appScopeClientSettings.TripPolicy));
    options.AddPolicy("GtfsPolicy", policy => policy.RequireClaim("Scope", appScopeClientSettings.GtfsPolicy));
});

builder.Services.Configure<JwtBearerTokenSettings>(configuration.GetSection("JwtBearerTokenSettings"));



// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Configurando JWT en Swagger
    var jwtSecurityScheme = new OpenApiSecurityScheme
    {
        Name = "JWT Authorization",
        Description = "Enter JWT Bearer token **_only_**",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference
        {
            Id = JwtBearerDefaults.AuthenticationScheme,
            Type = ReferenceType.SecurityScheme
        }
    };

    // Configurando Autenticaci�n B�sica en Swagger
    var basicSecurityScheme = new OpenApiSecurityScheme
    {
        Name = "Basic Authentication",
        Description = "Enter your Username (ClientId) and Password (ClientSecret) for Basic Authentication",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "Basic",
        Reference = new OpenApiReference
        {
            Id = "BasicAuthentication",
            Type = ReferenceType.SecurityScheme
        }
    };

    // Agregando autorizacion al Swagger (B�sica y JWT)
    options.AddSecurityDefinition(basicSecurityScheme.Reference.Id, basicSecurityScheme);
    options.AddSecurityDefinition(jwtSecurityScheme.Reference.Id, jwtSecurityScheme);

    // Hacer que el JWT se aplique globalmente a todos los endpoints protegidos
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { basicSecurityScheme, Array.Empty<string>() },
        { jwtSecurityScheme, Array.Empty<string>() }
    });


    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Vettica.Maas.App.RoutePlanner.Api", Version = "v1" });
    options.CustomOperationIds(e => $"{e.ActionDescriptor.RouteValues["controller"]}_{e.ActionDescriptor.RouteValues["action"]}");

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);

});


// Add services to the container.

var connectionString = DependencyInjectionConfig.GetEnvironment(configuration, "ConnectionStrings", "DefaultConnection");
var app = builder.Build();
app.UseCors("CorsPolicy");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Local") || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogInformation("La aplicaci�n est� comenzando en el ambiente: {Environment}", Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"));
    logger.LogInformation("Cadena de conexi�n de base de datos: {ConectionString}", connectionString);
}

//app.UseMiddleware<TokenMiddleware>();

app.Use(async (context, next) =>
{
    // Resolver los servicios requeridos para TokenMiddleware desde el contenedor de dependencias
    var logger = context.RequestServices.GetRequiredService<ILogger<TokenMiddleware>>();
    var appCryptographySecurityBussiness = context.RequestServices.GetRequiredService<IAppCryptographySecurityBussiness>();

    // Crear instancia de TokenMiddleware e invocar
    var tokenMiddleware = new TokenMiddleware(next, logger, appCryptographySecurityBussiness);
    await tokenMiddleware.InvokeAsync(context);
});

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();