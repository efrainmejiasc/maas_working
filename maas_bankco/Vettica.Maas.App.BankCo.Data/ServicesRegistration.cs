using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Reflection;
using Vettica.Maas.App.BankCo.Data.IRepositories.Base;

namespace Vettica.Maas.App.BankCo.Data
{
    public static class RepositoriesRegistration
    {
        public static void AddRepositoriesInfrastructureConfiguration(this IServiceCollection services)
        {
            services.RegisterRepositories();
        }

        private static IServiceCollection RegisterRepositories(this IServiceCollection services)
        {
            var iRepositories = typeof(IRepository).Assembly
                .GetTypes()
                .Where(t => t.IsInterface && typeof(IRepository).IsAssignableFrom(t));

            foreach (var iRepository in iRepositories)
            {
                var repository = Assembly.GetExecutingAssembly()
                                     .GetTypes()
                                     .FirstOrDefault(t => t.IsClass && iRepository.IsAssignableFrom(t))
                                 ?? throw new NotImplementedException(iRepository.Name);

                services.TryAddScoped(iRepository, repository);
            }
            return services;
        }
    }
}
