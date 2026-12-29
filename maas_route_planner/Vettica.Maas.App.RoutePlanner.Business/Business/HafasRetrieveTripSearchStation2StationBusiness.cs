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
    public class HafasRetrieveTripSearchStation2StationBusiness: IHafasRetrieveTripSearchStation2StationBusiness
    {
        private readonly IMapper _mapper;
        private readonly IHttpRequestService _httpRequestService;
        private readonly HafasUrlsSettings _hafasUrlsSettings;
        private readonly HafasAuthSettings _hafasAuthSettings;
        private readonly IAplicationRepository _aplicationRepository;
        public HafasRetrieveTripSearchStation2StationBusiness(IMapper mapper,
                                                              IHttpRequestService httpRequestService,
                                                              HafasAuthSettings hafasAuthSettings,
                                                              HafasUrlsSettings hafasUrlsSettings,
                                                              IAplicationRepository aplicationRepository)
        {
            this._mapper = mapper;
            this._httpRequestService = httpRequestService;
            this._hafasAuthSettings = hafasAuthSettings;
            this._hafasUrlsSettings = hafasUrlsSettings;
            this._aplicationRepository = aplicationRepository;
        }


        public async Task<HafasRetrieveTripSearchStation2StationResponseDto> HafasRetrieveTripSearchStation2StationAsync(RetrieveTripSearchStation2StationRequestDto model)
        {
            model.accessId = this._hafasAuthSettings.HafasApiKey;
            string queryString = RequestQueryString.CreateQueryString<RetrieveTripSearchStation2StationRequestDto,
                                                                      RetrieveTripSearchStation2StationRequestDto>
                                                                      (model,
                                                                       new RetrieveTripSearchStation2StationRequestDto());

            var station2Station = await this._httpRequestService.Get<HafasRetrieveTripSearchStation2StationResponseDto>(this._hafasUrlsSettings.UrlBase +
                                                                                                                        this._hafasUrlsSettings.TripSearchStation2Station +
                                                                                                                        queryString);

            station2Station.data = JsonConvert.DeserializeObject<RetrieveTripSearchStation2StationResponse>(station2Station.objJson);

            return station2Station;
        }
    }
}
