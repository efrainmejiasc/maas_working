using AutoMapper;
using Newtonsoft.Json;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWReverseTransactionBusiness : IPWReverseTransactionBusiness
    {
        private readonly PWEndPointUrlSettings _endPointUrlSettings;
        private readonly IPWHttpRequestService _pwHttpRequestservice;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IMapper _mapper;
        public PWReverseTransactionBusiness(IPWHttpRequestService pwHttpRequestservice,
                                            PWEndPointUrlSettings endPointUrlSettings,
                                            IAplicationRepository aplicationRepository,
                                            IMapper mapper)
        {
            this._pwHttpRequestservice = pwHttpRequestservice;
            this._endPointUrlSettings = endPointUrlSettings;
            this._aplicationRepository = aplicationRepository;
            this._mapper = mapper;
        }

        public async Task<ReverseTransactionResponseDto> ReverseTransactionBusinessAsync(ReverseTransactionRequestDto model)
        {
            var modelRequest = this._mapper.Map<PWReverseTransactionRequestDto>(model);

            var objReverseTransaction = await this._pwHttpRequestservice.PostHttpRequestApiTc<PWReverseTransactionRequestDto,
                                                                                              PWReverseTransactionResponseDto>
                                                                                              (this._endPointUrlSettings.ReverseTransaction,
                                                                                              modelRequest,
                                                                                              model.cognitoUserId);

            var responseCode = objReverseTransaction.httpCode;
            var validationHash = "No_Aplica";
            var errorDescription = string.Empty;

            if (responseCode >= 200 && responseCode <= 299)
            {
                if (!string.IsNullOrEmpty(objReverseTransaction.objJson))
                {
                    objReverseTransaction.data = JsonConvert.DeserializeObject<ReverseTransactionResponse>(objReverseTransaction.objJson);
                    validationHash = objReverseTransaction.data?.validation_hash ?? "Hash_Vacio";
                }
                else
                {
                    validationHash = "Respuesta_Vacia";
                    objReverseTransaction.moreInformation = "Payments Way respondió OK, pero sin datos";
                }
            }
            else
            {
                errorDescription = objReverseTransaction?.httpMessage != null ?
                                                         objReverseTransaction.httpMessage.Substring(0, Math.Min(500, objReverseTransaction.httpMessage.Length)) :
                                                         string.Empty;
            }


            var transaction = SetPWReverseTransactionDB(model, validationHash, responseCode, errorDescription);
            await _aplicationRepository.InsertAsync(transaction);

            return _mapper.Map<ReverseTransactionResponseDto>(objReverseTransaction);
        }


        #region METODOS_PRIVADOS

        private PWReverseTransaction SetPWReverseTransactionDB(ReverseTransactionRequestDto x, string validationHash, int codeHttp, string errorDescription)
        {
            var reverseTransaction = new PWReverseTransaction()
            {
                PwTransactionId = x.idTransaction,
                CreateDate = Utilities.TimeColombia(),
                CognitoUserId = x.cognitoUserId,
                PwResponseValidationHash = validationHash,
                PwResponseCode = codeHttp,
                PwResponseErrorDescription = errorDescription
            };

            return reverseTransaction;
        }

        #endregion

    }
}
