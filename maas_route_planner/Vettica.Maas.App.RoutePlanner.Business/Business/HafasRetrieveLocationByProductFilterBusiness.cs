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
    public class HafasRetrieveLocationByProductFilterBusiness : IHafasRetrieveLocationByProductFilterBusiness
    {
        private readonly IMapper _mapper;
        private readonly IHttpRequestService _httpRequestService;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly HafasUrlsSettings _hafasUrlsSettings;
        private readonly HafasAuthSettings _hafasAuthSettings;
        public HafasRetrieveLocationByProductFilterBusiness(IMapper mapper,
                                                            IHttpRequestService httpRequestService,
                                                            IAplicationRepository aplicationRepository,
                                                            HafasUrlsSettings hafasUrlsSettings,
                                                            HafasAuthSettings hafasAuthSettings)
        {
            this._mapper = mapper;
            this._httpRequestService = httpRequestService;
            this._aplicationRepository = aplicationRepository;
            this._hafasUrlsSettings = hafasUrlsSettings;
            this._hafasAuthSettings = hafasAuthSettings;
        }

        public async Task<HafasRetrieveLocationByProductFilterResponseDto> HafasRetrieveLocationByProductFilterAsync(RetrieveLocationByProductFilterRequestDto model)
        {
            model.accessId = this._hafasAuthSettings.HafasApiKey;
            string queryString = RequestQueryString.CreateQueryString<RetrieveLocationByProductFilterRequestDto,
                                                                      RetrieveLocationByProductFilterRequestDto>
                                                                      (model,
                                                                       new RetrieveLocationByProductFilterRequestDto());

            var locationByProductFilter = await this._httpRequestService.Get<HafasRetrieveLocationByProductFilterResponseDto>(this._hafasUrlsSettings.UrlBase +
                                                                                                                              this._hafasUrlsSettings.LocationSearchByProduct +
                                                                                                                              queryString);

            locationByProductFilter.data = JsonConvert.DeserializeObject<RetrieveLocationByProductFilter>(locationByProductFilter.objJson);

            return locationByProductFilter;
        }
    }
}
