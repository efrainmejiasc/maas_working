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
    public class HafasRetrieveDataInformationBusiness : IHafasRetrieveDataInformationBusiness
    {
        private readonly IMapper _mapper;
        private readonly IHttpRequestService _httpRequestService;
        private readonly HafasUrlsSettings _hafasUrlsSettings;
        private readonly HafasAuthSettings _hafasAuthSettings;
        private readonly IAplicationRepository _aplicationRepository;
        public HafasRetrieveDataInformationBusiness(IMapper mapper,
                                                    IHttpRequestService httpRequestService,
                                                    IAplicationRepository aplicationRepository,
                                                    HafasUrlsSettings hafasUrlsSettings,
                                                    HafasAuthSettings hafasAuthSettings)
        {
            this._mapper = mapper;
            this._httpRequestService = httpRequestService;
            this._hafasAuthSettings = hafasAuthSettings;
            this._hafasUrlsSettings = hafasUrlsSettings;
            this._aplicationRepository = aplicationRepository;
        }

        public async Task<HafasRetrieveDataInformationResponseDto> HafasRetrieveDataInformationAsync(RetrieveDataInformationRequestDto model)
        {
            model.accessId = this._hafasAuthSettings.HafasApiKey;
            string queryString = RequestQueryString.CreateQueryString<RetrieveDataInformationRequestDto,
                                                                      RetrieveDataInformationRequestDto>
                                                                      (model,
                                                                       new RetrieveDataInformationRequestDto());

            var dataInformation = await this._httpRequestService.Get<HafasRetrieveDataInformationResponseDto>(this._hafasUrlsSettings.UrlBase +
                                                                                                              this._hafasUrlsSettings.DataInformation +
                                                                                                              queryString);

            dataInformation.data = JsonConvert.DeserializeObject<RetrieveDataInformationResponse>(dataInformation.objJson);

            return dataInformation;
        }
    }
}
