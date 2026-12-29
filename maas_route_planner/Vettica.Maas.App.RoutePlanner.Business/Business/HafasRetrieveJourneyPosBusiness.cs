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
    public class HafasRetrieveJourneyPosBusiness : IHafasRetrieveJourneyPosBusiness
    {
        private readonly IMapper _mapper;
        private readonly IHttpRequestService _httpRequestService;
        private readonly HafasUrlsSettings _hafasUrlsSettings;
        private readonly HafasAuthSettings _hafasAuthSettings;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IRegisterManualDocumentDBBusiness _registerManualDocumentDBBusiness;
        public HafasRetrieveJourneyPosBusiness(IMapper mapper,
                                              IHttpRequestService httpRequestService,
                                              HafasUrlsSettings hafasUrlsSettings,
                                              HafasAuthSettings hafasAuthSettings,
                                              IRegisterManualDocumentDBBusiness registerManualDocumentDBBusiness,
                                              IAplicationRepository aplicationRepository)
        {
            this._mapper = mapper;
            this._httpRequestService = httpRequestService;
            this._hafasAuthSettings = hafasAuthSettings;
            this._hafasUrlsSettings = hafasUrlsSettings;
            this._aplicationRepository = aplicationRepository;
            this._registerManualDocumentDBBusiness = registerManualDocumentDBBusiness;
        }

        public async Task<HafasRetrieveJourneyPosResponseDto> HafasRetrieveJourneyPosAsync(RetrieveJourneyPosRequestDto model)
        {
            model.accessId = this._hafasAuthSettings.HafasApiKey;
            string queryString = RequestQueryString.CreateQueryString<RetrieveJourneyPosRequestDto,
                                                                      HafasRetrieveJourneyPosRequestDto>
                                                                      (model,
                                                                       new HafasRetrieveJourneyPosRequestDto());

            var journeyPos = await this._httpRequestService.Get<HafasRetrieveJourneyPosResponseDto>(this._hafasUrlsSettings.UrlBase +
                                                                                                          this._hafasUrlsSettings.JourneyPos +
                                                                                                          queryString);

            journeyPos.data = JsonConvert.DeserializeObject<RetrieveJourneyPosResponse>(journeyPos.objJson);

            // Llamada silenciosa al método RegisterManualDocumentDBAsync
            _ = Task.Run(async () =>
            {
                try
                {
                    var registerModel = new RegisterDocumentDBRequestDto
                    {
                        CognitoUserId = model.cognitoUserId,
                        Request = "RetrieveJourneyPosRequest: " + JsonConvert.SerializeObject(model),
                        Response = "RetrieveJourneyPosResponse: " + JsonConvert.SerializeObject(journeyPos)
                    };

                    await this._registerManualDocumentDBBusiness.RegisterManualDocumentDBAsync(registerModel);
                }
                catch (Exception ex)
                {
                    // Manejar el error silenciosamente
                    Console.WriteLine($"Error en RegisterManualDocumentDBAsync: {ex.Message}");
                }
            });

            return journeyPos;
        }
    }
}
