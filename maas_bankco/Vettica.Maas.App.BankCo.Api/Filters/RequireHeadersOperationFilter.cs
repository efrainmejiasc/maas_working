using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Vettica.Maas.App.BankCo.Api.Attributes;
using Vettica.Maas.App.BankCo.Constants;

namespace Vettica.Maas.App.Orchestrator.Api.Filters
{
    [ExcludeFromCodeCoverage]
    public class RequireHeadersOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            operation.Parameters.Add(CreateParameter(AppConstants.Firmware));

            foreach (var requireHeader in GetRequireHeaderAttributes(context))
                operation.Parameters.Add(CreateParameter(requireHeader.HeaderName));
        }

        protected virtual IEnumerable<RequireHeaderAttribute> GetRequireHeaderAttributes(OperationFilterContext context) =>
            context.MethodInfo.GetCustomAttributes().OfType<RequireHeaderAttribute>();

        private static OpenApiParameter CreateParameter(string headerName, bool isRequired = true) =>
            new OpenApiParameter
            {
                Name = headerName,
                In = ParameterLocation.Header,
                Required = isRequired,
                Schema = new OpenApiSchema
                {
                    Type = "string"
                }
            };
    }
}