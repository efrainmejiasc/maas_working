using Vettica.Maas.App.BankCo.Constants.SectionClass;
using Microsoft.EntityFrameworkCore;
using Vettica.Maas.App.BankCo.Data.ContextDb;
using Vettica.Maas.App.BankCo.Business;
using Vettica.Maas.App.BankCo.Data.IRepositories;
using Vettica.Maas.App.BankCo.Data.Repositories;
using Vettica.Maas.App.BankCo.Constants;

namespace Vettica.Maas.App.BankCo.Api.AppStart
{
    public static class DependencyInjectionConfig
    {
        public static void RegisterDependecyInjectionConfig(this IServiceCollection services, IConfiguration Configuration)
        {
            services.AddHttpClient();
            services.AddHttpContextAccessor();
            services.AddMvc();

            var connectionString = Configuration.GetEnvironmentConnectionString("DefaultConnection");
            services.AddDbContext<ApplicationContext>(options =>
            {
                options.UseNpgsql(connectionString);
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            });
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

            services.AddLogging(logBuilder =>
            {
                logBuilder.AddConsole();
                logBuilder.AddDebug();
                logBuilder.AddFilter("Microsoft", LogLevel.Warning);
            });

            //Add to container - resolve dependency injection

            services.AddBusinessConfiguration(Configuration);
            services.AddSingleton<AwsKmsSettings>();

            #region Configuración del Unit of Work

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            #endregion

            //Add sections to class
            services.Configure<BankColombiaApiScopeSettings>(Configuration.GetSection("BankColombiaApiScopeSettings"));
            services.Configure<BankColombiaCredentialsSettings>(Configuration.GetSection("BankColombiaCredentialsSettings"));
            services.Configure<BankColombiaHeadersRequestSettings>(Configuration.GetSection("BankColombiaHeadersRequestSettings"));
            services.Configure<BankColombiaTokenApiSettings>(Configuration.GetSection("BankColombiaTokenApiSettings"));
            services.Configure<UuidSettings>(Configuration.GetSection("UuidSettings"));

            Variable.MaxAmountCashInDaily = Configuration.GetValue<double>("RestrictionSettings:MaxAmountCashInDaily");
            Variable.MaxAlmNumber = Configuration.GetValue<int>("RestrictionSettings:MaxAlmNumber");
            Variable.MaxAmoutCashIn = Configuration.GetValue<int>("RestrictionSettings:MaxAmoutCashIn");
        }

        /// <summary>
        /// Shorthand for GetSection("ConnectionStrings")[name].
        /// </summary>
        /// <param name="configuration">The configuration to enumerate.</param>
        /// <param name="name">The connection string key.</param>
        /// <returns>The connection string.</returns>
        public static string GetEnvironmentConnectionString(this IConfiguration configuration, string name)
        {
            var conectionString = configuration?.GetSection("ConnectionStrings")[name];
            SingleConstants.AditionalMessage = configuration.GetValue<string>("AppSettings:AditionalMessage");
            SingleConstants.Error_BP20280_ToDeleteRegister = configuration.GetValue<string>("AppSettings:Error_BP20280_ToDeleteRegister");

            if (conectionString.StartsWith("$(") && conectionString.EndsWith(")"))
            {
                var envVariableName = conectionString.Substring(2, conectionString.Length - 3);
                conectionString = Environment.GetEnvironmentVariable(envVariableName);
            }

            return conectionString;
        }
    }
}
