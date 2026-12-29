using System.Linq.Expressions;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWCardVerificationPayBusiness : IPWCardVerificationPayBusiness
    {
        private readonly IPWCreateOrderTcClientBusiness _pwCreateOrderTcClientBusiness;
        private readonly IPWExecuteOrderTcClientBusiness _pwExecuteOrderTcClientBusiness;
        private readonly IPWReverseTransactionBusiness _pwReverseTransactionBusiness;
        private readonly IAplicationRepository _aplicationRepository;

        public PWCardVerificationPayBusiness(IAplicationRepository aplicationRepository,
                                             IPWCreateOrderTcClientBusiness pwCreateOrderTcClientBusiness,
                                             IPWExecuteOrderTcClientBusiness pwExecuteOrderTcClientBusiness,
                                             IPWReverseTransactionBusiness pwReverseTransactionBusiness)
        {
            this._aplicationRepository = aplicationRepository;
            this._pwCreateOrderTcClientBusiness = pwCreateOrderTcClientBusiness;
            this._pwExecuteOrderTcClientBusiness = pwExecuteOrderTcClientBusiness;
            this._pwReverseTransactionBusiness = pwReverseTransactionBusiness;
        }

        public async Task<CardVerificationPayResponseDto> CardVerificationPayBusinessAsync(CardVerificationPayRequestDto model)
        {
            var createOrderRequest = new CreateOrderTcClientRequestDto()
            {
                cognitoUserId = model.cognitoUserId,
                url_ok = "www.miurlok.com",
                url_ko = "www.miurlko.com",
                description = model.description,
                reference = model.reference,
                dynamic_descriptor = model.dynamic_descriptor,
                moduleName = model.moduleName,
                extra_data = new ExtraDataCreateOrderTcClientRequestApp
                {
                    payment = new PaymentCreateOrderTcClientRequestApp
                    {
                        installments = 1
                    }
                }
            };
            var createOrderResponse = await this._pwCreateOrderTcClientBusiness.CreateOrderTcClientBusinessAsync(createOrderRequest);

            if (createOrderResponse.httpCode >= 400)
                return SetCardVerificationPay(createOrderResponse.httpCode, false);

            Expression<Func<PWTransaction, bool>> ex = e => e.PwResponseTransactionId == model.reference;
            var objPwTransaction = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            if (objPwTransaction == null)
                return SetCardVerificationPay(404, false);

            var executeOrderRequest = new ExecuteOrderTcClientRequestDto()
            {
                cognitoUserId = model.cognitoUserId,
                order_uuid = createOrderResponse.data.order.uuid,
                pwCustomerCardId = model.pwCustomerCardId,
                customer_ip = objPwTransaction.Ip,
                idtransaction = Convert.ToInt32(model.reference),
                successResponse = true
            };
            var executeOrderResponse = await this._pwExecuteOrderTcClientBusiness.ExecuteOrderTcClientBusinessAsync(executeOrderRequest);

            if (executeOrderResponse.httpCode >= 400 || (executeOrderResponse.data.code == 200 && executeOrderResponse.data.order.status.ToUpper() != "SUCCESS"))
                return SetCardVerificationPay(executeOrderResponse.httpCode, false);

            var reverseTransactionRequest = new ReverseTransactionRequestDto()
            {
                cognitoUserId = model.cognitoUserId,
                idTransaction = model.reference
            };

            await this._pwReverseTransactionBusiness.ReverseTransactionBusinessAsync(reverseTransactionRequest);

            string cardType = executeOrderResponse?.data?.order?.transactions?.FirstOrDefault()?.source?.type;
            return SetCardVerificationPay(200, true, cardType);
        }


        private CardVerificationPayResponseDto SetCardVerificationPay(int httpCode, bool statusRequest, string cardType = "")
        {
            return new CardVerificationPayResponseDto()
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                data = new DetailsCardVerificationPayResponse()
                {
                    cardType = cardType
                }
            };
        }
    }
}
