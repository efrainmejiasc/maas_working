using Microsoft.AspNetCore.Http;
using Vettica.Maas.App.BankCo.Business.Exceptions;
using Vettica.Maas.App.BankCo.Business.Interfaces.UserWallet;
using Vettica.Maas.App.BankCo.Constants;
using Vettica.Maas.App.BankCo.Data.IRepositories;

namespace Vettica.Maas.App.BankCo.Business.Business.UserWallet
{
    public class PostPhoneConfirmBusiness : IPostPhoneConfirmBusiness
    {
        private readonly IBankCoUserWalletRepository _bankCoUserWalletRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PostPhoneConfirmBusiness(IBankCoUserWalletRepository bankCoUserWalletRepository, IHttpContextAccessor httpContextAccessor)
        {
            _bankCoUserWalletRepository = bankCoUserWalletRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task ValidarPhoneUserWalletByDocumentAsync(string documentType, string documentNumber, string phone, CancellationToken cancellationToken)
        {
            var firmware = _httpContextAccessor?.HttpContext?.Request.Headers[EventLogConstants.FirmwareHeaderName].ToString() ?? throw new BusinessException("Firmware null");
            var user = await _bankCoUserWalletRepository.GetBankCoUserWalletByDocumentAsync(documentType, documentNumber, cancellationToken);

            if (user.PhoneNumber != phone)
            {
                throw new BusinessException("PhoneNumber invalid");
            }
        }
    }
}
