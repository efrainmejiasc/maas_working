using AutoMapper;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Data.IRepositories;
using Vettica.Maas.App.BankCo.Dtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response.UserWallet;

namespace Vettica.Maas.App.BankCo.Business.Business
{
    public class BankColombiaUserDeleteBusiness : IBankColombiaUserDeleteBusiness
    {
        private readonly IBankCoUserWalletRepository _bankCoUserWalletRepository;
        private readonly IUserMaasAppRepository _userMaasAppRepository;
        private readonly IMapper _mapper;

        public BankColombiaUserDeleteBusiness(IBankCoUserWalletRepository bankCoUserWalletRepository,
                                              IUserMaasAppRepository userMaasAppRepository,
                                              IMapper mapper)
        {
            this._bankCoUserWalletRepository = bankCoUserWalletRepository;
            this._userMaasAppRepository = userMaasAppRepository;
            this._mapper = mapper;
        }

        public async Task<UserDeleteResponseDto> UserDeleteBusinessAsync(UserDeleteRequestDto model)
        {
            var response = new UserDeleteResponseDto()
            {
                transactionResponse = true,
                httpCode = "200",
                responseCode = 200
            };

            await this._userMaasAppRepository.DeleteUserLogic(model.firmwareMobile, model.phoneNumber);
            await this._bankCoUserWalletRepository.DeleteUserLogic(model.firmwareMobile, model.phoneNumber);

            return response;

        }
    }
}
