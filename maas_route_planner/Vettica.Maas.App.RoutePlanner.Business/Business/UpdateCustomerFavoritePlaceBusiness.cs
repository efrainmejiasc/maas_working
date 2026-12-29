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
    public class UpdateCustomerFavoritePlaceBusiness : IUpdateCustomerFavoritePlaceBusiness
    {
        private readonly IMapper _mapper;
        private readonly IAplicationRepository _aplicationRepository;

        public UpdateCustomerFavoritePlaceBusiness(IMapper mapper,
                                                   IAplicationRepository aplicationRepository)
        {
            this._mapper = mapper;
            this._aplicationRepository = aplicationRepository;
        }

        public async Task<CommonPropertyResponseDto> UpdateCustomerFavoritePlaceAsync(UpdateCustomerFavoritePlaceRequestDto model, int rpclientId)
        {
      
            Expression<Func<RPCustomerFavoritePlace, bool>> expression = e => e.CognitoUserId == model.CognitoUserId &&
                                                                              e.RPClientId == rpclientId;
            var existsLstFavorite = await this._aplicationRepository.GetToListAsync(expression);
            if (existsLstFavorite.Count() == 0)
                return new CommonPropertyResponseDto
                {
                    httpCode = 404,
                    statusRequest = false,
                    moreInformation = "Usuario no posee lugares favoritos asociados"
                };

            var existsFavorite = existsLstFavorite.Where(x => (x.Longitude == model.Longitude && x.Latitude == model.Latitude) ||
                                                              (x.PlaceName.ToLower() == model.PlaceName.ToLower()) ||
                                                              (x.PlaceAddress.ToLower() == model.PlaceAddress.ToLower())).FirstOrDefault();

            if (existsFavorite != null && existsFavorite.RPCustomerFavoritePlaceId != model.RPCustomerFavoritePlaceId)
                return new CommonPropertyResponseDto
                {
                    httpCode = 422,
                    statusRequest = false,
                    moreInformation = "Ya existe un lugar favorito con caracteristica como: PG,Nombre o Direccion identica para este usuario"
                };

            existsFavorite = existsLstFavorite.Where(x => x.RPCustomerFavoritePlaceId == model.RPCustomerFavoritePlaceId).FirstOrDefault();
            if (existsFavorite == null)
                return new CommonPropertyResponseDto
                {
                    httpCode = 404,
                    statusRequest = false,
                    moreInformation = "El lugar favorito no existe"
                };

            model.CreateDate  = existsFavorite.CreateDate;
            var placeFavorite = this._mapper.Map<RPCustomerFavoritePlace>(model);
            placeFavorite.RPClientId = rpclientId;
            placeFavorite = await this._aplicationRepository.UpdateAsync(placeFavorite);

            return new CommonPropertyResponseDto
            {
                httpCode = 200,
                statusRequest = true,
                moreInformation = "Lugar favorito actualizado exitosamente"
            };
        }
    }
}
