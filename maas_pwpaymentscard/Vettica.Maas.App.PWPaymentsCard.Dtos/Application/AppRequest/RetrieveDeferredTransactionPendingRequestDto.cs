using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class RetrieveDeferredTransactionPendingRequestDto
    {
        /// <summary>
        /// Identificador de usuario en AWS Cognito
        /// </summary>
        public string cognitoUserId { get; set; }

        /// <summary>
        /// Identificador de usuario en la tabla UserMaasApp
        /// </summary>
        public long userMaasAppId { get; set; }
    }
}
