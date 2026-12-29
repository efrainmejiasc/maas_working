using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Business.IBusiness;
using Vettica.Maas.App.RoutePlanner.DataRelationalModel.IRepositories;
using Vettica.Maas.App.RoutePlanner.DataRelationalModel.ModelContext;
using Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Business.Business
{
    public class CreateCustomerTripBusiness : ICreateCustomerTripBusiness
    {
        private readonly IMapper _mapper;
        private readonly IAplicationRepository _aplicationRepository;

        public CreateCustomerTripBusiness(IMapper mapper, 
                                          IAplicationRepository aplicationRepository) 
        {
            this._mapper = mapper;
            this._aplicationRepository = aplicationRepository;
        }

        public async Task<CommonPropertyResponseDto> CreateCustomerTripAsync(CreateCustomerTripRequestDto model,  int rpClientId)
        {
            var trip = this._mapper.Map<RPCustomerTrip>(model);
            trip.CreateDate = DateTime.Now;
            trip.RPClientId = rpClientId;
            trip = await this._aplicationRepository.InsertAsync(trip);

            return new CommonPropertyResponseDto
            {
                httpCode = 200,
                statusRequest = true,
                moreInformation = "Viaje creado exitosamente"
            };
        }

    }
}
