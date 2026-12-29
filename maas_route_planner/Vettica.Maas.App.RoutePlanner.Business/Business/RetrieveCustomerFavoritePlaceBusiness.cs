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
using Vettica.Maas.App.RoutePlanner.Dtos.Request;
using Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Business.Business
{
    public class RetrieveCustomerFavoritePlaceBusiness : IRetrieveCustomerFavoritePlaceBusiness
    {
        private readonly IMapper _mapper;
        private readonly IAplicationRepository _aplicationRepository;

        public RetrieveCustomerFavoritePlaceBusiness(IMapper mapper,
                                                     IAplicationRepository aplicationRepository)
        {
            this._mapper = mapper;
            this._aplicationRepository = aplicationRepository;
        }

        public async Task<RetrieveCustomerFavoritePlaceResponseDto> RetrieveCustomerFavoritePlaceAsync(string cognitoUserId , int rpClientId)
        {
            Expression<Func<RPCustomerFavoritePlace, bool>> expression = e => e.CognitoUserId == cognitoUserId  && e.RPClientId == rpClientId;
            var favoritePlaces = await this._aplicationRepository.GetToListAsync(expression);
            if (favoritePlaces.Count() == 0)
            {
                return new RetrieveCustomerFavoritePlaceResponseDto
                {
                    httpCode = 404,
                    statusRequest = false,
                    moreInformation = "Usuario no posee lugares favoritos asociados"
                };
            }

            var result = this._mapper.Map<List<RetrieveCustomerFavoritePlaceResponse>>(favoritePlaces);

            return new RetrieveCustomerFavoritePlaceResponseDto
            {
                httpCode = 200,
                statusRequest = true,
                data = result 
            };
        }
    }
}
