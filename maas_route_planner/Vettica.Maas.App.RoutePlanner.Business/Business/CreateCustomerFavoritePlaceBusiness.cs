using AutoMapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Business.IBusiness;
using Vettica.Maas.App.RoutePlanner.Constants.ConfigSectionClass;
using Vettica.Maas.App.RoutePlanner.DataRelationalModel.IRepositories;
using Vettica.Maas.App.RoutePlanner.DataRelationalModel.ModelContext;
using Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;
using Vettica.Maas.App.RoutePlanner.Infrastructure.IServices;
using Vettica.Maas.App.RoutePlanner.Infrastructure.Services;

namespace Vettica.Maas.App.RoutePlanner.Business.Business
{
    public class CreateCustomerFavoritePlaceBusiness : ICreateCustomerFavoritePlaceBusiness
    {
        private readonly IMapper _mapper;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IRegisterManualDocumentDBBusiness _registerManualDocumentDBBusiness;

        public CreateCustomerFavoritePlaceBusiness(IMapper mapper,
                                                   IAplicationRepository aplicationRepository, 
                                                   IRegisterManualDocumentDBBusiness registerManualDocumentDBBusiness)
        {
            this._mapper = mapper;
            this._aplicationRepository = aplicationRepository;
            this._registerManualDocumentDBBusiness = registerManualDocumentDBBusiness;
        }

        public async Task<CommonPropertyResponseDto> CreateCustomerFavoritePlaceAsync(CreateCustomerFavoritePlaceRequestDto model, int rpClientId)
        {
            Expression<Func<RPCustomerFavoritePlace, bool>> expression = e => e.CognitoUserId == model.CognitoUserId &&
                                                                              e.RPClientId == rpClientId &&
                                                                             ((e.Longitude == model.Longitude && e.Latitude == model.Latitude) ||
                                                                              (e.PlaceName.ToLower() == model.PlaceName.ToLower()) ||
                                                                              (e.PlaceAddress.ToLower() == model.PlaceAddress.ToLower()));

            var existsFavorite = await this._aplicationRepository.GetFirstOrDefaultAsync(expression);
            if(existsFavorite != null)
            {
                return new CommonPropertyResponseDto
                {
                    httpCode = 422,
                    statusRequest = false,
                    moreInformation = "Ya existe un lugar favorito con caracteristica como: PG,Nombre o Direccion identica para este usuario"
                };
            }

            var placeFavorite = this._mapper.Map<RPCustomerFavoritePlace>(model);
            placeFavorite.CreateDate = DateTime.Now;
            placeFavorite.RPClientId = rpClientId;
            placeFavorite = await this._aplicationRepository.InsertAsync(placeFavorite);

            // Llamada silenciosa al método RegisterManualDocumentDBAsync
            _ = Task.Run(async () =>
            {
                try
                {
                    var registerModel = new RegisterDocumentDBRequestDto
                    {
                        CognitoUserId = model.CognitoUserId,
                        Request = "CreateCustomerFavoritePlaceRequest: " + JsonConvert.SerializeObject(placeFavorite),
                        Response = "CreateCustomerFavoritePlaceResponse: " + JsonConvert.SerializeObject(existsFavorite)
                    };

                    await this._registerManualDocumentDBBusiness.RegisterManualDocumentDBAsync(registerModel);
                }
                catch (Exception ex)
                {
                    // Manejar el error silenciosamente
                    Console.WriteLine($"Error en RegisterManualDocumentDBAsync: {ex.Message}");
                }
            });

            return new CommonPropertyResponseDto
            {
                httpCode = 200,
                statusRequest = true,
                moreInformation = "Lugar favorito creado exitosamente"
            };
        }
    }

}
