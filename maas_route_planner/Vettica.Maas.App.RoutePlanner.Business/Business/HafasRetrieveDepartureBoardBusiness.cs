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
    public class HafasRetrieveDepartureBoardBusiness : IHafasRetrieveDepartureBoardBusiness
    {
        private readonly IMapper _mapper;
        private readonly IHttpRequestService _httpRequestService;
        private readonly HafasUrlsSettings _hafasUrlsSettings;
        private readonly HafasAuthSettings _hafasAuthSettings;
        private readonly IAplicationRepository _aplicationRepository;
        public HafasRetrieveDepartureBoardBusiness(IMapper mapper,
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

        public async Task<HafasRetrieveDepartureBoardResponseDto> HafasRetrieveDepartureBoardAsync(RetrieveDepartureBoardRequestDto model)
        {
            model.accessId = this._hafasAuthSettings.HafasApiKey;
            string queryString = RequestQueryString.CreateQueryString<RetrieveDepartureBoardRequestDto,
                                                                      RetrieveDepartureBoardRequestDto>
                                                                      (model,
                                                                       new RetrieveDepartureBoardRequestDto());

            var departureBoard = await this._httpRequestService.Get<HafasRetrieveDepartureBoardResponseDto>(this._hafasUrlsSettings.UrlBase +
                                                                                                            this._hafasUrlsSettings.DepartureBoard +
                                                                                                            queryString);

            departureBoard.data = JsonConvert.DeserializeObject<RetrieveDepartureBoardResponse>(departureBoard.objJson);

            return departureBoard;
        }
    }
}
