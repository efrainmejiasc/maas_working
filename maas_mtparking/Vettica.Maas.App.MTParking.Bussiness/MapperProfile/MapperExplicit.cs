using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Data.Models;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Models;
using Vettica.Maas.App.MTParking.Dtos.Request;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;

namespace Vettica.Maas.App.MTParking.Bussiness.MapperProfile
{
    public class MapperExplicit : IMapperExplicit
    {
        public  ICNotificationPaymentRequestDto ConvertToIncomelecNotification(SendNotificationPaymentRequestDto baseRequest)
        {
            if (baseRequest == null || baseRequest.data == null)
                throw new ArgumentNullException(nameof(baseRequest));

            return new ICNotificationPaymentRequestDto
            {
                placeId = baseRequest.data.placeId,
                sessionId = baseRequest.data.sessionId,
                localIdentifier = baseRequest.data.credentials?.localIdentifier
            };
        }

        public  APNotificationPaymentRequestDto ConvertToAccessParkNotification(SendNotificationPaymentRequestDto baseRequest)
        {
            if (baseRequest == null || baseRequest.data == null)
                throw new ArgumentNullException(nameof(baseRequest));

            var data = baseRequest.data;

            return new APNotificationPaymentRequestDto
            {
                PlaceId = data.placeId,
                SessionId = data.sessionId,
                PaymentId = data.quoteId,  
                RequiresInvoice = true,   

                Payment = new APPaymentRequest
                {
                    DateCollected = DateTime.Now, 

                    StartPeriodCovered = DateTime.Now, 
                    EndPeriodCovered = DateTime.Now,  
                    Currency = data.payment?.currency,
                    TaxIncluded = data.payment?.taxIncluded ?? false,
                    PaymentLines = data.payment?.paymentLine?.Select(pl => new APPaymentLineRequest
                    {
                        Type = pl.type,
                        Amount = (decimal)pl.amount

                    }).ToList() ?? new List<APPaymentLineRequest>()
                },

                Customer = new APCustomerRequest
                {
                    Name = data.customer.name, 
                    Surname =data.customer.surName,
                    IdentificationType = data.customer.identificationType,
                    IdentificationValue = data.customer.identificationNumber,
                    Email = data.customer.email
                }
            };
        }

        public  CreateOnDemandQuotePaymentRequestDto ConvertToMitteNotification(SendNotificationPaymentRequestDto baseRequest)
        {
            if (baseRequest == null || baseRequest.data == null)
                throw new ArgumentNullException(nameof(baseRequest));

            var data = baseRequest.data;

            return new CreateOnDemandQuotePaymentRequestDto
            {
                issuanceTime = data.issuanceTime.ToString("o"), 
                customerId = data.customerId,
                payment = new PaymentOnDemandQuoteRequest
                {
                    transactionId = data.payment?.transactionId,
                    currency = data.payment?.currency,
                    taxIncluded = data.payment?.taxIncluded ?? false,
                    paymentLine = data.payment?.paymentLine?.Select(pl => new PaymentLineOnDemandQuotePaymentRequest
                    {
                        type = pl.type,
                        amount = pl.amount
                    }).ToList() ?? new List<PaymentLineOnDemandQuotePaymentRequest>()
                }
            };
        }

        public   MTPaymentOnDemandQuote CreateMTPaymentOnDemandQuote(SendNotificationPaymentRequestDto baseRequest, string responseDescription, int responseCode, string ally, string maasAppId)
        {
            if (baseRequest == null || baseRequest.data == null)
                throw new ArgumentNullException(nameof(baseRequest));

            var data = baseRequest.data;

            return new MTPaymentOnDemandQuote
            {
                CognitoUserId = baseRequest.cognitoUserId,
                SessionId = data.sessionId,
                PlaceId = data.placeId,
                QuoteId = data.quoteId,
                IssuanceTime = data.issuanceTime.ToString("o"), 
                CustomerId = data.customerId,
                MaasAppId = maasAppId,
                CredentialType = data.credentials?.type,
                LocalIdentifier = data.credentials?.localIdentifier,
                Currency = data.payment?.currency,
                TaxIncluded = data.payment?.taxIncluded ?? false,
                PaymentType1 = data.payment?.paymentLine?.ElementAtOrDefault(0)?.type,
                PaymentAmount1 = data.payment?.paymentLine?.ElementAtOrDefault(0)?.amount ?? 0,
                PaymentType2 = data.payment?.paymentLine?.ElementAtOrDefault(1)?.type,
                PaymentAmount2 = data.payment?.paymentLine?.ElementAtOrDefault(1)?.amount ?? 0,
                CreateDate = DateTime.UtcNow,
                HttpResponseCode   = responseCode,
                ResponseDescription = responseDescription,
                Ally = ally
            };
        }


        public SendNotificationPaymentRequestDto SetSendNotificationPaymentRequest(string cognitoUserId,
                                                                                   string placeId,
                                                                                   string quoteId,
                                                                                   DateTime issuanceTime,
                                                                                   string  maasAppId,
                                                                                   string localIdentifier,
                                                                                   string credentialType,
                                                                                   bool taxIncluded,
                                                                                   double amountDeferred,
                                                                                   double amountSurcharge,
                                                                                   string sessionId,
                                                                                   string customerId,
                                                                                   string externalId,
                                                                                   string customerName,
                                                                                   string customerSurName,
                                                                                   string customerIdentificationType,
                                                                                   string customerIdentificationNumber,
                                                                                   string customerEmail,
                                                                                   string transactionId)
        {


            var paymentLines = new List<(string type, double amount)>
            {
              ("BASE", amountDeferred),
              ("SURCHARGE", amountSurcharge)
            };

            return new SendNotificationPaymentRequestDto
            {
                cognitoUserId = cognitoUserId,
                data = new SendNotificationPaymentRequest
                {
                    sessionId = sessionId,
                    placeId = placeId,
                    quoteId = quoteId,
                    issuanceTime = issuanceTime,
                    externalId = externalId,
                    customerId = customerId,
                    customer = new CustomerSendNotificationPaymentRequest
                    {
                        name = customerName,
                        surName = customerSurName,
                        identificationType = customerIdentificationType,
                        identificationNumber = customerIdentificationNumber,
                        email = customerEmail
                    },
                    credentials = new CredentialSendNotificationPaymentRequest
                    {
                        type = credentialType,
                        localIdentifier = localIdentifier
                    },
                    payment = new PaymentSendNotificationPaymentRequest
                    {
                        transactionId = transactionId,
                        currency = "COP",
                        taxIncluded = taxIncluded,
                        paymentLine = paymentLines.Select(pl => new PaymentLineSendNotificationPaymentRequest
                        {
                            type = pl.type,
                            amount = pl.amount
                        }).ToList()
                    }
                }
            };
        }

        public SendNotificationPaymentRequestDto CreateSendNotificationPaymentRequestDto(InfoSendNotificationPaymentModel source)
        {
            if (source == null) return null;

            return new SendNotificationPaymentRequestDto
            {
                data = new SendNotificationPaymentRequest
                {
                    cognitoUserId = source.cognitoUserId,
                    sessionId = source.sessionId,
                    placeId = source.placeId,
                    quoteId = source.quoteId,
                    issuanceTime = source.issuanceTime,
                    externalId = source.externalId,
                    customerId = source.customerId,
                    customer = new CustomerSendNotificationPaymentRequest
                    {
                        name = source.name,
                        surName = source.surName,
                        identificationType = source.identificationType,
                        identificationNumber = source.identificationNumber,
                        email = source.email
                    },
                    credentials = new CredentialSendNotificationPaymentRequest
                    {
                        type = source.type,
                        localIdentifier = source.localIdentifier
                    },
                    payment = new PaymentSendNotificationPaymentRequest
                    {
                        transactionId = source.transactionId,
                        currency = source.currency,
                        taxIncluded = source.taxIncluded,
                        paymentLine = new List<PaymentLineSendNotificationPaymentRequest>
                    {
                        new PaymentLineSendNotificationPaymentRequest
                        {
                            type = source.type1,
                            amount = source.amount1
                        },
                        new PaymentLineSendNotificationPaymentRequest
                        {
                            type = source.type2,
                            amount = source.amount2
                        }
                    }
                    }
                }
            };
        }
    }

}


