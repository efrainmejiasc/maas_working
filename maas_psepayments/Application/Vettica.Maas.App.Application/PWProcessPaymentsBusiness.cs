using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PsePayments.Core.Constants;
using Vettica.Maas.App.PsePayments.Core.DTOs.Request;
using Vettica.Maas.App.PsePayments.Core.DTOs.Response;
using Vettica.Maas.App.PsePayments.Core.Entities;
using Vettica.Maas.App.PsePayments.Core.Interfaces;
using Vettica.Maas.App.PsePayments.Core.POCO;

namespace Vettica.Maas.App.Application
{
    public class PWProcessPaymentsBusiness : IPWProcessPaymentsBusiness
    {
        private readonly IAplicationRepositoryData _aplicationRepositoryData;
        private readonly ILogger<PWProcessPaymentsBusiness> _logger;
        private readonly ICardTransactionBusiness _cardTransactionBusiness;
        public PWProcessPaymentsBusiness(ILogger<PWProcessPaymentsBusiness> logger,
                                                  IAplicationRepositoryData aplicationRepositoryData,
                                                   ICardTransactionBusiness cardTransactionBusiness)
        {
            _logger = logger;
            _aplicationRepositoryData = aplicationRepositoryData;
            _cardTransactionBusiness = cardTransactionBusiness;
        }

        public async Task<ProcessPaymentsResponseDto> ProcessPaymentsAsync()
        {

            using var transaction = await _aplicationRepositoryData.BeginTransactionAsync();

            try
            {
                // traemos los registros con bloqueo (nadie mas puede leer estos registros)
                var ListPayments = await _aplicationRepositoryData.GetTop10OldestWithLockAsync();

                Console.WriteLine($"Numero de pagos a procesar: {ListPayments.Count}");

                if (ListPayments == null || !ListPayments.Any())
                {
                    // si no hay nada, hacemos commit (aunque no hicimos nada) y retornamos
                    await transaction.CommitAsync();

                    _logger.LogInformation("No se encontraron registros pendientes...");
                    return new ProcessPaymentsResponseDto
                    {
                        httpCode = 200,
                        httpMessage = "No hay pagos pendientes por procesar"
                    };
                }


                foreach (var item in ListPayments)
                {
                    try
                    {
                        switch (item.IdStatus)
                        {
                            case 34:
                                var registroE = await _aplicationRepositoryData.GetFirstOrDefaultAsync<Payment>(q => q.ExternalOrder == item.ExternalOrder);
                                var purchase = await _aplicationRepositoryData.GetFirstOrDefaultAsync<Purchase>(p => p.ExternalOrder == item.ExternalOrder);

                                if (registroE != null && !string.IsNullOrWhiteSpace(item.PayloadJson) && registroE.PaymentStatusId == 3)
                                {
                                    var payload = JsonConvert.DeserializeObject<QueuePayloadDto>(item.PayloadJson);

                                    registroE.PaymentStatusId = 2; // EXITOSO
                                    registroE.ProcessDate = DateTime.Now;
                                    registroE.UpdateDate = DateTime.Now;
                                    registroE.CusCode = long.Parse(payload.DATA.trazabilityCode);

                                    //se actualiza el estado del pago en regitro en tabla payment 
                                    await _aplicationRepositoryData.UpdateAsync(registroE);

                                    //se crea modelo para hacer peticion a MS de Card
                                    var modelReqeustCashin = SetCashinCard(registroE, purchase);

                                    //se hace peticion a MS Card para crear recarga digital
                                    var recharResponse = await _cardTransactionBusiness.CashinCardAsync(modelReqeustCashin);
                                    if (recharResponse.codeResponseHttp >= 500 && recharResponse.codeResponseHttp <= 599)
                                    {
                                        // LA TRANSACCCION QUEDA PENDIENTE
                                        await this.UpdateStatusRechargeAsyn(new UpdateStatusRechargeRequestDto { idRecharge = purchase.ExternalOrder, status = "PENDIENTE" });
                                    }
                                }
                                else
                                {
                                    Console.WriteLine($"No se encontró registro con ExternalOrder '{item.ExternalOrder}'.");
                                }
                                break;

                            case 35:
                                Console.WriteLine($"WARNING: Estado llego pendiente, no es necesario modificar registro!!");
                                break;
                            case 36:
                                var registroR = await _aplicationRepositoryData
                                            .GetFirstOrDefaultAsync<Payment>(q => q.ExternalOrder == item.ExternalOrder);

                                if (registroR != null && !string.IsNullOrWhiteSpace(item.PayloadJson))
                                {
                                    var payload = JsonConvert.DeserializeObject<QueuePayloadDto>(item.PayloadJson);

                                    registroR.PaymentStatusId = 4; // FALLIDO
                                    registroR.ProcessDate = DateTime.Now;
                                    registroR.UpdateDate = DateTime.Now;
                                    registroR.CusCode = long.Parse(payload.DATA.serviceCode);

                                    await _aplicationRepositoryData.UpdateAsync(registroR);
                                }
                                else
                                {
                                    Console.WriteLine($"No se encontró registro con ExternalOrder '{item.ExternalOrder}'.");
                                }
                                break;

                            default:
                                Console.WriteLine($"Código no reconocido: {item.IdStatus}");
                                break;
                        }

                        // borramos el item de la cola
                        // estamos en transaccion, el borrado no es real para otros 
                        // hasta que se haga el Commit final, pero el bloqueo los protege
                        await _aplicationRepositoryData.DeleteAsync(item);
                    }
                    catch (JsonException ex)
                    {
                        _logger.LogError(ex, $"❌ Error al deserializar PayloadJson para item con {item.ExternalOrder} y {item.Id}: {ex.Message}");
                    }
                    catch (FormatException ex)
                    {
                        _logger.LogError(ex, $"❌ Error al convertir datos numéricos para item con {item.ExternalOrder} y {item.Id}: {ex.Message}");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"❌ Error inesperado al procesar item con {item.ExternalOrder} y {item.Id}: {ex.Message}");
                    }
                }

                // se aplican todos los cambios (Updates de pagos y Deletes de cola) y se liberan los bloqueos.
                await transaction.CommitAsync();

                return new ProcessPaymentsResponseDto
                {
                    httpCode = 200,
                    httpMessage = "Pagos procesados",
                };
            }
            catch (Exception ex)
            {
                // si hay un error  
                _logger.LogError(ex, "Error critico en el proceso de pagos por lotes");
                await transaction.CommitAsync();

                return new ProcessPaymentsResponseDto
                {
                    httpCode = 500,
                    httpMessage = $"Error interno del servidor: {ex.Message}"
                };
            }
        }

        public static CashinCardRequestDto SetCashinCard(Payment payment, Purchase purchase)
        {
            var reponse = new CashinCardRequestDto
            {
                card = purchase.CardNumber,
                rechargeValue = purchase.RechargeAmount,
                costRechargeValue = purchase.CostAmount,
                clientEmail = purchase.Email,
                clientId = purchase.IdentificationNumber,
                clientName = purchase.Names.Split(" ")[0],
                clientLastName = purchase.LastNames.Split(" ")[0],
                clientPhone = purchase.Phone,
                verificationCode = purchase.ExternalOrder.Substring(purchase.ExternalOrder.Length - 14),
                forma_pago_code = 9990,
                fromEntity = "PSEPAY",
                CognitoUserId = payment.CognitoUserId.ToString()
            };
            return reponse;
        }

        private async Task<CommonPropertyResponseDto> UpdateStatusRechargeAsyn(UpdateStatusRechargeRequestDto model)
        {
            var urlRequest = Variable.URL_UPDATESTATUSRECHARGE;
            var json_content = JsonConvert.SerializeObject(model);
            var response = await this._cardTransactionBusiness.Post<CommonPropertyResponseDto>(urlRequest, json_content);

            return response;
        }
    }
}