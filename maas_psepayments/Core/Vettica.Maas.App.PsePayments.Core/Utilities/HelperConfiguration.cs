using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.Utilities
{
    public class HelperConfiguration
    {
        private readonly ILogger<HelperConfiguration> _logger;

        public static IConfiguration? Configuration { get; set; }

        public HelperConfiguration(ILogger<HelperConfiguration> logger)
        {
            _logger = logger;
        }


        public readonly static string NameInit = "AppSettings:";
        public readonly static string NameInitPw = "PWEndPointUrlSettings:";
        private static string ValidateNom(string Key) => !Key.Contains(NameInit) ? $"{NameInit}{Key}" : Key;
        private static string ValidateNomPw(string Key) => !Key.Contains(NameInitPw) ? $"{NameInitPw}{Key}" : Key;

        public static string GetParam(string Key, bool IncludeNameConfiguration = true)
        {
            Key = IncludeNameConfiguration ? ValidateNom(Key) : Key;
            var param = Configuration?.GetValue<string>(Key.Trim()) ?? throw new ArgumentNullException($"Is null {Key}");

            if (param.StartsWith("$(") && param.EndsWith(")"))
            {
                var envVariableName = param.Substring(2, param.Length - 3);
                param = Environment.GetEnvironmentVariable(envVariableName);
            }

            return !String.IsNullOrEmpty(param) ? param : "";
        }

        public static string GetParamUrlPw(string Key, bool IncludeNameConfiguration = true)
        {
            Key = IncludeNameConfiguration ? ValidateNomPw(Key) : Key;
            var param = Configuration?.GetValue<string>(Key.Trim()) ?? throw new ArgumentNullException($"Is null {Key}");

            if (param.StartsWith("$(") && param.EndsWith(")"))
            {
                var envVariableName = param.Substring(2, param.Length - 3);
                param = Environment.GetEnvironmentVariable(envVariableName);
            }

            return !String.IsNullOrEmpty(param) ? param : "";
        }

        public async Task<string> GetParamAsync(string Key)
        {
            _logger.LogInformation($"GetParamAsync called with key: {Key}");

            var param = GetParam(Key);

            _logger.LogInformation($"GetParamAsync called with param: {param}");
            _logger.LogDebug($"GetParamAsync called with param: {param}");
            return await Task.FromResult(param);
        }
    }
}