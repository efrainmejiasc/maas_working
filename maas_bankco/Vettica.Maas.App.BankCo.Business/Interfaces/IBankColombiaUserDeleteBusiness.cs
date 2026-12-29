using Vettica.Maas.App.BankCo.Business.Interfaces.Base;
using Vettica.Maas.App.BankCo.Dtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response.UserWallet;

namespace Vettica.Maas.App.BankCo.Business.Interfaces
{
    public interface IBankColombiaUserDeleteBusiness : IBusiness
    {
        Task<UserDeleteResponseDto>  UserDeleteBusinessAsync(UserDeleteRequestDto model);
    }
}
