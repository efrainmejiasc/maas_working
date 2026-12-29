using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Dtos.Response.AppResponse
{
    /// <summary>
    /// DTO de respuesta para flujo de trabajo diferido que hereda de CommonPropertyResponseDto
    /// Contiene los datos específicos de la respuesta de transacciones diferidas
    /// </summary>
    public class PWCreateDeferredPaymentAppResponseDto : CommonPropertyResponseDto
    {
        /// <summary>
        /// Datos específicos de la respuesta del flujo de trabajo diferido
        /// </summary>
        public DeferredWorkFlowResponse data { get; set; }
    }

    /// <summary>
    /// Clase que representa los datos específicos de la respuesta de flujo de trabajo diferido
    /// Contiene información detallada sobre la transacción diferida procesada
    /// </summary>
    public class DeferredWorkFlowResponse
    {
        /// <summary>
        /// Identificador único del usuario en Amazon Cognito
        /// </summary>
        public string cognitoUserId { get; set; }

        /// <summary>
        /// Identificador único de la transacción procesada
        /// </summary>
        public string transactionId { get; set; }

        /// <summary>
        /// UUID único que identifica la orden asociada a la transacción
        /// </summary>
        public string order_uuid { get; set; }

        /// <summary>
        /// Identificador de la aplicación MaaS (Mobility as a Service)
        /// </summary>
        public string maasAppId { get; set; }

        /// <summary>
        /// Monto de la transacción en formato string
        /// </summary>
        public string amount { get; set; }

        /// <summary>
        /// Identificador único de la tarjeta del cliente en el sistema Payment Wall
        /// </summary>
        public int pwCustomerCardId { get; set; }
    }
}
