using Newtonsoft.Json;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWRetrieveAllTransactionStatusesBusiness : IPWRetrieveAllTransactionStatusesBusiness
    {
        private readonly PWEndPointUrlSettings _endPointUrlSettings;
        private readonly IPWHttpRequestService _pwHttpRequestservice;
        public PWRetrieveAllTransactionStatusesBusiness(IPWHttpRequestService pwHttpRequestservice,
                                                        PWEndPointUrlSettings endPointUrlSettings)
        {
            this._pwHttpRequestservice = pwHttpRequestservice;
            this._endPointUrlSettings = endPointUrlSettings;
        }

        public async Task<PWRetrieveAllTransactionStatusesResponseDto> RetrieveAllTransactionStatusesBusinessAsync()
        {
            var objRetrieveTransaction = await this._pwHttpRequestservice.GetHttpRequestApiTc<PWRetrieveAllTransactionStatusesResponseDto>
                                                                                            (this._endPointUrlSettings.RetrieveAllTransactionStatuses);

            if (objRetrieveTransaction.httpCode >= 200 && objRetrieveTransaction.httpCode <= 299)
            {
                if (!string.IsNullOrEmpty(objRetrieveTransaction.objJson))
                    objRetrieveTransaction.data = JsonConvert.DeserializeObject<List<RetrieveAllTransactionStatusesResponse>>(objRetrieveTransaction.objJson);
                else
                    objRetrieveTransaction.moreInformation = "Payments Way respondio OK, pero sin datos";
            }
            return objRetrieveTransaction;
        }
    }
}
