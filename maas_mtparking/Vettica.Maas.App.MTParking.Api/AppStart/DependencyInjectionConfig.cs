using AutoMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Quartz;
using System.Configuration;
using Vettica.Maas.App.MTParking.Bussiness.Business;
using Vettica.Maas.App.MTParking.Bussiness.Business.CroneTask;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Bussiness.MapperProfile;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Data.ContextDb;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.Repositories;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;
using Vettica.Maas.App.MTParking.Infrastructure.Services;

namespace Vettica.Maas.App.MTParking.Api.AppStart
{
    public static class DependencyInjectionConfig
    {
        public static void RegisterDependecyInjectionConfig(this IServiceCollection services, IConfiguration Configuration)
        {
            services.AddHttpClient();
            services.AddHttpContextAccessor();
            services.AddMvc();


            var connectionString = Configuration.GetEnvironment("ConnectionStrings", "DefaultConnection") ?? throw new SettingsPropertyNotFoundException("ConnectionStrings:DefaultConnection property not found");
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
            services.AddAuthorization(options => { });

            // Configuración de la autenticación con clave API
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = "ApiKey";
                options.DefaultChallengeScheme = "ApiKey";
            })
            .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>("ApiKey", null);


            //Add section class appsettings.json
            var mtAuthSettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new MTAuthSettings(), "MTAuthSettings", Configuration);
            services.AddSingleton(mtAuthSettings);
            var maasAuthSettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new MaasAuthSettings(), "MaasAuthSettings", Configuration);
            services.AddSingleton(maasAuthSettings);
            var mtEndpointUrlSettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new MTEndPointUrlSettings(), "MTEndpointUrlSettings", Configuration);
            services.AddSingleton(mtEndpointUrlSettings);
            var mtBusinessVariablesSettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new MTBusinessVariablesSettings(), "MTBusinessVariablesSettings", Configuration);
            services.AddSingleton(mtBusinessVariablesSettings);
            var pwEndPointUrlSettingss = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new PWEndPointUrlSettings(), "PWEndPointUrlSettings", Configuration);
            services.AddSingleton(pwEndPointUrlSettingss);
            var appCryptographySecuritySettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new AppCryptographySecuritySettings(), "AppCryptographySecuritySettings", Configuration);
            services.AddSingleton(appCryptographySecuritySettings);
            services.Configure<MTBusinessVariablesSettings>(Configuration.GetSection("MTBusinessVariablesSettings"));
            var orchestratorEndPointUrlSettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new OrchestratorEndPointUrlSettings(), "OrchestratorEndPointUrlSettings", Configuration);
            services.AddSingleton(orchestratorEndPointUrlSettings);
            var allysEndpointUrlSettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new AllysEndpointUrlSettings(), "AllysEndpointUrlSettings", Configuration);
            services.AddSingleton(allysEndpointUrlSettings);
            var environmentVariablesSettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new EnvironmentVariablesSettings(), "EnvironmentVariablesSettings", Configuration);
            services.AddSingleton(environmentVariablesSettings);

            var restrictionSettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new RestrictionSettings(), "RestrictionSettings", Configuration);
            services.AddSingleton(restrictionSettings);

            // AGREGAR MAPEO ENTRE CLASES
            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new AutoMapperProfile());
            });
            IMapper mapper = mapperConfig.CreateMapper();
            services.AddSingleton(mapper);

            //Add to container - resolve dependency injection
            services.AddSingleton<BackGroundWorkerBusiness>();
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            services.AddScoped<IMapperExplicit, MapperExplicit>();
            services.AddScoped<ISendSmsBusiness, SendSmsBusiness>();
            services.AddScoped<IGetPlaceBusiness, GetPlaceBusiness>();
            services.AddScoped<IAplicationRepository, AplicationRepository>();
            services.AddScoped<IGetPlaceByIdBusiness, GetPlaceByIdBusiness>();
            services.AddScoped<ICustomerBlockBusiness, CustomerBlockBusiness>();
            services.AddScoped<ICreateCustomerBusiness, CreateCustomerBusiness>();
            services.AddScoped<IUpdateCustomerBusiness, UpdateCustomerBusiness>();
            services.AddScoped<IDeleteCustomerBusiness, DeleteCustomerBusiness>();
            services.AddScoped<IRetrieveNameAllyApiKey, RetrieveNameAllyApiKey>();
            services.AddScoped<IGetCardsClientBusiness, GetCardsClientBusiness>();
            services.AddScoped<IParkingSessionRepository, ParkingSessionRepository>();
            services.AddScoped<IRetrieveSessionInfoBusiness, RetrieveSessionInfoBusiness>();
            services.AddScoped<IRetrievePaymentCheckBusiness, RetrievePaymentCheckBusiness>();
            services.AddScoped<ICreateDeferredPaymentBusiness, CreateDeferredPaymentBusiness>();
            services.AddScoped<ICreateAutomaticAccessBusiness, CreateAutomaticAccessBusiness>();
            services.AddScoped<IDeleteAutomaticAccessBusiness, DeleteAutomaticAccessBusiness>();
            services.AddScoped<IExecuteDeferredPaymentBusiness, ExecuteDeferredPaymentBusiness>();
            services.AddScoped<IRetrieveCustomerStatusBusiness, RetrieveCustomerStatusBusiness>();
            services.AddScoped<ISendNotificationPaymentBusiness, SendNotificationPaymentBusiness>();
            services.AddScoped<IAccountingPaymentInvoiceBusiness, AccountingPaymentInvoiceBusiness>();
            services.AddScoped<ISessionEndedNotificationBusiness, SessionEndedNotificationBusiness>();
            services.AddScoped<IParkingSessionCustomerRepository, ParkingSessionCustomerRepository>();
            services.AddScoped<IAppCryptographySecurityBussiness, AppCryptographySecurityBussiness>();
            services.AddScoped<ICreatePaymentNotificationBusiness, CreatePaymentNotificationBusiness>();
            services.AddScoped<IRetrieveIdentifierCustomerBusiness, RetrieveIdentifierCustomerBusiness>();
            services.AddScoped<ICreateOnDemandQuotePaymentBusiness, CreateOnDemandQuotePaymentBusiness>();
            services.AddScoped<ISessionCreatedNotificationBusiness, SessionCreatedNotificationBusiness>();
            services.AddScoped<ISessionInvoiceNotificationBusiness, SessionInvoiceNotificationBusiness>();
            services.AddScoped<ISessionNotificationsRequestBusiness, SessionNotificationsRequestBusiness>();
            services.AddScoped<IExecuteOnDemandQuotePaymentBusiness, ExecuteOnDemandQuotePaymentBusiness>();
            services.AddScoped<ICreateSendNotificationPaymentBusiness, CreateSendNotificationPaymentBusiness>();
            services.AddScoped<IRetrieveMTParkingCutomerRecordBusiness, RetrieveMTParkingCutomerRecordBusiness>();
            services.AddScoped<IUpdateTablesAfterPaymentRecoveryBussiness, UpdateTablesAfterPaymentRecoveryBussiness>();
            services.AddScoped<IRetrieveParkingCustomerActiveServiceBusiness, RetrieveParkingCustomerActiveServiceBusiness>();
            services.AddScoped<IRetrieveParkingCustomerServiceEndedLastBusiness, RetrieveParkingCustomerServiceEndedLastBusiness>();


            services.AddQuartz(q =>
            {
                if (environmentVariablesSettings.ExecuteTask)
                {
                    var job1 = new JobKey("JobAccountingPaimentInvoiceTask");
                    q.AddJob<AccountingPaimentInvoiceTask>(job1);

                    q.AddTrigger(t => t
                        .WithIdentity("TriggerAccountingPaimentInvoiceTask")
                        .ForJob(job1)
                        .WithCronSchedule(environmentVariablesSettings.TaskCroneAccountingPaymentInvoice));

                }
            });


            services.AddQuartzHostedService(options =>
            {
                options.WaitForJobsToComplete = true;
            });

        }

        public static string GetEnvironment(this IConfiguration configuration, string section, string name)
        {
            var value = string.IsNullOrEmpty(section) ? configuration[name] : configuration?.GetSection(section)[name];

            if (string.IsNullOrEmpty(value))
            {
                return null;
            }

            if (value.StartsWith("$(") && value.EndsWith(")"))
            {
                var envVariableName = value.Substring(2, value.Length - 3);
                value = Environment.GetEnvironmentVariable(envVariableName);
            }

            return value;
        }
    }
}
