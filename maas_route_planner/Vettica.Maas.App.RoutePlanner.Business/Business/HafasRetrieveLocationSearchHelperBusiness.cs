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
    public class HafasRetrieveLocationSearchHelperBusiness : IHafasRetrieveLocationSearchHelperBusiness
    {
        private readonly IMapper _mapper;
        private readonly IHttpRequestService _httpRequestService;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly HafasUrlsSettings _hafasUrlsSettings;
        public HafasRetrieveLocationSearchHelperBusiness(IMapper mapper,
                                                         IHttpRequestService httpRequestService,
                                                         IAplicationRepository aplicationRepository,
                                                         HafasUrlsSettings hafasUrlsSettings)
        {
            this._mapper = mapper;
            this._httpRequestService = httpRequestService;
            this._aplicationRepository = aplicationRepository;
            this._hafasUrlsSettings = hafasUrlsSettings;
        }


        public async Task<HafasRetrieveLocationSearchHelperResponseDto> HafasRetrieveLocationSearchHelperAsync(RetrieveLocationSearchHelperRequestDto model)
        {
            string queryString = RequestQueryString.CreateQueryString<RetrieveLocationSearchHelperRequestDto,
                                                                      RetrieveLocationSearchHelperRequestDto>
                                                                      (model,
                                                                       new RetrieveLocationSearchHelperRequestDto());

            var station2Station = await this._httpRequestService.Get<HafasRetrieveLocationSearchHelperResponseDto>(this._hafasUrlsSettings.UrlBase +
                                                                                                       this._hafasUrlsSettings.LocationSearchHelper +
                                                                                                       queryString);

            station2Station.data = JsonConvert.DeserializeObject<RetrieveLocationSearchHelperResponse>(station2Station.objJson);

            return station2Station;
        }
    }
}
