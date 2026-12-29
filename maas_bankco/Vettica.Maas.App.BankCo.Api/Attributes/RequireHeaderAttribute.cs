using System.Diagnostics.CodeAnalysis;

namespace Vettica.Maas.App.BankCo.Api.Attributes
{

    [ExcludeFromCodeCoverage]
    [AttributeUsage(AttributeTargets.Method)]
    public class RequireHeaderAttribute : Attribute
    {
        public string HeaderName { get; }

        public RequireHeaderAttribute(string headerName) => HeaderName = headerName;
    }
}