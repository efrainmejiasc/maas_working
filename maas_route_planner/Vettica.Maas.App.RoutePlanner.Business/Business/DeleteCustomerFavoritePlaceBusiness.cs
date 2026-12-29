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
    public class DeleteCustomerFavoritePlaceBusiness : IDeleteCustomerFavoritePlaceBusiness
    {
        private readonly IMapper _mapper;
        private readonly IAplicationRepository _aplicationRepository;

        public DeleteCustomerFavoritePlaceBusiness(IMapper mapper,
                                                   IAplicationRepository aplicationRepository)
        {
            this._mapper = mapper;
            this._aplicationRepository = aplicationRepository;
        }

        public async Task<CommonPropertyResponseDto> DeleteCustomerFavoritePlaceAsync(DeleteCustomerFavoritePlaceRequestDto model)
        {
            Expression<Func<RPCustomerFavoritePlace, bool>> expression = e => e.RPCustomerFavoritePlaceId == model.RPCustomerFavoritePlaceId;
            var existsFavorite = await this._aplicationRepository.GetFirstOrDefaultAsync(expression);
            if (existsFavorite == null)
            {
                return new CommonPropertyResponseDto
                {
                    httpCode = 404,
                    statusRequest = false,
                    moreInformation = "El lugar favorito no existe"
                };
            }

            await this._aplicationRepository.DeleteAsync(expression);

            return new CommonPropertyResponseDto
            {
                httpCode = 200,
                statusRequest = true,
                moreInformation = "Lugar favorito eliminado exitosamente"
            };
        }
    }
}
