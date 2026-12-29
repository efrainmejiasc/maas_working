using Vettica.Maas.App.BankCo.Common.Utilities;
using Vettica.Maas.App.BankCo.Dtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Application.Request;
using static Vettica.Maas.App.BankCo.Constants.Enums.DocumentEnum;

namespace Vettica.Maas.App.BankCo.Common.Application
{
    public  class ValidateModelsConditions
    {
        public static string ValidationsAcceptTermsConditions(AcceptTermsRequestDto model) 
        { 
            if(!model.data.termsCondition.productTerms.acceptance ||
               !model.data.termsCondition.clausesCustomer.acceptance ||
               !model.data.termsCondition.walletTerms.acceptance) 
                return "Todos los terminos y condiciones deben ser aceptados.";
            
            else if(!EngineTools.EmailIsValid(model.data.customer.contactDetail.email))
                return "El email no es una direccion de correo valida.";

            else if(!EngineTools.AgeIsValid(Convert.ToDateTime(model.data.customer.personalData.birthDate)))
                return "La edad del cliente debe ser mayor de 18 años.";

            return "OK";
        }

        public static string  ValidateDocumentType (string type)
        {
            return type != DocumentTypes.CC.ToString() ? "El tipo de documento debe ser cedula de ciudadania CC" : "OK";
        }

        public static string ValidationsPrepareTransaction(CIPrepareTransactionRequestDto model)
        {
            if (!EngineTools.EmailIsValid(model.data.operation.contactDetail.email))
                return "El email no es una direccion de correo valida.";

            return "OK";
        }
    }
}
