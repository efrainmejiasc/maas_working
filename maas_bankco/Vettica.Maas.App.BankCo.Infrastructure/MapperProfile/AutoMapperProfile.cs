using AutoMapper;
using Vettica.Maas.App.BankCo.Data.ModelsContext;
using Vettica.Maas.App.BankCo.Dtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response.UserWallet;

namespace Vettica.Maas.App.BankCo.Infrastructure.MapperProfile
{
    public class AutoMapperProfile: Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<AcceptTermsRequestDto, BankCoAcceptTermsRequestDto>().ReverseMap();
            CreateMap<CreateProductRequestDto,BankCoCreateProductRequestDto>().ReverseMap();
            CreateMap<CustomerTermsRequestDto,BankCoCustomerTermsRequestDto>().ReverseMap();
            CreateMap<ValidateOtpRequestDto, BankCoValidateOtpRequestDto>().ReverseMap();
            CreateMap<WalletInformationRequestDto, BankCoWalletInformationRequestDto>().ReverseMap();
            CreateMap<WSCustomerAuthenticateRequestDto, BankCoWSCustomerAuthenticateRequestDto>().ReverseMap();
            CreateMap<WSCustomerValidateRequestDto, BankCoWSCustomerValidateRequestDto>().ReverseMap();
            CreateMap<WSCustomerVerificationRequestDto, BankCoWSCustomerValidateRequestDto>().ReverseMap();
            CreateMap<WSEnrollmentRegisterRequestDto, BankCoWSEnrollmentRegisterRequestDto>().ReverseMap();
            CreateMap<WSEnrollmentRegisterRequestDto, BankCoWSEnrollmentRegisterRequestDto>().ReverseMap();
            CreateMap<WSWalletListProductRequestDto, BankCoWSWalletListProductRequestDto>().ReverseMap();
            CreateMap<CIRetrieveTermsRequestDto, BankCoCIRetrieveTermsRequestDto>().ReverseMap();
            CreateMap<CIPrepareTransactionRequestDto, BankCoCIPrepareTransactionRequestDto>().ReverseMap();
            CreateMap<CIRetrieveStatusTransactionRequestDto, BankCoCIRetrieveStatusTransactionRequestDto>().ReverseMap();
            CreateMap<TransfersBetweenAccountsRequestDto, BankCoTransfersBetweenAccountsRequestDto>().ReverseMap();
            CreateMap<AccountsTransfersVoidRequestDto, BankCoAccountsTransfersVoidRequestDto>().ReverseMap();
            CreateMap<BankCoTransfersMovementsBetweenAccountsResponseDto, BankcoWalletPayment>().ReverseMap();

            CreateMap<WSRegisterTermsRequestDto, BankCoWSRegisterTermsRequestDto>().ReverseMap();

            CreateMap<RSIAuthRequestDto, BankCoRSIAuthRequestDto>().ReverseMap();
            CreateMap<RSIRenewRequestDto, BankCoRSIRenewRequestDto>().ReverseMap();

            CreateMap<BankCoSecurityCodeGenerateAndSendRequest, SecurityCodeGenerateAndSendRequestDto>().ReverseMap();
            CreateMap<BankCoSecurityCodeValidateRequest, SecurityCodeValidateRequestDto>().ReverseMap();
            CreateMap<BankcoUserWallet, GetInformationUserWalletResponseData>().ReverseMap();

        }
    }
}
