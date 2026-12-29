using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Dtos.Request.AppRequest
{
    /// <summary>
    /// Objeto que representa la información de un pago para el sistema
    /// </summary>
    public class AccountingPaymentInvoiceRequestDto
    {
        /// <summary>
        /// Tipo de pago 
        /// </summary>
        public int PaymentConcept { get; set; } // 5 tipo de pago 

        /// <summary>
        /// Correo electrónico del usuario
        /// </summary>
        public string Email { get; set; } 

        /// <summary>
        /// Nombre completo del usuario
        /// </summary>
        public string Name { get; set; } 

        /// <summary>
        /// Importe total del pago (formato string)
        /// </summary>
        public string Amount { get; set; } 

        /// <summary>
        /// Número de identificación del usuario
        /// </summary>
        public string IdentificationNumber { get; set; } 

        /// <summary>
        /// Importe sin impuesto (comisión)
        /// </summary>
        public string Subtotal { get; set; } 

        /// <summary>
        /// Importe total = servicio + comisión
        /// </summary>
        public string Totalbase { get; set; } 

        /// <summary>
        /// Descuento aplicado (valor por defecto: 0.00)
        /// </summary>
        public string Discount { get; set; } 

        /// <summary>
        /// Sobrecargo o comisión adicional
        /// </summary>
        public string Commission { get; set; } 

        /// <summary>
        /// Fecha y hora del pago (formato: yyyy/MM/dd HH:mm:ss)
        /// </summary>
        public string PaymentDate { get; set; } 

        /// <summary>
        /// Número de teléfono del usuario
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// Método de pago 
        /// </summary>
        public int PaymentMethod { get; set; } // 7

        /// <summary>
        /// Tipo de identificación (valor 13 = CC - Cédula de Ciudadanía)
        /// </summary>
        public int IdentificationType { get; set; } 

        /// <summary>
        /// Fecha de solicitud de facturacion
        /// </summary>
        public string ExpirationDate { get; set; }

        /// <summary>
        /// Dirección del usuario (valor por defecto: "desconocida")
        /// </summary>
        public string Address { get; set; } 

        /// <summary>
        /// ID único del usuario en el sistema Usermaasapp (PK_id)
        /// </summary>
        public int UserId { get; set; } 

        /// <summary>
        /// Referencia única de la transacción 
        /// </summary>
        public string Reference { get; set; }

        /// <summary>
        /// Referencia al micro servicio de Parking
        /// </summary>
        public int InvoiceType { get; set; }

    }
}
