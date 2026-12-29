using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Vettica.Maas.App.BankCo.Business.Exceptions;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Constants.SectionClass;
using Vettica.Maas.App.BankCo.Data.ContextDb;
using Vettica.Maas.App.BankCo.Data.IRepositories;
using Vettica.Maas.App.BankCo.Data.ModelsContext;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces;

namespace Vettica.Maas.App.BankCo.Business.Business.UserWallet
{
    public class GetTermsConditionsBusiness : IGetTermsConditionsBusiness
    {
        private readonly BankColombiaApiScopeSettings _bankColombiaApiScope;
        private readonly IBankColombiaAuthBusiness _bankColombiaAuthBusiness;
        private readonly IBankColombiaHttpRequestService _bankColombiaHttpRequestService;
        private readonly BankColombiaProductsUrlsSettings _bankColombiaProductsUrlsSettings;
        private readonly IBankCoUserWalletRepository _bankCoUserWalletRepository;
        private readonly IUserMaasAppRepository _userMaasAppRepository;
        private readonly IUnitOfWork _unitOfWork;


        public GetTermsConditionsBusiness(BankColombiaProductsUrlsSettings bankColombiaProductsUrlsSettings,
                                        IBankColombiaAuthBusiness bankColombiaAuthBusiness,
                                        IOptions<BankColombiaApiScopeSettings> bankColombiaApiScope,
                                        IBankColombiaHttpRequestService bankColombiaHttpRequestService,
                                        IBankCoUserWalletRepository bankCoUserWalletRepository,
                                        IUserMaasAppRepository userMaasAppRepository,
                                        IUnitOfWork unitOfWork)
        {
            _bankColombiaAuthBusiness = bankColombiaAuthBusiness;
            _bankColombiaHttpRequestService = bankColombiaHttpRequestService;
            _bankColombiaApiScope = bankColombiaApiScope.Value;
            _bankColombiaProductsUrlsSettings = bankColombiaProductsUrlsSettings;
            _bankCoUserWalletRepository = bankCoUserWalletRepository;
            _userMaasAppRepository = userMaasAppRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<BankCoTermsConditionsResponseDto> GetTermsConditionsBusinessAsync(string firmware, string email, string ip, CancellationToken cancellationToken)
        {
            var user = await _bankCoUserWalletRepository.Get(x => x.Email == email && x.UserEnabled).FirstOrDefaultAsync(cancellationToken);

            if (user == null)
            {
                throw new BusinessException("Usuario no encontrado", StatusCodes.Status400BadRequest);
            }

            var urlRequest = _bankColombiaProductsUrlsSettings.Url + _bankColombiaProductsUrlsSettings.UrlGetTermsConditions;
            var objAuth = await _bankColombiaAuthBusiness.GetAccessTokenAuthBankColombia(_bankColombiaApiScope.ScopeProductManagement);

            await UpdateIssuedDate(email, user);

            BankCoCustomerTermsRequestDto model = new CustomerTermsRequestDto
            {
                firmwareMobil = firmware,
                data = new DataCustomerTermsRequest()
                {
                    customer = new CustomerTermsRequest()
                    {
                        identification = new IdentificationCustomerTermsRequest()
                        {
                            type = user.DocumentType,
                            number = user.DocumentNumber,
                            issuedDate = user.IssuedDate?.ToString("yyyy-MM-dd")
                        }
                    }
                }
            };

            var content = JsonConvert.SerializeObject(model);
            var objTermsConditions = await _bankColombiaHttpRequestService.PostBankColombiaApiResponse<BankCoTermsConditionsResponseDto>(urlRequest, objAuth.Access_Token, content, string.Empty, ip, firmware);
            if (objTermsConditions == null)
                throw new BusinessException("El punto final de obtener terminos y condiciones de bancolombia respondio nulo");

            return objTermsConditions;
        }

        private async Task UpdateIssuedDate(string email, BankcoUserWallet user)
        {
            if (user.IssuedDate == null)
            {
                var expDate = await GetExpeditionDate(email);

                if (expDate == null)
                    throw new BusinessException("Se debe registrar la fecha de expedición del documento");

                user.IssuedDate = expDate;
                _bankCoUserWalletRepository.Update(user);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        private async Task<DateOnly?> GetExpeditionDate(string email)
        {
            return await _userMaasAppRepository.Get(x => x.Email.ToLower() == email.ToLower()).Select(x => x.DateExpedition).FirstOrDefaultAsync();
        }
    }
}
