namespace Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest
{
    public class CancelDeferredOrderRequestDto
    {
        /// <summary>
        /// Identificador único del usuario en Cognito (AWS)
        /// Este ID se utiliza para autenticar y autorizar al usuario en el sistema
        /// </summary>
        public string cognitoUserId { get; set; }

        /// <summary>
        /// UUID único que identifica la orden diferida en el sistema
        /// Este identificador es generado al crear la orden preautorizada
        /// Ejemplo: "A8C48FE9-3817-482A-902B-3E63FB983DA0"
        /// </summary>
        public string order_uuid { get; set; }

        /// <summary>
        /// Referencia única de la transacción original
        /// Corresponde al ID de transacción generado en el sistema
        /// Ejemplo: "41609"
        /// </summary>
        public string reference { get; set; }

        /// <summary>
        /// Indica si la cancelación debe ser directa o requiere validaciones adicionales
        /// - true: Cancelación inmediata sin validaciones adicionales
        /// - false: Cancelación con validación de estado y reglas de negocio
        /// </summary>
        public bool directCancel { get; set; }
    }
}
