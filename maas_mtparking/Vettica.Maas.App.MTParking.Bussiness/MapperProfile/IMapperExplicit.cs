using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Data.Models;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Request;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;

namespace Vettica.Maas.App.MTParking.Bussiness.MapperProfile
{
    public interface IMapperExplicit
    {
        SendNotificationPaymentRequestDto CreateSendNotificationPaymentRequestDto(InfoSendNotificationPaymentModel source);
        ICNotificationPaymentRequestDto ConvertToIncomelecNotification(SendNotificationPaymentRequestDto baseRequest);
        APNotificationPaymentRequestDto ConvertToAccessParkNotification(SendNotificationPaymentRequestDto baseRequest);
        CreateOnDemandQuotePaymentRequestDto ConvertToMitteNotification(SendNotificationPaymentRequestDto baseRequest);
        public SendNotificationPaymentRequestDto SetSendNotificationPaymentRequest(string cognitoUserId,
                                                                                     string placeId,
                                                                                     string quoteId,
                                                                                     DateTime issuanceTime,
                                                                                     string maasAppId,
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
                                                                                     string transactionId);

        MTPaymentOnDemandQuote CreateMTPaymentOnDemandQuote(SendNotificationPaymentRequestDto baseRequest, string responseDescription, int responseCode, string ally, string maasAppId);
    }
}
