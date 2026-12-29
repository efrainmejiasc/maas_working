using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using Vettica.Maas.App.BankCo.Business.Interfaces.Base;
using Vettica.Maas.App.BankCo.Data;
using Vettica.Maas.App.BankCo.Infrastructure;

namespace Vettica.Maas.App.BankCo.Business
{
    public static class ServicesRegistration
    {
        public static void AddBusinessConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            services.RegisterBusiness();
            services.AddServicesInfrastructureConfiguration(configuration);
            services.AddRepositoriesInfrastructureConfiguration();
        }

        private static IServiceCollection RegisterBusiness(this IServiceCollection services)
        {
            var iBusinessList = typeof(IBusiness).Assembly
                .GetTypes()
                .Where(t => t.IsInterface && typeof(IBusiness).IsAssignableFrom(t));

            foreach (var iBusiness in iBusinessList)
            {
                var business = Assembly.GetExecutingAssembly()
                                     .GetTypes()
                                     .FirstOrDefault(t => t.IsClass && iBusiness.IsAssignableFrom(t))
                                 ?? throw new NotImplementedException(iBusiness.Name);

                services.AddScoped(iBusiness, business);
            }
            return services;
        }
    }
}
