using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Vettica.Maas.App.BankCo.Business.Exceptions;
using Vettica.Maas.App.BankCo.Business.Helpers;
using Vettica.Maas.App.BankCo.Business.Interfaces.UserWallet;
using Vettica.Maas.App.BankCo.Constants;
using Vettica.Maas.App.BankCo.Data.ContextDb;
using Vettica.Maas.App.BankCo.Data.IRepositories;
using Vettica.Maas.App.BankCo.Data.ModelsContext;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response.UserWallet;

namespace Vettica.Maas.App.BankCo.Business.Business.UserWallet
{
    public class GetInformationBusiness : IGetInformationBusiness
    {
        private readonly IBankCoUserWalletRepository _bankCoUserWalletRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetInformationBusiness> _logger;

        public GetInformationBusiness(IBankCoUserWalletRepository bankCoUserWalletRepository,
                                      IHttpContextAccessor httpContextAccessor,
                                      IUnitOfWork unitOfWork,
                                      IMapper mapper,
                                      ILogger<GetInformationBusiness> logger)
        {
            _bankCoUserWalletRepository = bankCoUserWalletRepository;
            _httpContextAccessor = httpContextAccessor;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<GetInformationUserWalletResponse> ObtenerInformationAsync(string firmware, string email, CancellationToken cancellationToken)
        {
            var cognitoUserId = GetCongnitoUserId();
            var user = await _bankCoUserWalletRepository.GetBankCoUserWalletEnableByCognitoUserIdAsync(cognitoUserId, true, cancellationToken) ??
                       await _bankCoUserWalletRepository.GetBankCoUserWalletEnableByEmailAsync( email, true, cancellationToken);

            if (user == null)
            {
                throw new BusinessException("Usuario no encontrado", StatusCodes.Status400BadRequest);
            }
            if(user.CognitoUserId == null)
            {
                user.CognitoUserId = cognitoUserId;
                _bankCoUserWalletRepository.Update(user);
                await _unitOfWork.SaveChangesAsync();
                _logger.LogInformation("Se ha actualizado el campo CognitoUserId del usuario {0} con email {1}", user.CognitoUserId, email);
            }
            if(user.CognitoUserId != cognitoUserId)
            {
                // Ponemos pinpassword null, para que solicite el los datos del usuario en el proceso de reasignar contraseña.
                user.PinPassword = null;
            }

            var result = new GetInformationUserWalletResponse();
            result.Data = MapToResponseData(user);
            return result;
        }


        private Guid GetCongnitoUserId()
        {
            if (!_httpContextAccessor.HttpContext.Request.Headers.TryGetValue(EventLogConstants.CognitoUserIdHeaderName, out var headerCognitoUserIdValue))
                throw new BusinessException("CognitoUserIdHeader Required", StatusCodes.Status422UnprocessableEntity);

            var cognitoUserId = headerCognitoUserIdValue.FirstOrDefault() ?? null;

            if (cognitoUserId == null)
                throw new BusinessException("CognitoUserIdHeader Required", StatusCodes.Status422UnprocessableEntity);

            return Guid.Parse(cognitoUserId);
        }

        public static GetInformationUserWalletResponseData MapToResponseData(BankcoUserWallet userWallet)
        {
            return new GetInformationUserWalletResponseData
            {
                RelationShipId = userWallet.RelationShipId,
                Name = userWallet.Name,
                SurName = userWallet.SurName,
                PhoneNumber = userWallet.PhoneNumber,
                MaskedAccountBankCoPay = !string.IsNullOrEmpty(userWallet.NumberMasked) ? userWallet.NumberMasked : userWallet.NumberMasked,
                HasPinPassword = !string.IsNullOrEmpty(userWallet.PinPassword) ? true : false,
                UserLocked = userWallet.UserLockEndDate.HasValue ? userWallet.UserLockEndDate > DateTime.Now : false,
                UserLockEndDate = userWallet.UserLockEndDate,
                DocumentNumber = userWallet.DocumentNumber
            };
        }
    }
}
