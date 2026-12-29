using AutoMapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Business.IBusiness;
using Vettica.Maas.App.RoutePlanner.Common.Application;
using Vettica.Maas.App.RoutePlanner.Constants.ConfigSectionClass;
using Vettica.Maas.App.RoutePlanner.DataRelationalModel.IRepositories;
using Vettica.Maas.App.RoutePlanner.Dtos.Request;
using Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest;
using Vettica.Maas.App.RoutePlanner.Dtos.Response;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;
using Vettica.Maas.App.RoutePlanner.Infrastructure.IServices;

namespace Vettica.Maas.App.RoutePlanner.Business.Business
{
    public class HafasRetrieveLocationByNameBusiness : IHafasRetrieveLocationByNameBusiness
    {
        private readonly IMapper _mapper;
        private readonly IHttpRequestService _httpRequestService;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly HafasUrlsSettings _hafasUrlsSettings;
        private readonly IRegisterManualDocumentDBBusiness _registerManualDocumentDBBusiness;
        public HafasRetrieveLocationByNameBusiness(IMapper mapper,
                                                   IHttpRequestService httpRequestService,
                                                   IAplicationRepository aplicationRepository,
                                                   IRegisterManualDocumentDBBusiness registerManualDocumentDBBusiness,
                                                   HafasUrlsSettings hafasUrlsSettings)
        {
            this._mapper = mapper;
            this._httpRequestService = httpRequestService;
            this._aplicationRepository = aplicationRepository;
            this._registerManualDocumentDBBusiness = registerManualDocumentDBBusiness;
            this._hafasUrlsSettings = hafasUrlsSettings;
        }

        public async Task<CommonPropertyResponseDto> HafasRetrieveLocationByNameAsync(RetrieveLocationByNameRequestDto model)
        {
            string queryString = RequestQueryString.CreateQueryString<RetrieveLocationByNameRequestDto,
                                                                      HafasRetrieveLocationByNameRequestDto>
                                                                      (model, 
                                                                       new HafasRetrieveLocationByNameRequestDto());

            CommonPropertyResponseDto locationByName = null;

            if (String.IsNullOrEmpty(model.sattributes))
            {
                locationByName = await this._httpRequestService.Get<HafasRetrieveLocationByNameResponseDto>(this._hafasUrlsSettings.UrlBase +
                                                                                                           this._hafasUrlsSettings.LocationSearchByName +
                                                                                                           queryString);

                ((HafasRetrieveLocationByNameResponseDto)locationByName).data = JsonConvert.DeserializeObject<RetrieveLocationByName>(locationByName.objJson);
            }
            else
            {
                locationByName = await this._httpRequestService.Get<HafasRetrieveLocationByNameResponseAtributteDto>(this._hafasUrlsSettings.UrlBase +
                                                                                                           this._hafasUrlsSettings.LocationSearchByName +
                                                                                                           queryString);

                ((HafasRetrieveLocationByNameResponseAtributteDto)locationByName).data = JsonConvert.DeserializeObject<RetrieveLocationByNameAtributte>(locationByName.objJson);
            }

            

            // Llamada silenciosa al método RegisterManualDocumentDBAsync
            _ = Task.Run(async () =>
            {
                try
                {
                    var registerModel = new RegisterDocumentDBRequestDto
                    {
                        CognitoUserId = model.cognitoUserId,
                        Request = "RetrieveLocationByNameRequest: " + JsonConvert.SerializeObject(model),
                        Response = "RetrieveLocationByNameResponse: " + JsonConvert.SerializeObject(locationByName)
                    };

                    await this._registerManualDocumentDBBusiness.RegisterManualDocumentDBAsync(registerModel);
                }
                catch (Exception ex)
                {
                    // Manejar el error silenciosamente
                    Console.WriteLine($"Error en RegisterManualDocumentDBAsync: {ex.Message}");
                }
            });

            return locationByName;
        }
    }
}
