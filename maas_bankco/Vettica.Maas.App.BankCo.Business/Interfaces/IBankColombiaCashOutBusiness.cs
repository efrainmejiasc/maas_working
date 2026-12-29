using Vettica.Maas.App.BankCo.Business.Interfaces.Base;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Business.Interfaces
{
    public interface IBankColombiaCashOutBusiness : IBusiness
    {
        Task<BankCoCOGenerateCodeResponseDto> CashOutBusinessAsync(BankCoCOGenerateCodeRequestDto modelRequest);
    }
}