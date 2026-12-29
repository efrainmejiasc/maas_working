using Microsoft.Extensions.Configuration;
using Vettica.Maas.App.BankCo.Constants.Settings;

namespace Vettica.Maas.App.BankCo.Constants.SectionClass
{
    public class AwsKmsSettings:EnvironmentSettings
    {

        public AwsKmsSettings(IConfiguration configuration) : base(configuration)
        {
        }

        public string Aws_Ksm_KeyId { get; set; }

        public string Aws_Ksm_Access_Key { get; set; }

        public string Aws_Ksm_Secret_Key { get; set; }

        public string Aws_Ksm_SigningAlgorithm{ get; set; }

        public string PrivateKeyFile { get; set; }
        public string PublicKeyFile { get; set; }
    }
}
