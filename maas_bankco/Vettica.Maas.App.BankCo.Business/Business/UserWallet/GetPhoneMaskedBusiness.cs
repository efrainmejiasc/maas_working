using Microsoft.AspNetCore.Http;
using Vettica.Maas.App.BankCo.Business.Exceptions;
using Vettica.Maas.App.BankCo.Business.Helpers;
using Vettica.Maas.App.BankCo.Business.Interfaces.UserWallet;
using Vettica.Maas.App.BankCo.Constants;
using Vettica.Maas.App.BankCo.Data.IRepositories;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response.UserWallet;

namespace Vettica.Maas.App.BankCo.Business.Business.UserWallet
{
    public class GetPhoneMaskedBusiness : IGetPhoneMaskedBusiness
    {
        private readonly IBankCoUserWalletRepository _bankCoUserWalletRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetPhoneMaskedBusiness(IBankCoUserWalletRepository bankCoUserWalletRepository, IHttpContextAccessor httpContextAccessor)
        {
            _bankCoUserWalletRepository = bankCoUserWalletRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<GetPhoneMaskedResponse> ObtenerPhoneUserWalletByDocumentAsync(string documentType, string documentNumber, CancellationToken cancellationToken)
        {
            var firmware = _httpContextAccessor?.HttpContext?.Request.Headers[EventLogConstants.FirmwareHeaderName].ToString() ?? throw new BusinessException("Firmware null");
            var user = await _bankCoUserWalletRepository.GetBankCoUserWalletByDocumentAsync(documentType, documentNumber, cancellationToken);
            if (user != null)
            {
                if (string.IsNullOrEmpty(user.PhoneNumber))
                {
                    throw new BusinessException("PhoneNumber is null or empty", StatusCodes.Status400BadRequest);
                }
                return new GetPhoneMaskedResponse()
                {
                    Data = new GetPhoneMaskedResponseData()
                    {
                        PhoneMasked = user.PhoneNumber.MaskString(1, user.PhoneNumber.Length - 5)
                    }
                };
            }
            else
            {
                throw new BusinessException("User NotFound", StatusCodes.Status400BadRequest);
            }
        }
    }
}
