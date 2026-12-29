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
    public class HafasRetrieveLocationSearchNearbyBusiness : IHafasRetrieveLocationSearchNearbyBusiness
    {
        private readonly IMapper _mapper;
        private readonly IHttpRequestService _httpRequestService;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly HafasUrlsSettings _hafasUrlsSettings;
        public HafasRetrieveLocationSearchNearbyBusiness(IMapper mapper,
                                                         IHttpRequestService httpRequestService,
                                                         IAplicationRepository aplicationRepository,
                                                         HafasUrlsSettings hafasUrlsSettings)
        {
            this._mapper = mapper;
            this._httpRequestService = httpRequestService;
            this._aplicationRepository = aplicationRepository;
            this._hafasUrlsSettings = hafasUrlsSettings;
        }

        public async Task<HafasRetrieveLocationSearchNearbyResponseDto> HafasRetrieveLocationSearchNearbyAsync(RetrieveLocationSearchNearbyRequestDto model)
        {
            string queryString = RequestQueryString.CreateQueryString<RetrieveLocationSearchNearbyRequestDto,
                                                                      RetrieveLocationSearchNearbyRequestDto>
                                                                      (model,
                                                                       new RetrieveLocationSearchNearbyRequestDto());

            var locationSearchNearby = await this._httpRequestService.Get<HafasRetrieveLocationSearchNearbyResponseDto>(this._hafasUrlsSettings.UrlBase +
                                                                                                            this._hafasUrlsSettings.LocationSearchNearby +
                                                                                                            queryString);

            locationSearchNearby.data = JsonConvert.DeserializeObject<RetrieveLocationSearchNearby>(locationSearchNearby.objJson);

            return locationSearchNearby;
        }
    }
}
