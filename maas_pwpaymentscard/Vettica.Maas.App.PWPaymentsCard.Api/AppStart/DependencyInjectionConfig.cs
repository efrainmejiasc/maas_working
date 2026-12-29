using Amazon.Extensions.NETCore.Setup;
using Amazon.KeyManagementService;
using Amazon.Runtime;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Quartz;
using System.Configuration;
using Vettica.Maas.App.PWPaymentsCard.Business.AwsBusiness;
using Vettica.Maas.App.PWPaymentsCard.Business.Business;
using Vettica.Maas.App.PWPaymentsCard.Business.Business.CroneTask.TaskPaymentsDeferred;
using Vettica.Maas.App.PWPaymentsCard.Business.Business.CroneTask.TaskPaymentsDeferred.Application;
using Vettica.Maas.App.PWPaymentsCard.Business.Business.CroneTask.TaskPaymentsDeferred.IApplication;
using Vettica.Maas.App.PWPaymentsCard.Business.Business.CroneTask.TaskRestrictionCard;
using Vettica.Maas.App.PWPaymentsCard.Business.IAwsBusiness;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Business.MapperProfile;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.ContextDb;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.Repositories;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.Services;




namespace Vettica.Maas.App.PWPaymentsCard.Api.AppStart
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

            // Configura las opciones de AWS// Crear manualmente las opciones de AWS
            var accessKey = Configuration.GetEnvironment("AWS", "AccessKeyId") ?? throw new SettingsPropertyNotFoundException("AWS:AccessKeyId property not found");
            var secretKey = Configuration.GetEnvironment("AWS", "SecretAccessKey") ?? throw new SettingsPropertyNotFoundException("AWS:SecretAccessKey property not found");
            var awsRegion = Configuration.GetEnvironment("AWS", "Region") ?? throw new SettingsPropertyNotFoundException("AWS:Region property not found");
            var awsOptions = new AWSOptions
            {
                Credentials = new BasicAWSCredentials(accessKey, secretKey),
                Region = Amazon.RegionEndpoint.GetBySystemName(awsRegion)
            };
            services.AddDefaultAWSOptions(awsOptions);

            // Registra IAmazonKeyManagementService para la inyección de dependencias
            services.AddAWSService<IAmazonKeyManagementService>();


            //Add section class appsettings.json
            var pwAuthSettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new PWAuthSettings(), "PWAuthSettings", Configuration);
            services.AddSingleton(pwAuthSettings);
            var pwEndpointUrlSettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new PWEndPointUrlSettings(), "PWEndpointUrlSettings", Configuration);
            services.AddSingleton(pwEndpointUrlSettings);
            var appCryptographySecuritySettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new AppCryptographySecuritySettings(), "AppCryptographySecuritySettings", Configuration);
            services.AddSingleton(appCryptographySecuritySettings);
            var environmentVariables = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new EnvironmentVariables(), "EnvironmentVariables", Configuration);
            services.AddSingleton(environmentVariables);
            var mtEndPointUrlSettingss = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new MTEndPointUrlSettings(), "MTEndPointUrlSettings", Configuration);
            services.AddSingleton(mtEndPointUrlSettingss);
            var mtBusinessVariablesSettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new MTBusinessVariablesSettings(), "MTBusinessVariablesSettings", Configuration);
            services.AddSingleton(mtBusinessVariablesSettings);
            var orchestratorEndPointUrlSettings = EnvironmentToOptionsConfigurer.ConfigureFromEnvironment(new OrchestratorEndPointUrlSettings(), "OrchestratorEndPointUrlSettings", Configuration);
            services.AddSingleton(orchestratorEndPointUrlSettings);

            // AGREGAR MAPEO ENTRE CLASES
            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new AutoMapperProfile());
            });
            IMapper mapper = mapperConfig.CreateMapper();
            services.AddSingleton(mapper);

            services.AddSingleton<BackGroundWorkerBusiness>();

            //Add to container - resolve dependency injection
            services.AddScoped<IAwsKmsService, AwsKmsService>();
            services.AddScoped<IAwsKmsBusiness, AwsKmsBusiness>();
            services.AddScoped<IPWPaymentBusiness, PWPaymentBusiness>();
            services.AddScoped<IPWPersonRepository, PWPersonRepository>();
            services.AddScoped<IMTParkingRepository, MTParkingRepository>();
            services.AddScoped<IAplicationRepository, AplicationRepository>();
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddScoped<IPWDisableCardBusiness, PWDisableCardBusiness>();
            services.AddScoped<IPWCreatePersonBusiness, PWCreatePersonBusiness>();
            services.AddScoped<IKmsTransportKeysRepository, KmsTransportKeysRepository>();
            services.AddScoped<IPWRemoveCardClientBusiness, PWRemoveCardClientBusiness>();
            services.AddScoped<IPWCreateTransactionBusiness, PWCreateTransactionBusiness>();
            services.AddScoped<IPWUpdateDefaultCardBusiness, PWUpdateDefaultCardBusiness>();
            services.AddScoped<IPWRestrictionAddCardBusiness, PWRestrictionAddCardBusiness>();
            services.AddScoped<IPWReverseTransactionBusiness, PWReverseTransactionBusiness>();
            services.AddScoped<IPWRetrieveCardClientBusiness, PWRetrieveCardClientBusiness>();
            services.AddScoped<IRestrictionAddCardRepository, RestrictionAddCardRepository>();
            services.AddScoped<IPWRetrieveTransactionBusiness, PWRetrieveTransactionBusiness>();
            services.AddScoped<IPWCreateOrderTcClientBusiness, PWCreateOrderTcClientBusiness>();
            services.AddScoped<IPWCardVerificationPayBusiness, PWCardVerificationPayBusiness>();
            services.AddScoped<IPWExecuteOrderTcClientBusiness, PWExecuteOrderTcClientBusiness>();
            services.AddScoped<IAppCryptographySecurityBussiness, AppCryptographySecurityBussiness>();
            services.AddScoped<IPWRetrievePersonByDocumentBusiness, PWRetrievePersonByDocumentBusiness>();
            services.AddScoped<IMTCreateOnDemandQuotePaymentBusiness, MTCreateOnDemandQuotePaymentBusiness>();
            services.AddScoped<IPWRetrievePersonByCognitoUserIdBusiness, PWRetrievePersonByCognitoUserIdBusiness>();
            services.AddScoped<IPWRetrieveAllTransactionStatusesBusiness, PWRetrieveAllTransactionStatusesBusiness>();
            services.AddScoped<IPWCardParkingOnDemandQuotePaymentBusiness, PWCardParkingOnDemandQuotePaymentBusiness>();
            services.AddScoped<ITaskRecoveryPaymentRepository, TaskRecoveryPaymentRepository>();

            services.AddScoped<IPWRestriction_AddCardBusiness, PWRestriction_AddCardBusiness>();
            services.AddScoped<IPWTokenizeCustomerCardBusiness, PWTokenizeCustomerCardBusiness>();
            services.AddScoped<IPWTokenize_Customer_CardBusiness, PWTokenize_Customer_CardBusiness>();
            services.AddScoped<IPWTokenizationRuleValidatorBusiness, PWTokenizationRuleValidatorBusiness>();
            services.AddScoped<IUpdatePWPersonRulesPendingPaymentBusiness, UpdatePWPersonRulesPendingPaymentBusiness>();
            services.AddScoped<IPWRestrictionAddCardBusiness, PWRestrictionAddCardBusiness>();

            services.AddScoped<ISendSmsBusiness, SendSmsBusiness>();
            services.AddScoped<IJobMonitorBusiness, JobMonitorBusiness>();
            services.AddScoped<ICustomerBlockBusiness, CustomerBlockBusiness>();
            services.AddScoped<IPWBinCardTypeBusiness, PWBinCardTypeBusiness>();
            services.AddScoped<IPWSaveCardSecureBusiness, PWSaveCardSecureBusiness>();
            services.AddScoped<IPWWorkFlowDirectBusiness, PWWorkFlowDirectBusiness>();
            services.AddScoped<ITaskRecoveryPaymentHelper, TaskRecoveryPaymentHelper>();
            services.AddScoped<IPWDeferredWorkFlowBusiness, PWDeferredWorkFlowBusiness>();
            services.AddScoped<IPWDeferredWorkFlowBusiness, PWDeferredWorkFlowBusiness>();
            services.AddScoped<IRecoveryRequestClientBusiness, RecoveryRequestClientBusiness>();
            services.AddScoped<IPWCancelDeferredOrderBusiness, PWCancelDeferredOrderBusiness>();
            services.AddScoped<IPWCreateDeferredOrderBusiness, PWCreateDeferredOrderBusiness>();
            services.AddScoped<IPWConfirmDeferredOrderBusiness, PWConfirmDeferredOrderBusiness>();
            services.AddScoped<IPWExecuteDeferredOrderBusiness, PWExecuteDeferredOrderBusiness>();
            services.AddScoped<IPWDeferredWorkFlowPaymentBusiness, PWDeferredWorkFlowPaymentBusiness>();
            services.AddScoped<IPWUpdatePWDeferredTransactionBusiness, PWUpdatePWDeferredTransactionBusiness>();
            services.AddScoped<IPWRetrieveDeferredTransactionPendingBusiness, PWRetrieveDeferredTransactionPendingBusiness>();



            // Configuración única de Quartz con todos los jobs
            services.AddQuartz(q =>
            {
                // Solo si ExecuteTask está activado
                if (environmentVariables.ExecuteTask)
                {
                    // Job 1: Tarea programada 2 veces al dia
                    var jobNumDays = new JobKey("JobPWTaskRecoveryPayment");
                    q.AddJob<PWTaskRecoveryPaymentDailysBusiness>(jobNumDays);
                    q.AddTrigger(t => t
                        .WithIdentity("TriggerPWTaskRecoveryPayment")
                        .ForJob(jobNumDays)
                        .WithCronSchedule(environmentVariables.TaskCroneOnDemanQuotePaymentNumDays));

                    //Job 2: Tarea programada cada numero de minutos
                    var jobNumMinutes = new JobKey("JobPWTaskRetryCancel");
                    q.AddJob<PWTaskRetryCancel>(jobNumMinutes);
                    q.AddTrigger(t => t
                        .WithIdentity("TriggerPWTaskRetryCancel")
                        .ForJob(jobNumMinutes)
                        .WithCronSchedule(environmentVariables.TaskCroneRetryPayment));
                }

                // Job 3: Restringir agregar TDC/TDD (siempre activo)
                var jobKeyRestrictionCard = new JobKey("JobPWRestrictionCardReset");
                q.AddJob<PWTaskRestrictionAddCardResetBusiness>(jobKeyRestrictionCard);
                q.AddTrigger(t => t
                    .WithIdentity("TriggerJobPWRestrictionCardResetCron")
                    .ForJob(jobKeyRestrictionCard)
                    .WithCronSchedule(environmentVariables.TaskCroneResetPwRestrictionCard));

                // Job 4: Desactivar TDC/TDD al expirar (siempre activo)
                var jobTaskDisabledCardExpire = new JobKey("JobPWTaskDisabledCardExpire");
                q.AddJob<PWTaskDisabledCardExpireBusiness>(jobTaskDisabledCardExpire);
                q.AddTrigger(t => t
                    .WithIdentity("TriggerJobPWTaskDisabledCardExpire")
                    .ForJob(jobTaskDisabledCardExpire)
                    .WithCronSchedule(environmentVariables.TaskCroneDisabledCardExpire));
            });

            // Hosted service (una sola vez)
            services.AddQuartzHostedService(options =>
            {
                options.WaitForJobsToComplete = true;
            });

            services.AddSingleton<IScheduler>(serviceProvider =>
            {
                var schedulerFactory = serviceProvider.GetRequiredService<ISchedulerFactory>();
                return schedulerFactory.GetScheduler().GetAwaiter().GetResult();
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
