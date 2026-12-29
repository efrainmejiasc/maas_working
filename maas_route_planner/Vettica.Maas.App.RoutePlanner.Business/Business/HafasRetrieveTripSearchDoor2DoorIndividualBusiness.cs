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
    public class HafasRetrieveTripSearchDoor2DoorIndividualBusiness : IHafasRetrieveTripSearchDoor2DoorIndividualBusiness
    {
        private readonly IMapper _mapper;
        private readonly IHttpRequestService _httpRequestService;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly HafasUrlsSettings _hafasUrlsSettings;
        public HafasRetrieveTripSearchDoor2DoorIndividualBusiness(IMapper mapper,
                                                        IHttpRequestService httpRequestService,
                                                        IAplicationRepository aplicationRepository,
                                                        HafasUrlsSettings hafasUrlsSettings)
        {
            this._mapper = mapper;
            this._httpRequestService = httpRequestService;
            this._aplicationRepository = aplicationRepository;
            this._hafasUrlsSettings = hafasUrlsSettings;
        }

        public async Task<HafasRetrieveTripSearchDoor2DoorIndividualResponseDto> HafasRetrieveTripSearchDoor2DoorIndividualAsync(RetrieveTripSearchDoor2DoorIndividualRequestDto model)
        {
            string queryString = RequestQueryString.CreateQueryString<RetrieveTripSearchDoor2DoorIndividualRequestDto,
                                                                      RetrieveTripSearchDoor2DoorIndividualRequestDto>
                                                                      (model,
                                                                       new RetrieveTripSearchDoor2DoorIndividualRequestDto());

            var door2Door = await this._httpRequestService.Get<HafasRetrieveTripSearchDoor2DoorIndividualResponseDto>(this._hafasUrlsSettings.UrlBase +
                                                                                                                      this._hafasUrlsSettings.TripSearchDoor2Door +
                                                                                                                      queryString);

            door2Door.data = JsonConvert.DeserializeObject<RetrieveTripSearchDoor2DoorIndividualResponse>(door2Door.objJson);

            return door2Door;
        }
    }
}
