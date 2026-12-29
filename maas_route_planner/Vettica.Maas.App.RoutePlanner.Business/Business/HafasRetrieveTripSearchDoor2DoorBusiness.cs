using AutoMapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Business.IBusiness;
using Vettica.Maas.App.RoutePlanner.Common.Application;
using Vettica.Maas.App.RoutePlanner.Constants.ConfigSectionClass;
using Vettica.Maas.App.RoutePlanner.DataRelationalModel.IRepositories;
using Vettica.Maas.App.RoutePlanner.Dtos.Request;
using Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest;
using Vettica.Maas.App.RoutePlanner.Dtos.Response;
using Vettica.Maas.App.RoutePlanner.Infrastructure.IServices;

namespace Vettica.Maas.App.RoutePlanner.Business.Business
{
    public class HafasRetrieveTripSearchDoor2DoorBusiness : IHafasRetrieveTripSearchDoor2DoorBusiness
    {
        private readonly IMapper _mapper;
        private readonly HafasUrlsSettings _hafasUrlsSettings;
        private readonly IHttpRequestService _httpRequestService;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly ICreateCustomerTripBusiness _createCustomerTripBusiness;
        private readonly IRegisterManualDocumentDBBusiness _registerManualDocumentDBBusiness;

        public HafasRetrieveTripSearchDoor2DoorBusiness(IMapper mapper,
                                                        IHttpRequestService httpRequestService,
                                                        IAplicationRepository aplicationRepository,
                                                        HafasUrlsSettings hafasUrlsSettings,
                                                        IRegisterManualDocumentDBBusiness registerManualDocumentDBBusiness,
                                                        ICreateCustomerTripBusiness createCustomerTripBusiness)
        {
            this._mapper = mapper;
            this._httpRequestService = httpRequestService;
            this._aplicationRepository = aplicationRepository;
            this._hafasUrlsSettings = hafasUrlsSettings;
            this._createCustomerTripBusiness = createCustomerTripBusiness;
            this._registerManualDocumentDBBusiness = registerManualDocumentDBBusiness;
        }

        public async Task<HafasRetrieveTripSearchDoor2DoorResponseDto> HafasRetrieveTripSearchDoor2DoorAsync(RetrieveTripSearchDoor2DoorRequestDto model, int rpclientId)
        {
            string queryString = RequestQueryString.CreateQueryStringNotZero<RetrieveTripSearchDoor2DoorRequestDto,
                                                                             HafasRetrieveTripSearchDoor2DoorRequestDto>
                                                                            (model,
                                                                             new HafasRetrieveTripSearchDoor2DoorRequestDto());

            var door2Door = await this._httpRequestService.Get<HafasRetrieveTripSearchDoor2DoorResponseDto>(this._hafasUrlsSettings.UrlBase +
                                                                                                            this._hafasUrlsSettings.TripSearchDoor2Door +
                                                                                                            queryString);

            door2Door.data = JsonConvert.DeserializeObject<RetrieveTripSearchDoor2DoorResponse>(door2Door.objJson);

            

            if (!string.IsNullOrEmpty(model.cognitoUserId)  &&  !string.IsNullOrEmpty(model.tripName) && 
                !string.IsNullOrEmpty(model.tripAddress) && !string.IsNullOrEmpty(model.destCoordLat) && !string.IsNullOrEmpty(model.destCoordLong))
            {
                var customerTrip = SetCreateCustomerTripRequest(model);
                await this._createCustomerTripBusiness.CreateCustomerTripAsync(customerTrip, rpclientId);
            }

            // Llamada silenciosa al método RegisterManualDocumentDBAsync
            _ = Task.Run(async () =>
            {
                try
                {
                    var registerModel = new RegisterDocumentDBRequestDto
                    {
                        CognitoUserId = model.cognitoUserId,
                        Request = "RetrieveTripSearchDoor2DoorRequest: " + JsonConvert.SerializeObject(model),
                        Response = "RetrieveTripSearchDoor2DoorResponse: " + JsonConvert.SerializeObject(door2Door)
                    };

                    await this._registerManualDocumentDBBusiness.RegisterManualDocumentDBAsync(registerModel);
                }
                catch (Exception ex)
                {
                    // Manejar el error silenciosamente
                    Console.WriteLine($"Error en RegisterManualDocumentDBAsync: {ex.Message}");
                }
            });

            return door2Door;
        }

        private CreateCustomerTripRequestDto SetCreateCustomerTripRequest(RetrieveTripSearchDoor2DoorRequestDto model)
        {
            return new CreateCustomerTripRequestDto
            {
                CognitoUserId = model.cognitoUserId,
                TripName = model.tripName,
                TripAddress = model.tripAddress,
                Latitude = Convert.ToDouble(model.destCoordLat),
                Longitude = Convert.ToDouble(model.destCoordLong),
            };

        }
    }
}
