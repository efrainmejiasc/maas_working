using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.DataRelationalModel.ModelContext;
using Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Business.MapperProfile
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<CreateCustomerTripRequestDto, RPCustomerTrip>().ReverseMap();
            CreateMap<RPCustomerTrip, RetrieveCustomerTripResponse>().ReverseMap();
            CreateMap<RPCustomerFavoritePlace, CreateCustomerFavoritePlaceRequestDto>().ReverseMap();
            CreateMap<RPCustomerFavoritePlace, UpdateCustomerFavoritePlaceRequestDto>().ReverseMap();
            CreateMap<RPCustomerFavoritePlace, RetrieveCustomerFavoritePlaceResponse>().ReverseMap();
        }
    }
}
