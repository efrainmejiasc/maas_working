using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Models;
using Vettica.Maas.App.MTParking.Dtos.Request;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class CreatePaymentNotificationBusiness : ICreatePaymentNotificationBusiness
    {
        private readonly ICreateOnDemandQuotePaymentBusiness _createOnDemandQuotePaymentBusiness;
        public  CreatePaymentNotificationBusiness(ICreateOnDemandQuotePaymentBusiness createOnDemandQuotePaymentBusiness)
        {
            this._createOnDemandQuotePaymentBusiness = createOnDemandQuotePaymentBusiness;
        }

        public async Task CreateNotificationPaymentToMitte(SessionEndedNotificationRequestDto model,
                                                           MTParkingEndedSession sessionEndedNotification,
                                                           string cognitoUserId,
                                                           string maasAppId,
                                                           decimal amount,
                                                           decimal surchargeAmount,
                                                           string customerId)
        {
            var requestModel = SetCreateOnDemandQuotePaymentRequestApp(cognitoUserId,
                                                                       model.placeId,
                                                                       model.quoteId,
                                                                       DateTime.UtcNow.ToString(),
                                                                       maasAppId,
                                                                       model.localIdentifier,
                                                                       model.credentialType,
                                                                       sessionEndedNotification.TaxIncluded,
                                                                       Convert.ToDouble(amount),
                                                                       Convert.ToDouble(surchargeAmount),
                                                                       model.sessionId,
                                                                       customerId);

            //NOTIFICACION DEL PAGO
            var createOnDemandQuotePayment = await this._createOnDemandQuotePaymentBusiness.CreateOnDemandQuotePaymentAsync(requestModel);
            if (createOnDemandQuotePayment.httpCode >= 200 && createOnDemandQuotePayment.httpCode <= 299)
                Console.WriteLine("CREATE_ON_DEMAN_QUOTE_PAYMENT: " + createOnDemandQuotePayment.httpCode.ToString() + "Paid Notify Success");
            else
                Console.WriteLine("CREATE_ON_DEMAN_QUOTE_PAYMENT: " + createOnDemandQuotePayment.httpCode.ToString() + "Paid Notify Failed");
        }

        private CreateOnDemandQuotePaymentRequestAppDto SetCreateOnDemandQuotePaymentRequestApp(string cognitoUserId,
                                                                                                string placeId,
                                                                                                string quoteId,
                                                                                                string issuanceTime,
                                                                                                string maasAppId,
                                                                                                string localIdentifier,
                                                                                                string typeIdentifier,
                                                                                                bool taxIncluded,
                                                                                                double baseAmount,
                                                                                                double surchargeAmount,
                                                                                                string sessionId,
                                                                                                string customerId)
        {
            var receipt = new ReceiptModel
            {
                quoteId = quoteId,
                issuanceTime = issuanceTime,
                transactionId = maasAppId,
                localIdentifier = localIdentifier,
                typeIdentifier = typeIdentifier,
                taxIncluded = taxIncluded,
                baseAmount = baseAmount,
                surchargeAmount = surchargeAmount,
                customerId = customerId
            };

            var createOnDemandQuotePaymentRequest = new CreateOnDemandQuotePaymentRequestAppDto
            {
                cognitoUserId = cognitoUserId,
                sessionId = sessionId,
                placeId = placeId,
                quoteId = quoteId,
                issuanceTime = issuanceTime,
                externalId = maasAppId,
                customerId = customerId,
                credentials = new CredentialOnDemandQuotePaymentRequest
                {
                    type = typeIdentifier,
                    localIdentifier = localIdentifier
                },
                payment = new PaymentOnDemandQuoteRequest
                {
                    transactionId = maasAppId,
                    currency = "COP",
                    taxIncluded = taxIncluded,
                    paymentLine = new List<PaymentLineOnDemandQuotePaymentRequest>
                    {
                      new PaymentLineOnDemandQuotePaymentRequest
                      {
                        type = "BASE",
                        amount = baseAmount
                      },
                      new PaymentLineOnDemandQuotePaymentRequest
                      {
                        type = "SURCHARGE",
                        amount = surchargeAmount
                      }
                    }
                }
            };

            return createOnDemandQuotePaymentRequest;
        }

    }
}
