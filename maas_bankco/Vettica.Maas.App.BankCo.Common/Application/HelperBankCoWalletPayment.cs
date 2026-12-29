using Vettica.Maas.App.BankCo.Data.ModelsContext;

namespace Vettica.Maas.App.BankCo.Common.Application
{
    public class HelperBankCoWalletPayment
    {
        public static BankcoWalletPayment SetBankCoWalletPayment(string firmwareMobile ,
                                                                 DateTime createDate,
                                                                 DateTime cancelDate,
                                                                 string relationShipId,
                                                                 string accountTypeDestination,
                                                                 string accountNumberDestination,
                                                                 double amount,
                                                                 bool voidedTransaction,
                                                                 string trackingId,
                                                                 string descriptionTransaction,
                                                                 string messageId,
                                                                 string trackingIdBankco,
                                                                 string codeHttpResponse,
                                                                 string responseMessage)
        {
            var objBankcoWalletPayment = new BankcoWalletPayment
            {
                FirmwareMobile = firmwareMobile,
                CreateDate = createDate,
                CancelDate = cancelDate,
                RelationShipId = relationShipId,
                AccountTypeDestination = accountTypeDestination,
                AccountNumberDestination = accountNumberDestination,
                Amount = amount,
                VoidedTransaction = voidedTransaction,
                TrackingId = trackingId,
                DescriptionTransaction = descriptionTransaction,
                MessageId = messageId,
                TrackingIdBankco = trackingIdBankco,
                CodeHttpResponse = codeHttpResponse,
                ResponseMessage = responseMessage
            };


            return objBankcoWalletPayment;

        }
    }
}
