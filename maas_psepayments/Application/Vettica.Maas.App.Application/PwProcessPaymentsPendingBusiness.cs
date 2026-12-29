using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Vettica.Maas.App.PsePayments.Core.Constants;
using Vettica.Maas.App.PsePayments.Core.DTOs.Response;
using Vettica.Maas.App.PsePayments.Core.Entities;
using Vettica.Maas.App.PsePayments.Core.Interfaces;
using Vettica.Maas.App.PsePayments.Core.Interfaces.PWService;
using Vettica.Maas.App.PsePayments.Core.POCO;

namespace Vettica.Maas.App.Application;

public class PwProcessPaymentsPendingBusiness : IPWProcessPaymentsPendingBusiness
{
    private readonly IAplicationRepositoryData _aplicationRepositoryData;
    private readonly ILogger _logger;
    private readonly ICardTransactionBusiness _cardTransactionBusiness;
    private readonly IPWHttpService _pWHttpService;
    private readonly PWEndPointUrlSettings _pWEndPointUrlSettings;


    public PwProcessPaymentsPendingBusiness(ILogger<PWProcessPaymentsBusiness> logger,
        IAplicationRepositoryData aplicationRepositoryData,
        ICardTransactionBusiness cardTransactionBusiness,
        IPWHttpService pWHttpService,
        PWEndPointUrlSettings pWEndPointUrlSettings)
    {
        _logger = logger;
        _aplicationRepositoryData = aplicationRepositoryData;
        _cardTransactionBusiness = cardTransactionBusiness;
        _pWHttpService = pWHttpService;
        _pWEndPointUrlSettings = pWEndPointUrlSettings;
    }

    public async Task ProcessPendingPaymentsAsync()
    {
        //obtener pagos pendientes
        var listPendingPayments = await _aplicationRepositoryData.GetPendingPaymentsAsync();

        Console.WriteLine($"Numero de Pagos Pendientes: {listPendingPayments.Count}");

        foreach (var payment in listPendingPayments)
        {
            try
            {
                Console.WriteLine($"Procesando el pago en la contigencia: {payment.ExternalOrder}");

                var url = _pWEndPointUrlSettings.GetStatusTransactionPSE + $"?external_order={payment.ExternalOrder}";
                // 1. Obtener la respuesta HTTP
                var statusPaymentResponselist = await _pWHttpService
                    .GetHttpRequestApi<TransactionStatusPseResponseListDto>(url);

                // 2. Verificar si la petición fue exitosa
                if (statusPaymentResponselist.statusRequest && !string.IsNullOrEmpty(statusPaymentResponselist.objJson))
                {
                    // 3. Deserializar el JSON que viene en objJson
                    statusPaymentResponselist.TransactionStatusPseResponseDtos = JsonConvert
                        .DeserializeObject<List<TransactionStatusPseResponseDto>>(statusPaymentResponselist.objJson);
                }

                var statusPaymentResponse = statusPaymentResponselist.TransactionStatusPseResponseDtos[0];

                Console.WriteLine($"Consulto el estado de la transacion, ESTADO: {statusPaymentResponse.IdStatus.Nombre}");

                var paymentStatus = await _aplicationRepositoryData.GetPaymentStatusByCode(statusPaymentResponse.IdStatus.Id);

                var payload = JsonConvert.DeserializeObject<QueuePayloadDto>(statusPaymentResponse.JsonResponse);

                //actulizar el registro en la db
                payment.PaymentStatusId = paymentStatus.Id; // EXITOSO
                payment.ProcessDate = DateTime.Now;
                payment.UpdateDate = DateTime.Now;

                // intentar la conversion de forma segura
                if (int.TryParse(payload.CODE, out int codeResult))
                {
                    payment.CusCode = codeResult;
                }
                else
                {
                    string trazabilidad = payload.DATA?.trazabilityCode ?? "N/A";
                    string valorRecibido = payload.CODE ?? "NULL";

                    _logger.LogError($"⚠️ Error de validacion: Se esperaba un CODE numerico pero se recibio '{valorRecibido}'. " +
                                     $"TrazabilityCode: {trazabilidad}. Item ID: {payment.Id}");
                }

                //se actualiza el estado del pago en regitro en tabla payment 
                await _aplicationRepositoryData.UpdateAsync(payment);

                // verificar que la transacion tenga un estado de exitoza
                if (statusPaymentResponse.IdStatus.Id == 34)
                {
                    Console.WriteLine($"Pago exitoso creando recarga digital");
                    var purchase = await _aplicationRepositoryData.GetFirstOrDefaultAsync<Purchase>(p => p.ExternalOrder == payment.ExternalOrder);

                    //se crea modelo para hacer peticion a MS de Card
                    var modelReqeustCashin = PWProcessPaymentsBusiness.SetCashinCard(payment, purchase);

                    //se hace peticion a MS Card para crear recarga digital
                    var rechargeResponse = await _cardTransactionBusiness.CashinCardAsync(modelReqeustCashin);

                    Console.WriteLine($"Se creo la recarga: {rechargeResponse.TransationId}");

                }

                Console.WriteLine("Fin de Pago Pendiente, exitosamente");
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, $"❌ Error al deserializar PayloadJson para item {payment.Id}: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Error inesperado al procesar item {payment.Id}: {ex.Message}");
            }

        }
    }
}
