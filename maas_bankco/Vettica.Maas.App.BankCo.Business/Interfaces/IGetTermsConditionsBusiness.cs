using Vettica.Maas.App.BankCo.Business.Interfaces.Base;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Business.Interfaces
{
    public interface IGetTermsConditionsBusiness : IBusiness
    {
        Task<BankCoTermsConditionsResponseDto> GetTermsConditionsBusinessAsync(string firmware, string email, string ip, CancellationToken cancellationToken);
    }
}