using AutoMapper;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Request;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.MTParking.Bussiness.MapperProfile
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<CreateCustomerRequestAppDto, CreateCustomerRequestDto>().ReverseMap();
            CreateMap<UpdateCustomerRequestAppDto, UpdateCustomerRequestDto>().ReverseMap();

            CreateMap<SessionCreatedNotificationRequestDto, MTParkingCreateSession>().ReverseMap();
            CreateMap<SessionEndedNotificationRequestDto, MTParkingEndedSession>().ReverseMap();

            CreateMap<MTParkingCustomer, RetrieveMTParkingCustomerRecordAppResponse>().ReverseMap();

            CreateMap<UpdateCustomerRequestDto, UpdateCustomerRequestAppDto>().ReverseMap();
            CreateMap<CredentialUpdateCustomerRequest, CredentialUpdateCustomerAppRequest>().ReverseMap();

            CreateMap<RetrieveParkingCustomerActiveServiceResponse, MTParkingCreateSession>().ReverseMap();

            CreateMap<CreateOnDemandQuotePaymentRequestAppDto, CreateOnDemandQuotePaymentRequestDto>().ReverseMap();

            CreateMap<MTParkingCustomerResponse, MTParkingCustomer>().ReverseMap();

            CreateMap<SessionInvoiceNotificationRequestDto, MTParkingSessionInvoiceNotification>()
             .ForMember(dest => dest.AssignedRightId, opt => opt.MapFrom(src => src.assignedRightId))
             .ForMember(dest => dest.PaymentId, opt => opt.MapFrom(src => src.paymentId))
             .ForMember(dest => dest.InvoiceSystem, opt => opt.MapFrom(src => src.invoice.invoiceSystem))
             .ForMember(dest => dest.InvoiceNumber, opt => opt.MapFrom(src => src.invoice.invoiceNumber))
             .ForMember(dest => dest.InvoiceCode, opt => opt.MapFrom(src => src.invoice.invoiceCode))
             .ForMember(dest => dest.QrCode, opt => opt.MapFrom(src => src.invoice.qrCode))
             .ForMember(dest => dest.InvoiceUrl, opt => opt.MapFrom(src => src.invoice.invoiceUrl))
             .ForMember(dest => dest.InvoiceId, opt => opt.MapFrom(src => src.invoice.invoiceId))
                                                                                                 .ReverseMap()
             .ForPath(dest => dest.assignedRightId, opt => opt.MapFrom(src => src.AssignedRightId))
             .ForPath(dest => dest.paymentId, opt => opt.MapFrom(src => src.PaymentId))
             .ForPath(dest => dest.invoice.invoiceSystem, opt => opt.MapFrom(src => src.InvoiceSystem))
             .ForPath(dest => dest.invoice.invoiceNumber, opt => opt.MapFrom(src => src.InvoiceNumber))
             .ForPath(dest => dest.invoice.invoiceCode, opt => opt.MapFrom(src => src.InvoiceCode))
             .ForPath(dest => dest.invoice.qrCode, opt => opt.MapFrom(src => src.QrCode))
             .ForPath(dest => dest.invoice.invoiceUrl, opt => opt.MapFrom(src => src.InvoiceUrl))
             .ForPath(dest => dest.invoice.invoiceId, opt => opt.MapFrom(src => src.InvoiceId))
                                                                                                .ReverseMap();

            CreateMap<MTParkingEndedSession,RetrieveSessionInfoResponse>().ReverseMap();

        }


    }
}

