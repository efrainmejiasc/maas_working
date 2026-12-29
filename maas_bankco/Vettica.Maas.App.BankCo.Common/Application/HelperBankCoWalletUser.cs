using Vettica.Maas.App.BankCo.Data.ModelsContext;

namespace Vettica.Maas.App.BankCo.Common.Application
{
    public class HelperBankCoWalletUser
    {
        public static BankcoUserWallet SetBankCoUserWallet(string firmwareMobil,string name,
                                                           string surName,string documentType, 
                                                           string documentNumber, DateTime birthDate, DateOnly? issuedDate, string email, string emailNoPrivate,
                                                           string phoneNumber,int productTermsVersion,string enrollmentKey,
                                                           string key, string relationShipId, bool syncronization,
                                                           DateTime createDate,bool userEnabled,string pinpassword, string numberMasked, DateTime? TyCAceptanceDate = null)
        {
            var objBankCoUserWallet = new BankcoUserWallet
            {
                FirmwareMobile = !string.IsNullOrEmpty(firmwareMobil) ? firmwareMobil : string.Empty,
                Name = !string.IsNullOrEmpty(name) ? name : string.Empty,
                SurName = !string.IsNullOrEmpty(surName) ? surName : string.Empty,
                DocumentType = !string.IsNullOrEmpty(documentType) ? documentType : string.Empty,
                DocumentNumber = !string.IsNullOrEmpty(documentNumber) ? documentNumber : string.Empty,
                BirthDate = birthDate,
                IssuedDate = issuedDate,
                Email = !string.IsNullOrEmpty(email) ? email : string.Empty,
                EmailNoPrivate = !string.IsNullOrEmpty(emailNoPrivate) ? emailNoPrivate : string.Empty,
                PhoneNumber = !string.IsNullOrEmpty(phoneNumber) ? phoneNumber : string.Empty,
                ProductTermsVersion = productTermsVersion > 0 ? productTermsVersion: 0,
                EnrollmentKey = !string.IsNullOrEmpty(enrollmentKey) ? enrollmentKey : string.Empty,
                Key = !string.IsNullOrEmpty(key) ? key : string.Empty,
                RelationShipId = !string.IsNullOrEmpty(relationShipId) ? relationShipId : string.Empty,
                Syncronization = syncronization,
                CreateDate = createDate,
                UserEnabled = userEnabled,
                PinPassword = !string.IsNullOrEmpty(pinpassword) ? pinpassword : string.Empty,
                NumberMasked = !string.IsNullOrEmpty(numberMasked) ? numberMasked : string.Empty,
                TyCAcceptanceDate = TyCAceptanceDate,

            };


            return objBankCoUserWallet; 

        }
    }
}
