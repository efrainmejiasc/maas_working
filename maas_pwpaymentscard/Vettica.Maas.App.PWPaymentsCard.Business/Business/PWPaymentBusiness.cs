using Microsoft.Extensions.DependencyInjection;
using System.Linq.Expressions;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWPaymentBusiness : IPWPaymentBusiness
    {
        private readonly IAplicationRepository _aplicationRepository;
        private readonly ICustomerBlockBusiness _customerBlockBusiness;
        private readonly BackGroundWorkerBusiness _backGroundWorkerBusiness;
        private readonly IPWCreateTransactionBusiness _pwCreateTransactionBusiness;
        private readonly IPWCreateOrderTcClientBusiness _pwCreateOrderTcClientBusiness;
        private readonly IPWExecuteOrderTcClientBusiness _pwExecuteOrderTcClientBusiness;

        public PWPaymentBusiness(IAplicationRepository aplicationRepository,
                                 ICustomerBlockBusiness customerBlockBusiness,
                                 BackGroundWorkerBusiness backGroundWorkerBusiness,
                                 IPWCreateTransactionBusiness pwCreateTransactionBusiness,
                                 IPWCreateOrderTcClientBusiness pwCreateOrderTcClientBusiness,
                                 IPWExecuteOrderTcClientBusiness pwExecuteOrderTcClientBusiness)
        {
            this._aplicationRepository = aplicationRepository;
            this._customerBlockBusiness = customerBlockBusiness;
            this._backGroundWorkerBusiness = backGroundWorkerBusiness;
            this._pwCreateTransactionBusiness = pwCreateTransactionBusiness;
            this._pwCreateOrderTcClientBusiness = pwCreateOrderTcClientBusiness;
            this._pwExecuteOrderTcClientBusiness = pwExecuteOrderTcClientBusiness;
        }

        public async Task<PaymentOperationResponseDto> PaymentBusinessAsync(PaymentOperationRequestDto model)
        {
            var guidCognitoUserId = Guid.Parse(model.cognitoUserId);
            Expression<Func<UserMaasApp, bool>> um = e => e.CognitoUserId == guidCognitoUserId;
            var userMaasAppClient = await this._aplicationRepository.GetLastFirstOrDefaultAsync(um);
            if (userMaasAppClient == null)
                return SetCardVerificationPay(404, false, "No existe registro UserMaasApp");

            Expression<Func<PWPerson, bool>> ex = e => e.CognitoUserId == model.cognitoUserId && e.Enabled;
            var objPWPerson = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);

            if (objPWPerson == null)
                return SetCardVerificationPay(404, false, "No existe registro PWPerson");


            model.maasAppId = string.IsNullOrEmpty(model.maasAppId) ? Utilities.MaasAppIdGenerate(8) : model.maasAppId;
            var createTransactionRequest = new CreateTransactionRequestDto()
            {
                cognitoUserId = model.cognitoUserId,
                idperson = objPWPerson.PwResponsePersonId,
                amount = model.amount.ToString(),
                external_order = model.maasAppId,
                ip = model.ip,
                currencycode = "COP",
                additionalData = !string.IsNullOrEmpty(model.moduleName) ? model.moduleName : model.additionalData,
                moduleName = model.moduleName
            };

            var createTransactionResponse = await this._pwCreateTransactionBusiness.CreateTransactionBusinessAsync(createTransactionRequest);
            if (createTransactionResponse.httpCode >= 400)
            {
                return SetCardVerificationPay(createTransactionResponse.httpCode, false, string.IsNullOrEmpty(createTransactionResponse.httpMessage) ?
                                                                                         createTransactionResponse.moreInformation :
                                                                                         createTransactionResponse.httpMessage);
            }

            var createOrderRequest = new CreateOrderTcClientRequestDto()
            {
                cognitoUserId = model.cognitoUserId,
                url_ok = "www.miurlok.com",
                url_ko = "www.miurlko.com",
                description = model.additionalData,
                reference = createTransactionResponse.data.id,
                dynamic_descriptor = model.additionalData + " " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"),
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
            {
                return SetCardVerificationPay(createTransactionResponse.httpCode, false, string.IsNullOrEmpty(createTransactionResponse.httpMessage) ?
                                                                                        createTransactionResponse.moreInformation :
                                                                                        createTransactionResponse.httpMessage);
            }


            Expression<Func<PWTransaction, bool>> exx = e => e.PwResponseTransactionId == createTransactionResponse.data.id;
            var objPwTransaction = await this._aplicationRepository.GetFirstOrDefaultAsync(exx);
            if (objPwTransaction == null)
                return SetCardVerificationPay(404, false, "No existe registro PWTransaction");

            var executeOrderRequest = new ExecuteOrderTcClientRequestDto()
            {
                cognitoUserId = model.cognitoUserId,
                order_uuid = createOrderResponse.data.order.uuid,
                pwCustomerCardId = model.pwCustomerCardId,
                customer_ip = model.ip,
                idtransaction = Convert.ToInt32(createTransactionResponse.data.id),
                successResponse = true
            };
            var executeOrderResponse = await this._pwExecuteOrderTcClientBusiness.ExecuteOrderTcClientBusinessAsync(executeOrderRequest);
            if (executeOrderResponse.httpCode >= 400 || (executeOrderResponse.data.code == 200 && executeOrderResponse.data.order.status.ToUpper() != "SUCCESS"))
            {
                return SetCardVerificationPay(executeOrderResponse.httpCode, false, string.IsNullOrEmpty(executeOrderResponse.httpMessage) ?
                                                                                   executeOrderResponse.moreInformation :
                                                                                   executeOrderResponse.httpMessage);
            }

            model.moduleName = string.IsNullOrEmpty(model.moduleName) ? "No Definido" : model.moduleName;


            return SetCardVerificationPay(200, true, "SUCCESS", createTransactionResponse.data.maasAppId, createTransactionResponse.data.id, createOrderResponse.data.order.uuid);
        }


        private PaymentOperationResponseDto SetCardVerificationPay(int httpCode,
                                                                   bool statusRequest,
                                                                   string moreInformation = "")
        {
            return new PaymentOperationResponseDto()
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                moreInformation = moreInformation,
            };
        }


        private PaymentOperationResponseDto SetCardVerificationPay(int httpCode,
                                                                  bool statusRequest,
                                                                  string moreInformation,
                                                                  string maasAppId,
                                                                  string transactionId,
                                                                  string order_uuid)
        {
            return new PaymentOperationResponseDto()
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                moreInformation = moreInformation,
                Data = new PaymentOperationResponse()
                {
                    MaasAppId = maasAppId,
                    TransactionId = transactionId,
                    Order_Uuid = order_uuid
                }
            };
        }
    }
}