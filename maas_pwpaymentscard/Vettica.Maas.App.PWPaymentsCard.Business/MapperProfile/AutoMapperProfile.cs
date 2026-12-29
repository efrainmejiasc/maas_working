using AutoMapper;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;


namespace Vettica.Maas.App.PWPaymentsCard.Business.MapperProfile
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            //REQUEST
            CreateMap<CreatePersonRequestDto, PWCreatePersonRequestDto>().ReverseMap();
            CreateMap<CreateTransactionRequestDto, PWCreateTransactionRequestDto>().ReverseMap();
            CreateMap<ReverseTransactionRequestDto, PWReverseTransactionRequestDto>().ReverseMap();
            CreateMap<ReverseTransactionRequestDto, PWReverseTransactionRequestDto>().ReverseMap();
            CreateMap<CreateOrderTcClientRequestDto, PWCreateOrderTcClientRequestDto>().ReverseMap();
            CreateMap<ExecuteOrderTcClientRequestDto, PWExecuteOrderTcClientRequestDto>().ReverseMap();
            CreateMap<TokenizeCustomerCardRequestDto, PWTokenizeCustomerCardRequestDto>().ReverseMap();
            CreateMap<RetrievePersonByDocumentNumberRequestDto, PWRetrievePersonByDocumentNumberRequestDto>().ReverseMap();
            CreateMap<TokenizeCustomerCardRequestDto, RestrictionAddCardRequestDto>().ReverseMap();


            //RESPONSE
            CreateMap<PWCreatePersonResponseDto, CreatePersonResponseDto>().ReverseMap();
            CreateMap<CreatePersonResponse, CreatePersonResponseApp>().ReverseMap();
            CreateMap<PWPerson, RetrievePersonResponseApp>().ReverseMap();
            CreateMap<PWCustomerCardResponse, PWCustomerCard>().ReverseMap();

            CreateMap<PWReverseTransactionResponseDto, ReverseTransactionResponseDto>().ReverseMap();
            CreateMap<ReverseTransactionResponse, ReverseTransactionResponseApp>().ReverseMap();

            CreateMap<PWCreateTransactionResponseDto, CreateTransactionResponseDto>().ReverseMap();
            CreateMap<DataCreateTransactionResponse, DataCreateTransactionResponseApp>().ReverseMap();
            CreateMap<IdstatusCreateTransactionResponse, IdstatusCreateTransactionResponseApp>().ReverseMap();

            CreateMap<PWExecuteOrderTcClientResponseDto, ExecuteOrderTcClientResponseDto>().ReverseMap();
            CreateMap<ExecuteOrderTcClientResponse, ExecuteOrderTcClientResponseApp>().ReverseMap();
            CreateMap<OrderExecuteOrderTcClientResponse, OrderExecuteOrderTcClientResponseApp>().ReverseMap();
            CreateMap<ClientExecuteOrderTcClientResponse, ClientExecuteOrderTcClientResponseApp>().ReverseMap();
            CreateMap<ExtraDataExecuteOrderTcClientResponse, ExtraDataExecuteOrderTcClientResponseApp>().ReverseMap();
            CreateMap<AntifraudExecuteOrderTcClientResponse, AntifraudExecuteOrderTcClientResponseApp>().ReverseMap();
            CreateMap<ClientExecuteOrderTcClientResponse, ClientExecuteOrderTcClientResponseApp>().ReverseMap();
            CreateMap<CofExecuteOrderTcClientResponse, CofExecuteOrderTcClientResponseApp>().ReverseMap();
            CreateMap<PaymentExecuteOrderTcClientResponse, PaymentExecuteOrderTcClientResponseApp>().ReverseMap();
            CreateMap<SourceExecuteOrderTcClientResponse, SourceExecuteOrderTcClientResponseApp>().ReverseMap();
            CreateMap<TransactionExecuteOrderTcClientResponse, TransactionExecuteOrderTcClientResponseApp>().ReverseMap();
            CreateMap<ErrorDetailsExecuteOrderTcClientResponse, ErrorDetailsExecuteOrderTcClientResponseApp>().ReverseMap();
            CreateMap<List<TransactionExecuteOrderTcClientResponse>, List<TransactionExecuteOrderTcClientResponseApp>>()
            .ConvertUsing((src, dest, context) => src.Select(x => context.Mapper.Map<TransactionExecuteOrderTcClientResponseApp>(x)).ToList());

            //CreateMap<PWCreateTransactionResponseDto, CreateTransactionResponseDto>().
            //ForMember(dest => dest.data, opt => opt.MapFrom(src => new DataCreateTransactionResponseApp
            //{
            //    id = src.data.id,
            //    amount = src.data.amount,
            //})).ReverseMap();

            CreateMap<CreateDeferredOrderRequestDto, PWCreateDeferredOrderRequestDto>().ReverseMap();
            CreateMap<ConfirmDeferredOrderRequestDto, PWConfirmDeferredOrderRequestDto>().ReverseMap();
            CreateMap<CancelDeferredOrderRequestDto, PWCancelDeferredOrderRequestDto>().ReverseMap();
            CreateMap<SaveCardSecureRequestDto, PWSaveCardSecureRequestDto>().ReverseMap();
            CreateMap<DeferredWorkFlowPaymentRequestDto, ConfirmDeferredOrderRequestDto>().ReverseMap();
            CreateMap<DeferredWorkFlowPaymentRequestDto, CancelDeferredOrderRequestDto>().ReverseMap();

            CreateMap<PWDeferredTransaction, PWDeferredTransactionResponse>().ReverseMap();
            CreateMap<PWDeferredTransaction, RetrieveDeferredTransactionPendingResponse>().ReverseMap();
            CreateMap<PWDeferredTransaction, TransactionsDetailsResponse>().ReverseMap();

        }
    }
}
