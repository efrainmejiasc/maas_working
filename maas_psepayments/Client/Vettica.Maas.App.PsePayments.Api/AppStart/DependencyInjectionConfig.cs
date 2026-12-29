using Microsoft.EntityFrameworkCore;
using System.Configuration;
using Quartz;
using Vettica.Maas.App.Application;
using Vettica.Maas.App.Infrastructure.Data;
using Vettica.Maas.App.Infrastructure.PwPayments;
using Vettica.Maas.App.PsePayments.Core.Constants;
using Vettica.Maas.App.PsePayments.Core.Interfaces;
using Vettica.Maas.App.PsePayments.Core.Interfaces.PWService;
using Vettica.Maas.App.PsePayments.Core.Utilities;
using Vettica.Maas.App.Infrastructure.Card;
using Vettica.Maas.App.PsePayments.Api.CroneTask;

namespace Vettica.Maas.App.PsePayments.Api.AppStart
{
    public static class DependencyInjectionConfig
    {
        public static void RegisterDependecyInjectionConfig(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpClient();
            services.AddHttpContextAccessor();
            services.AddMvc();

            HelperConfiguration.Configuration = configuration;

            // Cadena de conexion con DB para PSE 
            var connectionStringPSE = configuration.GetEnviroment("ConnectionStrings", "PSEConnection") ?? throw new SettingsPropertyNotFoundException("ConnectionsStrings:PSEConnection property not found");
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseNpgsql(connectionStringPSE);
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            });
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

            //Cadena de conexion con DB principal de maas
            var connectionStringMaas = configuration.GetEnviroment("ConnectionStrings", "MaasConnection") ?? throw new SettingsPropertyNotFoundException("ConnectionsStrings:MaasConnection property not found");
            services.AddDbContext<ApplicationDbContextMaas>(options =>
            {
                options.UseNpgsql(connectionStringMaas);
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            });
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

            var pwAuthSettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new PWAuthSettings(), "PWAuthSettings", configuration);
            services.AddSingleton(pwAuthSettings);
            var pwEndPointUrlSettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new PWEndPointUrlSettings(), "PWEndPointUrlSettings", configuration);
            services.AddSingleton(pwEndPointUrlSettings);



            services.AddLogging(logBuilder =>
            {
                logBuilder.AddConsole();
                logBuilder.AddDebug();
                logBuilder.AddFilter("Microsoft", LogLevel.Warning);
            });

            services.AddScoped<IPWHttpService, PWHttpService>();
            services.AddScoped<IAplicationRepositoryData, AplicationRepositoryData>();
            services.AddScoped<IAplicationRepositoryDataMaas, AplicationRepositoryDataMaas>();
            services.AddScoped<IPWListBankBusiness, PWListBankBusiness>();
            services.AddScoped<IPWCreatePurchasePseBusiness, PWCreatePurchasePseBusiness>();
            services.AddScoped<IPWCreatePaymentPseBusiness, PWCreatePaymentPseBusiness>();
            services.AddScoped<IPWProcessPaymentsBusiness, PWProcessPaymentsBusiness>();
            services.AddScoped<IPWProcessPaymentsPendingBusiness, PwProcessPaymentsPendingBusiness>();
            services.AddScoped<IPWGetPaymentStatusBusiness, PWGetPaymentStatusBusiness>();
            services.AddScoped<ICardTransactionBusiness, CardTransactionBusiness>();

            //ejeciucion de tarea programada
            services.AddQuartz(q =>
            {
                //Configuración del primer job
                var processJobKey = new JobKey("TaskProcessPayment");
                var pendingProcessPaymentJobKey = new JobKey("TaskProcessPendingPayment");


                var cronProcessPayments = configuration.GetEnviroment("QuartzSetting", "CronProcessPayment") ?? throw new SettingsPropertyNotFoundException("QuartzSetting:CronProcessPendingPayment property not found");
                var cronProcessPendingPayments = configuration.GetEnviroment("QuartzSetting", "CronProcessPendingPayment") ?? throw new SettingsPropertyNotFoundException("QuartzSetting:CronProcessPendingPayment property not found");

                q.AddJob<TaskProcessPendingPayment>(opts => opts.WithIdentity(pendingProcessPaymentJobKey));
                q.AddJob<TaskProcessPayment>(opts => opts.WithIdentity(processJobKey));

                q.AddTrigger(opts => opts
                    .ForJob(pendingProcessPaymentJobKey)
                    .WithIdentity("TaskProcessPendingPayment-trigger")
                    .WithCronSchedule(cronProcessPendingPayments)); // Expresión cron para cada 5 minutos

                q.AddTrigger(opts => opts
                    .ForJob(processJobKey)
                    .WithIdentity("TaskProcessPayment-trigger")
                    .WithCronSchedule(cronProcessPayments)); // Expresión cron para cada 1 minuto
            });

            // Agregar el servicio de Quartz a los servicios de alojamiento
            services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

        }

        public static string GetEnviroment(this IConfiguration configuration, string section, string name)
        {
            var value = string.IsNullOrEmpty(section) ? configuration[name] : configuration?.GetSection(section)[name];
            if (string.IsNullOrEmpty(value))
            {
                return null!;
            }
            if (value.StartsWith("$(") && value.EndsWith(")"))
            {
                var envVariableName = value.Substring(2, value.Length - 3);
                value = Environment.GetEnvironmentVariable(envVariableName);
            }
            return value!;
        }
    }
}