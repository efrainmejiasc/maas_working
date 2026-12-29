using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext
{
    public class PWDeferredTransaction
    {
        /// <summary>
        /// Identificador único de la transacción diferida (clave primaria)
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PwDeferredTransactionId { get; set; }

        /// <summary>
        /// Identificador del usuario en Cognito (AWS) que realiza la transacción
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string CognitoUserId { get; set; }

        /// <summary>
        /// Identificador de la aplicación MaaS (Middleware as a Service) asociada
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string MaasAppId { get; set; }

        /// <summary>
        /// Identificador de la aplicación MaaS padre, si esta transacción es hija de otra
        /// </summary>
        [MaxLength(50)]
        public string? MaasAppIdParent { get; set; }

        /// <summary>
        /// Monto original diferido de la transacción
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(15,2)")]
        public decimal DeferredAmount { get; set; }

        /// <summary>
        /// Monto final de la transacción después de la confirmación
        /// </summary>
        [Column(TypeName = "decimal(15,2)")]
        public decimal? DeferredAmountFinal { get; set; }

        /// <summary>
        /// Diferencia entre el monto final y el monto diferido original
        /// </summary>
        [Column(TypeName = "decimal(15,2)")]
        public decimal? DeferredAmountDifference { get; set; }

        /// <summary>
        /// Monto debitado o cobrado de la transacción
        /// </summary>
        [Column(TypeName = "decimal(15,2)")]
        public decimal? DeferredAmountDebit { get; set; }

        /// <summary>
        /// Estado actual de la transacción (ej: Pendiente, Confirmada, Cancelada)
        /// </summary>
        [MaxLength(50)]
        public string Status { get; set; }

        /// <summary>
        /// Indica si el estado de la transacción es satisfactorio
        /// </summary>
        public bool StatusOK { get; set; } = false;

        /// <summary>
        /// Indica si la transacción ha sido confirmada
        /// </summary>
        public bool Confirm { get; set; } = false;

        /// <summary>
        /// Indica si la transacción ha sido cancelada
        /// </summary>
        public bool Cancel { get; set; } = false;

        /// <summary>
        /// Fecha y hora de creación de la transacción
        /// </summary>
        public DateTime CreateDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Fecha y hora de confirmación de la transacción (null si no está confirmada)
        /// </summary>
        public DateTime? ConfirmationDate { get; set; }

        /// <summary>
        /// Identificador de la tarjeta del cliente asociada a la transacción
        /// </summary>
        public int PwCustomerCardId { get; set; } = 0;

        /// <summary>
        /// Nombre del módulo o sistema que generó la transacción
        /// </summary>
        [MaxLength(50)]
        public string ModuleName { get; set; }

        /// <summary>
        /// Identificador de respuesta de la transacción en el sistema PW
        /// </summary>
        public string PwResponseTransactionId { get; set; }

        /// <summary>
        /// Identificador de la transacción padre en el sistema PW
        /// </summary>
        public string ParentPwTransactionId { get; set; }

        /// <summary>
        /// Indica si la transacción fue cancelada directamente sin proceso de deferimiento
        /// </summary>
        public bool DirectCancel { get; set; } = false;

        [NotMapped]
        public string Order_Uuid { get; set; }
    }
}
