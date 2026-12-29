using Amazon.Runtime.Internal;
using System.Linq.Expressions;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWCardParkingOnDemandQuotePaymentBusiness : IPWCardParkingOnDemandQuotePaymentBusiness
    {
        private readonly IPWCreateTransactionBusiness _pwCreateTransactionBusiness;
        private readonly IPWCreateOrderTcClientBusiness _pwCreateOrderTcClientBusiness;
        private readonly IPWExecuteOrderTcClientBusiness _pwExecuteOrderTcClientBusiness;
        private readonly IAplicationRepository _aplicationRepository;


        public PWCardParkingOnDemandQuotePaymentBusiness(IAplicationRepository aplicationRepository,
                                                         IPWCreateOrderTcClientBusiness pwCreateOrderTcClientBusiness,
                                                         IPWExecuteOrderTcClientBusiness pwExecuteOrderTcClientBusiness,
                                                         IPWCreateTransactionBusiness pwCreateTransactionBusiness)
        {
            this._aplicationRepository = aplicationRepository;
            this._pwCreateOrderTcClientBusiness = pwCreateOrderTcClientBusiness;
            this._pwExecuteOrderTcClientBusiness = pwExecuteOrderTcClientBusiness;
            this._pwCreateTransactionBusiness = pwCreateTransactionBusiness;
        }
        public async Task<CardParkingOnDemandQuotePaymentResponseDto> CardParkingOnDemandQuotePaymentBusinessAsync(CardParkingOnDemandPaymentRequestDto model)
        {
            // 1 Establecer informacion del cliente 
            Expression<Func<PWPerson, bool>> ex = e => e.CognitoUserId == model.cognitoUserId && e.Enabled;
            var person = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            if (person == null)
                return SetCardVerificationPay(404, false);

            //2 Establecer el IP de cliente para pago
            model.ip = string.IsNullOrEmpty(model.ip) ? Utilities.RandomColombiaBogotaIPv4() : model.ip;

            //3 Establecer identificador del pago de la aplicacion de MAAS
            var transactionIdentifier = string.Empty;
            if (string.IsNullOrEmpty(model.external_order))
                transactionIdentifier = Utilities.MaasAppIdGenerate(8);
            else
                transactionIdentifier = model.external_order;

            //4 Obtener todas las tarjetas de credito ("c") del cliente 
            var objCustomerCard = await this._aplicationRepository.GetListModuleCardClientAsync(model.cognitoUserId, "c");
            var objCustomerCardCount = objCustomerCard.Count;
            if (objCustomerCardCount == 0)
                return SetCardVerificationPay(404, false);

            // 5 Crear transaccion
            var createTransactionRequest = SetCreateTransactionRequest(model.cognitoUserId, person.PwResponsePersonId, model.amount, transactionIdentifier, model.ip); ;
            var createTransactionResponse = await this._pwCreateTransactionBusiness.CreateTransactionBusinessAsync(createTransactionRequest);

            if (createTransactionResponse.httpCode >= 400)
                return SetCardVerificationPay(createTransactionResponse.httpCode, false);

            //6 Crear Orden TC Cliient
            var createOrderRequest = SetCreateOrderTcClientRequest(model.cognitoUserId, createTransactionResponse.data.id);
            var createOrderResponse = await this._pwCreateOrderTcClientBusiness.CreateOrderTcClientBusinessAsync(createOrderRequest);

            if (createOrderResponse.httpCode >= 400)
                return SetCardVerificationPay(createOrderResponse.httpCode, false, transactionIdentifier);

            // 7 Ejecutar la orden con la tarjeta por defecto o la asociada al modulo de parking
            PWCustomerCardResponse cardRecord = RetrieveCardCreditToPayment(objCustomerCard);
            if (cardRecord == null)
                return SetCardVerificationPay(422, false);

            var requestModel = SetExecuteRequestDto(model, createOrderResponse, createTransactionResponse, model.ip, cardRecord.PwCustomerCardId);
            var executeOrderResponse = await this._pwExecuteOrderTcClientBusiness.ExecuteOrderTcClientBusinessAsync(requestModel);

            if (executeOrderResponse.data?.code == 200 && executeOrderResponse.data?.order?.status?.ToUpper() == "SUCCESS")
            {
                await UpdatePWDeferredTransaction(model);
                await InsertPWDeferredTransaction(model, createTransactionResponse);

                return SetCardVerificationPay(200,
                                              true,
                                              transactionIdentifier,
                                              string.IsNullOrEmpty(requestModel.order_uuid) ? string.Empty : requestModel.order_uuid);
            }

            return SetCardVerificationPay(400, false, transactionIdentifier);

        }

        #region PRIVATE_METHODS

        private CreateTransactionRequestDto SetCreateTransactionRequest(string cognitoUserId,
                                                                        string pwResponsePersonId,
                                                                        string amount,
                                                                        string transactionIdentifier,
                                                                        string ip)
        {
            return new CreateTransactionRequestDto()
            {
                cognitoUserId = cognitoUserId,
                idperson = pwResponsePersonId,
                amount = amount,
                external_order = transactionIdentifier,
                ip = ip,
                currencycode = "COP",
                additionalData = "Pago de parqueadero"
            };
        }


        private CreateOrderTcClientRequestDto SetCreateOrderTcClientRequest(string cognitoUserId,
                                                                            string transactionId)
        {
            return new CreateOrderTcClientRequestDto()
            {
                cognitoUserId = cognitoUserId,
                url_ok = "www.miurlok.com",
                url_ko = "www.miurlko.com",
                description = "Pago de parqueadero",
                reference = transactionId,
                dynamic_descriptor = "Pago de parqueadero",
                extra_data = new ExtraDataCreateOrderTcClientRequestApp
                {
                    payment = new PaymentCreateOrderTcClientRequestApp
                    {
                        installments = 1
                    }
                }
            };
        }

        private ExecuteOrderTcClientRequestDto SetExecuteRequestDto(CardParkingOnDemandPaymentRequestDto model,
                                                                    PWCreateOrderTcClientResponseDto createOrderResponse,
                                                                    CreateTransactionResponseDto createTransactionResponse,
                                                                    string ip,
                                                                    int pwCustomerCardId)
        {
            var executeOrderRequest = new ExecuteOrderTcClientRequestDto()
            {
                cognitoUserId = model.cognitoUserId,
                order_uuid = createOrderResponse.data.order.uuid,
                pwCustomerCardId = pwCustomerCardId,
                customer_ip = ip,
                idtransaction = Convert.ToInt32(createTransactionResponse.data.id),
                successResponse = true
            };

            return executeOrderRequest;
        }


        private CardParkingOnDemandQuotePaymentResponseDto SetCardVerificationPay(int httpCode,
                                                                                  bool statusRequest,
                                                                                  string maasAppId = "",
                                                                                  string order_uuid = "")
        {
            return new CardParkingOnDemandQuotePaymentResponseDto()
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                maasAppId = maasAppId,
                order_uuid = order_uuid
            };

        }

        private async Task<PWDeferredTransaction> UpdatePWDeferredTransaction(CardParkingOnDemandPaymentRequestDto model)
        {
            Expression<Func<PWDeferredTransaction, bool>> ex = e => e.CognitoUserId == model.cognitoUserId && e.MaasAppId == model.maasAppIdDeferred;
            var deferredTransaction = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);

            if (deferredTransaction != null)
            {
                deferredTransaction.Status = PaymentWorkflowStatus.CANCELED.ToString();
                deferredTransaction.DeferredAmountDebit = 0;
            }

            return await this._aplicationRepository.UpdateEntityNotTrackingAsync(deferredTransaction);
        }


        private async Task<PWDeferredTransaction> InsertPWDeferredTransaction(CardParkingOnDemandPaymentRequestDto request,
                                                                              CreateTransactionResponseDto transaction)
        {
            var currentDate = Utilities.TimeColombia();
            var amount = Convert.ToDecimal(request.amount);
            Expression<Func<PWTransaction, bool>> ex = e => e.CognitoUserId == request.cognitoUserId && e.MaasAppId == request.maasAppIdDeferred;
            var pwTransactionOriginal = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            Expression<Func<PWExecuteOrderTcClient, bool>> ez = e => e.CognitoUserId == request.cognitoUserId && e.PwResponseTransactionId == transaction.data.id;
            var pwExecuteOrder = await this._aplicationRepository.GetFirstOrDefaultAsync(ez);

            var deferredTransaction = new PWDeferredTransaction()
            {
                PwDeferredTransactionId = 0,
                CognitoUserId = request.cognitoUserId,
                MaasAppId = transaction.data.maasAppId,
                MaasAppIdParent = request.maasAppIdDeferred,
                DeferredAmount = amount,
                DeferredAmountFinal = amount,
                DeferredAmountDifference = 0,
                DeferredAmountDebit = amount,
                StatusOK = true,
                Status = PaymentWorkflowStatus.CONFIRMED.ToString(),
                Confirm = true,
                Cancel = false,
                DirectCancel = false,
                CreateDate = currentDate,
                ConfirmationDate = currentDate,
                ModuleName = "Parking",
                PwCustomerCardId = pwExecuteOrder.PwCustomerCardId,
                PwResponseTransactionId = transaction.data.id,
                ParentPwTransactionId = pwTransactionOriginal.PwResponseTransactionId,

            };

            return await this._aplicationRepository.InsertAsync(deferredTransaction);
        }


        private PWCustomerCardResponse RetrieveCardCreditToPayment(List<PWCustomerCardResponse> objCustomerCard)
        {
            var objCustomerCardCount = objCustomerCard.Count;
            if (objCustomerCard == null || objCustomerCardCount == 0)
                return null;

            PWCustomerCardResponse cardRecord;
            if (objCustomerCardCount == 1)
                cardRecord = objCustomerCard[0] ?? throw new InvalidOperationException("La tarjeta en posición 0 es null");
            else
            {
                cardRecord = objCustomerCard.FirstOrDefault(x => x != null &&
                                                                 x.ModuleName != null &&
                                                                 x.ModuleName.Contains("parking", StringComparison.OrdinalIgnoreCase))
                             ?? objCustomerCard[0];

                if (cardRecord == null)
                    return null;

            }

            if (cardRecord != null && cardRecord.CardType != null && cardRecord.CardType.ToLower() != "credito")
                return null;

            return cardRecord;
        }


        #endregion

    }
}