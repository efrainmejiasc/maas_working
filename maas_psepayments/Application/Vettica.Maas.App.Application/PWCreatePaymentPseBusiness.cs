using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PsePayments.Core.Constants;
using Vettica.Maas.App.PsePayments.Core.DTOs.Request;
using Vettica.Maas.App.PsePayments.Core.DTOs.Response;
using Vettica.Maas.App.PsePayments.Core.Entities;
using Vettica.Maas.App.PsePayments.Core.Interfaces;
using Vettica.Maas.App.PsePayments.Core.Interfaces.PWService;
using Vettica.Maas.App.PsePayments.Core.POCO;

namespace Vettica.Maas.App.Application
{
    public class PWCreatePaymentPseBusiness : IPWCreatePaymentPseBusiness
    {
        private readonly PWEndPointUrlSettings _pWEndPointUrlSettings;
        private readonly PWAuthSettings _pWAuthSettings;
        private readonly IPWHttpService _pWHttpService;
        private readonly ILogger<PWCreatePaymentPseBusiness> _logger;
        private readonly IAplicationRepositoryData _aplicationRepositoryData;
        public PWCreatePaymentPseBusiness(PWEndPointUrlSettings pWEndPointUrlSettings,
                                                 IPWHttpService pWHttpService,
                                    ILogger<PWCreatePaymentPseBusiness> logger,
                                      IAplicationRepositoryData aplicationRepositoryData,
                                                 PWAuthSettings pWAuthSettings)
        {
            _pWEndPointUrlSettings = pWEndPointUrlSettings;
            _pWHttpService = pWHttpService;
            _logger = logger;
            _aplicationRepositoryData = aplicationRepositoryData;
            _pWAuthSettings = pWAuthSettings;
        }


        public async Task<CreatePaymentPseResponseDto> CreatePaymentPseAsync(CreatePaymentPseRequestDto model)
        {
            Expression<Func<Purchase, bool>> ex = e => e.ExternalOrder == model.Payment_id;
            var purchase = await this._aplicationRepositoryData.GetPurchaseWithRelationsAsync(ex);
            if (purchase == null)
                return new CreatePaymentPseResponseDto()
                {
                    httpCode = 404,
                    moreInformation = $"No se encontró la compra con ExternalOrder = {model.Payment_id}"
                };

            var modelRequest = MapPaymentPost(model, purchase);
            var content = JsonConvert.SerializeObject(modelRequest);

            var objCreatePayment = await this._pWHttpService.PostHttpRequestApi<CreateTransactionService,
                                                                                CreatePaymentPseResponseDto>
                                                                                (this._pWEndPointUrlSettings.CreateTransactionPSE,
                                                                                content);

            if (objCreatePayment.httpCode >= 200 && objCreatePayment.httpCode <= 299)
            {
                if (!string.IsNullOrEmpty(objCreatePayment.objJson))
                {
                    objCreatePayment.data = JsonConvert.DeserializeObject<ResponsePayment>(objCreatePayment.objJson);
                    var newPayment = SetPaymentDB(model, purchase, objCreatePayment.data.ID);
                    await this._aplicationRepositoryData.InsertAsync(newPayment);
                }
            }
            return objCreatePayment;

        }

        private CreateTransactionService MapPaymentPost(CreatePaymentPseRequestDto model, Purchase purchase)
        {
            var destination = new CreateTransactionService
            {
                amount = purchase.RechargeAmount + purchase.CostAmount,
                PersonType = "0",
                identification_type = purchase.IdentificationTypeId,
                Documento = purchase.IdentificationNumber,
                Correo = purchase.Email,
                Nombres = purchase.Names,
                Apellidos = purchase.LastNames,
                Celular = long.Parse(purchase.Phone),
                Direccion = purchase.Address,
                external_order = purchase.ExternalOrder,
                CodigoBanco = model.AchBankCode,
                NombreBanco = model.BankName,
                entityurl = $"{purchase.Client.Host}?pid={purchase.ExternalOrder}", //agregarle el payment id a la ruta, para identificar el pago
                terminal_id = _pWAuthSettings.TerminalId,
                form_id = _pWAuthSettings.FormId,
                ip = purchase.CustomerIp,
            };
            return destination;
        }

        private Payment SetPaymentDB(CreatePaymentPseRequestDto model, Purchase purchase, string transactionIdResponse)
        {
            var payment = new Payment()
            {
                PaymentStatusId = 3,
                TotalAmount = purchase.CostAmount + purchase.RechargeAmount,
                BankName = model.BankName,
                BankCode = model.AchBankCode,
                TerminalId = _pWAuthSettings.TerminalId,
                FormId = _pWAuthSettings.FormId,
                CustomerIp = purchase.CustomerIp,
                ClientId = purchase.ClientId,
                UserId = purchase.UserId,
                CognitoUserId = purchase.CognitoUserId,
                PersonType = "0",
                IdentificationTypeId = purchase.IdentificationTypeId,
                ExternalOrder = purchase.ExternalOrder,
                TransactionId = int.Parse(transactionIdResponse),
                PurchaseId = purchase.Id,
                CreateDate = DateTime.Now
            };
            return payment;
        }
    }
}
