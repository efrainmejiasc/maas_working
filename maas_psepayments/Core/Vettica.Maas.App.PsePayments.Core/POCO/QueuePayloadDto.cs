using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettica.Maas.App.PsePayments.Core.POCO
{
    public class QueuePayloadDto
    {
        public string MESSAGE { get; set; } = null!;
        public bool STATUS { get; set; }
        public string ID { get; set; } = null!;
        public string CODE { get; set; } = null!;
        public decimal PRICE { get; set; }
        public QueuePayloadDataDto DATA { get; set; } = null!;
    }

    public class QueuePayloadDataDto
    {
        public string returnCode { get; set; } = null!;
        public string? errorDetails { get; set; }
        public string trazabilityCode { get; set; } = null!;
        public string ticketId { get; set; } = null!;
        public string entityCode { get; set; } = null!;
        public string financialInstitutionCode { get; set; } = null!;
        public string serviceCode { get; set; } = null!;
        public string transactionValue { get; set; } = null!;
        public string vatValue { get; set; } = null!;
        public DateTime soliciteDate { get; set; }
        public DateTime bankProcessDate { get; set; }
        public string transactionCycle { get; set; } = null!;
        public string transactionState { get; set; } = null!;
        public string authorizationID { get; set; } = null!;
        public string serviceNIT { get; set; } = null!;
        public string serviceName { get; set; } = null!;
        public string userType { get; set; } = null!;
        public string paymentDescription { get; set; } = null!;
        public string referenceNumber1 { get; set; } = null!;
        public string referenceNumber2 { get; set; } = null!;
        public string referenceNumber3 { get; set; } = null!;
        public string paymentOrigin { get; set; } = null!;
        public string paymentMode { get; set; } = null!;
        public string identificationType { get; set; } = null!;
        public string identificationNumber { get; set; } = null!;
        public string fullName { get; set; } = null!;
        public string cellphoneNumber { get; set; } = null!;
        public string address { get; set; } = null!;
        public string email { get; set; } = null!;
    }
}
