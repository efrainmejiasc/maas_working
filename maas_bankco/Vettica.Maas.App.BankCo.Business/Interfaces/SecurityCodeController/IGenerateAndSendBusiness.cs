using Vettica.Maas.App.BankCo.Business.Interfaces.Base;
using Vettica.Maas.App.BankCo.Dtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Business.Interfaces.SecurityCodeController
{
    public interface IGenerateAndSendBusiness : IBusiness
    {
        Task<BankCoSecurityCodeGenerateAndSendResponse> GenerateAndSendAsync(SecurityCodeGenerateAndSendRequestDto model);
    }
}