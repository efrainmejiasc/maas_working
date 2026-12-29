using Newtonsoft.Json;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWRetrieveTransactionBusiness : IPWRetrieveTransactionBusiness
    {
        private readonly PWEndPointUrlSettings _endPointUrlSettings;
        private readonly IPWHttpRequestService _pwHttpRequestservice;
        public PWRetrieveTransactionBusiness(IPWHttpRequestService pwHttpRequestservice,
                                             PWEndPointUrlSettings endPointUrlSettings)
        {
            this._pwHttpRequestservice = pwHttpRequestservice;
            this._endPointUrlSettings = endPointUrlSettings;
        }

        public async Task<PWRetrieveTransactionResponseDto> RetrieveTransactionBusinessAsync(string transactionId, string cognitoUserId)
        {
            var objRetrieveTransaction = await this._pwHttpRequestservice.GetHttpRequestApiTc<PWRetrieveTransactionResponseDto>
                                                                                             (string.Format(this._endPointUrlSettings.RetrieveTransaction, transactionId),
                                                                                             cognitoUserId);

            if (objRetrieveTransaction.httpCode >= 200 && objRetrieveTransaction.httpCode <= 299)
            {
                if (!string.IsNullOrEmpty(objRetrieveTransaction.objJson))
                {
                    objRetrieveTransaction.data = JsonConvert.DeserializeObject<RetrieveTransactionResponse>(objRetrieveTransaction.objJson);
                    if (!string.IsNullOrEmpty(objRetrieveTransaction.data.jsonresponse))
                        objRetrieveTransaction.dataInternal = JsonConvert.DeserializeObject<DataInternalRetrieveTransactionResponse>(objRetrieveTransaction.data.jsonresponse);
                }
                else
                    objRetrieveTransaction.moreInformation = "Payments Way respondio OK, pero sin datos";
            }

            return objRetrieveTransaction;
        }
    }
}
