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
using Vettica.Maas.App.RoutePlanner.Dtos.Request.AppRequest;
using Vettica.Maas.App.RoutePlanner.Dtos.Response;
using Vettica.Maas.App.RoutePlanner.Infrastructure.IServices;

namespace Vettica.Maas.App.RoutePlanner.Business.Business
{
    public class HafasRetrieveJourneyDetailRealTimeBusiness : IHafasRetrieveJourneyDetailRealTimeBusiness
    {
        private readonly IMapper _mapper;
        private readonly IHttpRequestService _httpRequestService;
        private readonly HafasUrlsSettings _hafasUrlsSettings;
        private readonly HafasAuthSettings _hafasAuthSettings;
        private readonly IAplicationRepository _aplicationRepository;
        public HafasRetrieveJourneyDetailRealTimeBusiness(IMapper mapper,
                                                          IHttpRequestService httpRequestService,
                                                          HafasUrlsSettings hafasUrlsSettings,
                                                          HafasAuthSettings hafasAuthSettings,
                                                         IAplicationRepository aplicationRepository)
        {
            this._mapper = mapper;
            this._httpRequestService = httpRequestService;
            this._hafasAuthSettings = hafasAuthSettings;
            this._hafasUrlsSettings = hafasUrlsSettings;
            this._aplicationRepository = aplicationRepository;
        }

        public async Task<HafasRetrieveJourneyDetailRealTimeResponseDto> HafasRetrieveJourneyDetailRealTimeAsync(RetrieveJourneyDetailRealTimeRequestDto model)
        {
            model.accessId = this._hafasAuthSettings.HafasApiKey;
            string queryString = RequestQueryString.CreateQueryString<RetrieveJourneyDetailRealTimeRequestDto,
                                                                      RetrieveJourneyDetailRealTimeRequestDto>
                                                                      (model,
                                                                       new RetrieveJourneyDetailRealTimeRequestDto());

            var journeyDetail = await this._httpRequestService.Get<HafasRetrieveJourneyDetailRealTimeResponseDto>(this._hafasUrlsSettings.UrlBase +
                                                                                                                  this._hafasUrlsSettings.JourneyDetail +
                                                                                                                  queryString);

            journeyDetail.data = JsonConvert.DeserializeObject<RetrieveJourneyDetailRealTimeResponse>(journeyDetail.objJson);

            return journeyDetail;
        }
    }
}
