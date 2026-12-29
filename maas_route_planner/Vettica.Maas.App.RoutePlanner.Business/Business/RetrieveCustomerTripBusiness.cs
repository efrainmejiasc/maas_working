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
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Business.Business
{
    public class RetrieveCustomerTripBusiness : IRetrieveCustomerTripBusiness
    {
        private readonly IMapper _mapper;
        private readonly IAplicationRepository _aplicationRepository;

        public RetrieveCustomerTripBusiness(IMapper mapper,
                                            IAplicationRepository aplicationRepository)
        {
            this._mapper = mapper;
            this._aplicationRepository = aplicationRepository;
        }
        public async Task<RetrieveCustomerTripResponseDto> RetrieveCustomerTripAsync(string cognitoUserId, int rpClientId)
        {
            var trips = await this._aplicationRepository.GetLatestUniqueTripsAsync(cognitoUserId, rpClientId, 3);

            if (trips.Count() == 0)
            {
                return new RetrieveCustomerTripResponseDto
                {
                    httpCode = 404,
                    statusRequest = false,
                    moreInformation = "Usuario no posee viajes"
                };
            }

            var result = this._mapper.Map<List<RetrieveCustomerTripResponse>>(trips);

            return new RetrieveCustomerTripResponseDto
            {
                httpCode = 200,
                statusRequest = true,
                data = result
            };
        }

    }
}
