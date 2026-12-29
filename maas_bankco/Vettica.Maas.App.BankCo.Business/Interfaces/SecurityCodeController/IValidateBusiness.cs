using Vettica.Maas.App.BankCo.Business.Interfaces.Base;
using Vettica.Maas.App.BankCo.Dtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Business.Interfaces.SecurityCodeController
{
    public interface IValidateBusiness : IBusiness
    {
        Task<BankCoSecurityCodeValidateResponse> ValidateAsync(SecurityCodeValidateRequestDto model);
    }
}