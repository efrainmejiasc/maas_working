using AutoMapper;
using Vettica.Maas.App.BankCo.Business.Helpers;
using Vettica.Maas.App.BankCo.Data.ModelsContext;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response.UserWallet;

namespace Vettica.Maas.App.BankCo.Business.Mappings
{
    public class GeneralProfile : Profile
    {
        public GeneralProfile()
        {
            CreateMap<BankcoUserWallet, GetInformationUserWalletResponse>()
                .ForMember(dest => dest.Data, opt => opt.MapFrom(src => src))
                .ReverseMap();

            CreateMap<BankcoUserWallet, GetInformationUserWalletResponseData>()
                .ForMember(dest => dest.UserLocked, opt => opt.MapFrom(src => src.UserLockEndDate.HasValue ? src.UserLockEndDate > DateTime.Now : false))
                .ForMember(dest => dest.HasPinPassword, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.PinPassword )))
                .ForMember(dest => dest.MaskedAccountBankCoPay, opt => opt.MapFrom(src => string.IsNullOrEmpty(src.NumberMasked) ?
                                                                string.Concat("*", src.PhoneNumber.MaskString(0, src.PhoneNumber.Length - 5)) : src.NumberMasked))
                .ReverseMap();

            CreateMap<EventCounter, PostEventCounterResponse>()
                .ForMember(dest => dest.Data, opt => opt.MapFrom(src => src)).ReverseMap();

            CreateMap<EventCounter, PostEventCounterResponseData>().ReverseMap();
        }
    }
}
