using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.MTParking.Dtos.Response.AppResponse
{
    public class RetrieveCardClientModuleResponseDto : CommonPropertyResponseDto
    {
        /// <summary>
        /// Lista de tarjetas del cliente, cada una con sus módulos asociados.
        /// </summary>
        public List<CustomerCardResponse> data { get; set; }
    }
    /// <summary>
    /// Representa una tarjeta del cliente (encabezado).
    /// Contiene la información principal de la tarjeta y los módulos relacionados.
    /// </summary>
    public class CustomerCardResponse
    {
        /// <summary>
        /// Identificador único de la tarjeta en el sistema.
        /// </summary>
        public int pwCustomerCardId { get; set; }

        /// <summary>
        /// Fecha y hora en que la tarjeta fue registrada.
        /// </summary>
        public DateTime createDate { get; set; }

        /// <summary>
        /// Marca de la tarjeta (ejemplo: VISA, MASTERCARD, AMEX).
        /// </summary>
        public string pwResponseBrand { get; set; }

        /// <summary>
        /// Banco emisor de la tarjeta.
        /// </summary>
        public string pwResponseBank { get; set; }

        /// <summary>
        /// Últimos cuatro dígitos visibles de la tarjeta.
        /// </summary>
        public string cardLastFourNumber { get; set; }

        /// <summary>
        /// Fecha de expiración de la tarjeta (ejemplo: "12/34").
        /// </summary>
        public string cardExpiration { get; set; }

        /// <summary>
        /// Tipo de tarjeta (ejemplo: Crédito, Débito).
        /// </summary>
        public string cardType { get; set; }

        /// <summary>
        /// Indica si esta tarjeta es la tarjeta predeterminada del cliente.
        /// </summary>
        public bool defaultCard { get; set; }

        /// <summary>
        /// Lista de módulos (servicios) asociados a esta tarjeta.
        /// </summary>
        public List<CustomerCardModuleResponse> modules { get; set; } = new List<CustomerCardModuleResponse>();
    }

    /// <summary>
    /// Representa la relación entre una tarjeta y un módulo (servicio) asociado.
    /// </summary>
    public class CustomerCardModuleResponse
    {
        /// <summary>
        /// Identificador del método de pago asociado a la tarjeta en el módulo.
        /// </summary>
        public int modulePaymentMethodCardId { get; set; }

        /// <summary>
        /// Nombre del módulo o servicio asociado (ejemplo: Parking, Cabify, TuLlave).
        /// </summary>
        public string moduleName { get; set; }

        /// <summary>
        /// Identificador del registro que relaciona al usuario con la tarjeta en el módulo.
        /// </summary>
        public int modulePaymentMethodUserCardId { get; set; }
    }

}
