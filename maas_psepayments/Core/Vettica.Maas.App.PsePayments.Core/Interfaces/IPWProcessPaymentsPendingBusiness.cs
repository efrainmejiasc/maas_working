namespace Vettica.Maas.App.PsePayments.Core.Interfaces;

public interface IPWProcessPaymentsPendingBusiness
{
    // Contigencia para procesar los pagos que tienen estado pendiente y hallan pasado mas de 20 min desde su creacion
    Task ProcessPendingPaymentsAsync();
}