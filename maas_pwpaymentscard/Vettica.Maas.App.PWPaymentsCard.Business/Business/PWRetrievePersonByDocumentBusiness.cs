using AutoMapper;
using Newtonsoft.Json;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWRetrievePersonByDocumentBusiness : IPWRetrievePersonByDocumentBusiness
    {
        private readonly PWEndPointUrlSettings _endPointUrlSettings;
        private readonly IPWHttpRequestService _pwHttpRequestservice;
        private readonly IMapper _mapper;
        public PWRetrievePersonByDocumentBusiness(IPWHttpRequestService pwHttpRequestservice,
                                                  PWEndPointUrlSettings endPointUrlSettings,
                                                  IMapper mapper)
        {
            this._pwHttpRequestservice = pwHttpRequestservice;
            this._endPointUrlSettings = endPointUrlSettings;
            this._mapper = mapper;
        }

        public async Task<PWRetrievePersonByDocumentNumberResponseDto> RetrievePersonByDocumentNumberBusinessAsync(RetrievePersonByDocumentNumberRequestDto model)
        {
            var modelRequest = this._mapper.Map<PWRetrievePersonByDocumentNumberRequestDto>(model);

            var objRetrievePerson = await this._pwHttpRequestservice.PostHttpRequestApiTc<PWRetrievePersonByDocumentNumberRequestDto,
                                                                                          PWRetrievePersonByDocumentNumberResponseDto>
                                                                                          (this._endPointUrlSettings.RetrievePersonByDocumentNumber,
                                                                                          modelRequest,
                                                                                          model.cognitoUserId);

            if (objRetrievePerson.httpCode >= 200 && objRetrievePerson.httpCode <= 299)
            {
                if (!string.IsNullOrEmpty(objRetrievePerson.objJson))
                    objRetrievePerson.data = JsonConvert.DeserializeObject<RetrievePersonByDocumentNumberResponse>(objRetrievePerson.objJson);
                else
                {
                    objRetrievePerson.statusRequest = false;
                    objRetrievePerson.httpCode = 404;
                    objRetrievePerson.moreInformation = "El usuario de documento numero: " + model.nroDocumento + " no fue encontrado";
                }

            }

            return objRetrievePerson;
        }
    }
}
