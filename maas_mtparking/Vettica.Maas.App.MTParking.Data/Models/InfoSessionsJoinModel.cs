using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Data.Models
{
    public class InfoSessionsJoinModel
    {
        /// <summary>
        /// Identificador de la sesión de estacionamiento.
        /// </summary>
        public string SessionId { get; set; }

        /// <summary>
        /// Identificador de la ubicación de estacionamiento.
        /// </summary>
        public string PlaceId { get; set; }

        /// <summary>
        /// Tipo de credencial utilizada para identificar el vehículo.
        /// </summary>
        public string CredentialType { get; set; }

        /// <summary>
        /// Valor de la credencial identificada.
        /// </summary>
        public string LocalIdentifier { get; set; }

        /// <summary>
        /// Valor de notificacion de final de session.
        /// </summary>
        public bool EndedSession { get; set; }

        /// <summary>
        /// Nombre del aliado.
        /// </summary>
        public string Ally { get; set; }

        /// <summary>
        /// Monto preautorizado inicial.
        /// </summary>
        public decimal InitialAmount { get; set; }

        /// <summary>
        /// Monto preautorizado final.
        /// </summary>
        public decimal FinalAmount { get; set; }

        /// <summary>
        /// Monto Pendiente.
        /// </summary>
        public decimal AmountDebit { get; set; }

        /// <summary>
        /// Marca de tiempo UTC cuando comenzó la actividad.
        /// </summary>
        public DateTime? ActualStart { get; set; }

        /// <summary>
        /// Marca de tiempo UTC cuando terminó la actividad.
        /// </summary>
        public DateTime? ActualEnd { get; set; }

        /// <summary>
        /// Estado del pago.
        /// </summary>
        public string PaymentStatus { get; set; }

        /// <summary>
        /// Identificador de la transaccion interna.
        /// </summary>
        public string MaasAppId { get; set; }

        /// <summary>
        /// Identificador de la transaccion en la api de paymentsway.
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// Identificador cognito AWS.
        /// </summary>
        public string CognitoUserId { get; set; }

    }
}
