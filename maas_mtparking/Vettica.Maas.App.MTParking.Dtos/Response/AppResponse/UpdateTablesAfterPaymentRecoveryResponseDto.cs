using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Dtos.Response.AppResponse
{
    /// <summary>
    /// Respuesta general del proceso de actualización de tablas de parking
    /// después de la recuperación de pagos (incluye lista de resultados por ítem).
    /// </summary>
    public class UpdateTablesAfterPaymentRecoveryResponseDto : CommonPropertyResponseDto
    {
        /// <summary>
        /// Lista de resultados detallados por cada solicitud procesada
        /// (uno por cada ítem enviado en el request).
        /// </summary>
        public List<UpdateTablesAfterPaymentRecoveryResponse> data { get; set; }
    }

    /// <summary>
    /// Resultado de la actualización para un ítem específico del request.
    /// </summary>
    public class UpdateTablesAfterPaymentRecoveryResponse
    {
        /// <summary>
        /// Identificador MAAS de la transacción
        /// </summary>
        public string maasAppId { get; set; }

        /// <summary>
        /// Identificador MAAS base de ka transaccion
        /// </summary>
        public string? maasAppIdParent { get; set; }

        /// <summary>
        /// Información detallada del resultado para la sesión/operación procesada.
        /// </summary>
        public TransactionsDetailsResponse details { get; set; }
    }

    /// <summary>
    /// Detalle del resultado de la operación sobre una sesión de parking.
    /// </summary>
    public class TransactionsDetailsResponse
    {
        /// <summary>
        /// Identificador de la sesión de parking afectada (SessionId en MTParking).
        /// </summary>
        public string sessionId { get; set; }

        /// <summary>
        /// Estado final del pago asociado a la sesión
        /// (por ejemplo: PENDING, CONFIRMED, CANCELED).
        /// </summary>
        public string paymentStatus { get; set; }

        /// <summary>
        /// Código de resultado de la operación a nivel de detalle:
        /// 200=Éxito, 400=Request inválido, 404=Registro no encontrado, 422=Datos de sesión no válidos.
        /// </summary>
        public int code { get; set; }

        /// <summary>
        /// Mensaje descriptivo del resultado de la operación
        /// (éxito, motivo de error o condición especial).
        /// </summary>
        public string message { get; set; }
    }
}

