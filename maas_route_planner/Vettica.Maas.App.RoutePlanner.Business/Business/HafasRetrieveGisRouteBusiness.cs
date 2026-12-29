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
    public class HafasRetrieveGisRouteBusiness : IHafasRetrieveGisRouteBusiness
    {
        private readonly IMapper _mapper;
        private readonly IHttpRequestService _httpRequestService;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IRegisterManualDocumentDBBusiness _registerManualDocumentDBBusiness;
        private readonly HafasUrlsSettings _hafasUrlsSettings;
        public HafasRetrieveGisRouteBusiness(IMapper mapper,
                                             IHttpRequestService httpRequestService,
                                             IAplicationRepository aplicationRepository,
                                             IRegisterManualDocumentDBBusiness registerManualDocumentDBBusiness,
                                             HafasUrlsSettings hafasUrlsSettings)
        {
            this._mapper = mapper;
            this._httpRequestService = httpRequestService;
            this._aplicationRepository = aplicationRepository;
            this._hafasUrlsSettings = hafasUrlsSettings;
            this._registerManualDocumentDBBusiness = registerManualDocumentDBBusiness;
        }


        public async Task<HafasRetrieveGisRouteResponseDto> HafasRetrieveGisRouteAsync(RetrieveGisRouteRequestDto model)
        {
            string queryString = RequestQueryString.CreateQueryString<RetrieveGisRouteRequestDto,
                                                                      HafasRetrieveGisRouteRequestDto>
                                                                      (model,
                                                                       new HafasRetrieveGisRouteRequestDto());

            var station2Station = await this._httpRequestService.Get<HafasRetrieveGisRouteResponseDto>(this._hafasUrlsSettings.UrlBase +
                                                                                                       this._hafasUrlsSettings.GisRoute +
                                                                                                       queryString);

            station2Station.data = JsonConvert.DeserializeObject<RetrieveGisRouteResponse>(station2Station.objJson);

            // Llamada silenciosa al método RegisterManualDocumentDBAsync
            _ = Task.Run(async () =>
            {
                try
                {
                    var registerModel = new RegisterDocumentDBRequestDto
                    {
                        CognitoUserId = model.cognitoUserId,
                        Request = "RetrieveGisRouteRequest: " + JsonConvert.SerializeObject(model),
                        Response = "RetrieveGisRouteResponse: " + JsonConvert.SerializeObject(station2Station)
                    };

                    await this._registerManualDocumentDBBusiness.RegisterManualDocumentDBAsync(registerModel);
                }
                catch (Exception ex)
                {
                    // Manejar el error silenciosamente
                    Console.WriteLine($"Error en RegisterManualDocumentDBAsync: {ex.Message}");
                }
            });


            return station2Station;
        }
    }
}
