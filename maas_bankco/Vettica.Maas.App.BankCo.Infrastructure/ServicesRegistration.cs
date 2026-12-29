using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using Vettica.Maas.App.BankCo.Constants.SectionClass.Base;
using Vettica.Maas.App.BankCo.Infrastructure.AppSettings;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces.Base;

namespace Vettica.Maas.App.BankCo.Infrastructure
{
    public static class ServicesRegistration
    {
        private const string SettingsSuffix = "Settings";
        public static void AddServicesInfrastructureConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.RegisterServices().ConfigureSettings(configuration);
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
        }

        private static IServiceCollection RegisterServices(this IServiceCollection services)
        {
            var iServices = typeof(IService).Assembly
                .GetTypes()
                .Where(t => t.IsInterface && typeof(IService).IsAssignableFrom(t));

            foreach (var iService in iServices)
            {
                var service = Assembly.GetExecutingAssembly()
                                     .GetTypes()
                                     .FirstOrDefault(t => t.IsClass && iService.IsAssignableFrom(t))
                                 ?? throw new NotImplementedException(iService.Name);

                services.AddScoped(iService, service);
            }
            return services;
        }

        private static IServiceCollection ConfigureSettings(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions();
            Assembly.Load("Vettica.Maas.App.BankCo.Constants")?
                .GetExportedTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.Name.EndsWith(SettingsSuffix) && typeof(ApiSettings).IsAssignableFrom(t))
                .ToList()
                .ForEach(settings =>
                {
                    services.ConfigureSettingsWithValidation(settings, configuration);
                });

            return services;
        }
    }
}
