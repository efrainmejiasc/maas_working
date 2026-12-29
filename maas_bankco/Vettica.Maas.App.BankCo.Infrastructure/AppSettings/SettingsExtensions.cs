
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;
using Vettica.Maas.App.BankCo.Constants.SectionClass.Base;

namespace Vettica.Maas.App.BankCo.Infrastructure.AppSettings
{
    public static class SettingsExtensions
    {
        public static void ConfigureSettingsWithValidation(this IServiceCollection services,
            Type settingsType,
            IConfiguration configuration,
            string sectionName = null) =>
            typeof(SettingsExtensions)
                .GetMethod(nameof(ConfigureSettingsWithValidation), new[] { typeof(IServiceCollection), typeof(IConfiguration), typeof(string) })!
                .MakeGenericMethod(settingsType)
                .Invoke(null, new object[] { services, configuration, sectionName ?? GetDefaultSettingsName(settingsType) });

        public static void ConfigureSettingsWithValidation<T>(this IServiceCollection services, IConfiguration configuration, string sectionName = null)
            where T : ApiSettings, new()
        {
            var section = string.IsNullOrEmpty(sectionName) ? typeof(T).Name : sectionName;

            var options = new T();
            configuration.GetSection(section).Bind(options);

            var envVariableName = options.Url.Substring(2, options.Url.Length - 3);
            var envVariableValue = Environment.GetEnvironmentVariable(envVariableName);
            options.Url = envVariableValue ?? options.Url;

            services.AddSingleton(options);

            // Opcional: Validar la configuración durante la carga.
            services.PostConfigure<T>(config =>
            {
                var validationContext = new ValidationContext(config, serviceProvider: null, items: null);
                var validationResults = new List<ValidationResult>();
                if (!Validator.TryValidateObject(config, validationContext, validationResults, validateAllProperties: true))
                {
                    foreach (var validationResult in validationResults)
                    {
                        Console.WriteLine($"Validation Error: {validationResult.ErrorMessage}");
                    }
                    throw new InvalidOperationException("Configuration validation failed.");
                }
            });
        }

        private static string GetDefaultSettingsName(Type type) => type.Name.Replace("Settings", string.Empty);
    }
}