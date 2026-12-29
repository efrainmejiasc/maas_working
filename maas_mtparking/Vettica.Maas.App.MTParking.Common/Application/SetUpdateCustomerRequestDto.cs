using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.MTParking.Common.Application
{
    public class SetUpdateCustomerRequestDto
    {
        public static UpdateCustomerRequestAppDto SetUpdateCustomerRequest(RetrieveCustomerWithSession item, bool automaticAccess)
        {
            return new UpdateCustomerRequestAppDto
            {
                cognitoUserId = item.CognitoUserId,
                //name = item.Name,
                autoAssign = true,
                automaticAccess = automaticAccess,
                credentials = new List<CredentialUpdateCustomerAppRequest>
                {
                   new CredentialUpdateCustomerAppRequest
                   {
                       type = item.CredentialType,
                       localIdentifier = item.LocalIdentifier,
                       currentType = item.CredentialType,
                       currentLocalIdentifier = item.LocalIdentifier,
                   }
                }
            };
        }

        public static UpdateCustomerRequestAppDto SetUpdateCustomerRequest(string cognitoUserId,
                                                                           bool automaticAccess,
                                                                           string type,
                                                                           string identifier)
        {
            return new UpdateCustomerRequestAppDto
            {
                cognitoUserId = cognitoUserId,
                autoAssign = true,
                automaticAccess = automaticAccess,
                credentials = new List<CredentialUpdateCustomerAppRequest>
                {
                   new CredentialUpdateCustomerAppRequest
                   {
                       currentType = type,
                       currentLocalIdentifier = identifier,
                   }
                }
            };
        }
    }
}
