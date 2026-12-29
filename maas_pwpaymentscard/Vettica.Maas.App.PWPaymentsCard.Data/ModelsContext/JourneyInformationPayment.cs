using System;
using System.Collections.Generic;

namespace Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;

public partial class JourneyInformationPayment
{
    public long JourneyInformationPaymentId { get; set; }

    public DateTime CreateDate { get; set; }

    public decimal AmountCollected { get; set; }

    public string Status { get; set; }

    public string MaasAppId { get; set; }

    public long JourneyInformationUserId { get; set; }

    public string CardType { get; set; }

    public string CardLastFourNumber { get; set; }

    public string CardBrand { get; set; }
}
