namespace Vettica.Maas.App.PWPaymentsCard.Api.AppStart
{
    public static class EnvironmentToOptionsConfigurer
    {
        public static TOptions ConfigureFromEnvironment<TOptions>(TOptions options, string sectionName, IConfiguration configuration) where TOptions : class
        {
            return new ConfigureFromEnvironmentInternal<TOptions>(options, sectionName, configuration).Configure();
        }

        private class ConfigureFromEnvironmentInternal<TOptions> where TOptions : class
        {
            private readonly string _sectionName;
            private readonly IConfiguration _configuration;
            private readonly TOptions _options;

            public ConfigureFromEnvironmentInternal(TOptions options, string sectionName, IConfiguration configuration)
            {
                _options = options;
                _sectionName = sectionName;
                _configuration = configuration;
            }

            public TOptions Configure()
            {
                var section = _configuration.GetSection(_sectionName);

                foreach (var property in typeof(TOptions).GetProperties())
                {
                    var key = $"{_sectionName}:{property.Name}";
                    var value = section.GetValue<string>(property.Name); // Obtener el valor de la propiedad
                    if (!string.IsNullOrEmpty(value))
                    {
                        if (value.StartsWith("$(") && value.EndsWith(")"))
                        {
                            // La propiedad es una variable de entorno, obtener el valor de la variable
                            var environmentVariableName = value.Substring(2, value.Length - 3);
                            value = Environment.GetEnvironmentVariable(environmentVariableName);
                        }

                        if (value != null)
                        {
                            if (property.PropertyType == typeof(string))
                            {
                                property.SetValue(_options, value);
                            }
                            else
                            {
                                var convertedValue = Convert.ChangeType(value, property.PropertyType);
                                property.SetValue(_options, convertedValue);
                            }
                        }
                    }
                }

                return _options;
            }
        }
    }
}
