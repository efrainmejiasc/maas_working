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
using Vettica.Maas.App.PsePayments.Core.Utilities;

namespace Vettica.Maas.App.Application
{
    public class PWCreatePurchasePseBusiness : IPWCreatePurchasePseBusiness
    {
        private readonly PWEndPointUrlSettings _pWEndPointUrlSettings;
        private readonly IPWHttpService _pWHttpService;
        private readonly ILogger<PWListBankBusiness> _logger;
        private readonly IAplicationRepositoryData _aplicationRepositoryData;
        private readonly IAplicationRepositoryDataMaas _aplicationRepositoryDataMaas;
        private static int _contador = 0;
        public PWCreatePurchasePseBusiness(PWEndPointUrlSettings pWEndPointUrlSettings,
                                                  IPWHttpService pWHttpService,
                                     ILogger<PWListBankBusiness> logger,
                                       IAplicationRepositoryData aplicationRepositoryData,
                                   IAplicationRepositoryDataMaas aplicationRepositoryDataMaas)
        {
            _pWEndPointUrlSettings = pWEndPointUrlSettings;
            _pWHttpService = pWHttpService;
            _logger = logger;
            _aplicationRepositoryData = aplicationRepositoryData;
            _aplicationRepositoryDataMaas = aplicationRepositoryDataMaas;
        }


        public async Task<CreatePurchasePseResponseDto> CreatePurchasePseAsync(CreatePurchasePseRequestDto model)
        {
            var transactionIdentifier = GenerateTransactionIdentifier(model.CardNumber);

            UserMaasApp? userUma = null;
            // si hay congnito id parsearlo
            if (model.CognitoUserId != null)
            {
                Guid cognitoGuid = Guid.Parse(model.CognitoUserId);
                Expression<Func<UserMaasApp, bool>> ex = e => e.CognitoUserId == cognitoGuid;

                userUma = await _aplicationRepositoryDataMaas.GetFirstOrDefaultAsync(ex);
                if (userUma == null)
                {
                    return new CreatePurchasePseResponseDto
                    {
                        Payment_id = null,
                        CreateDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
                        httpCode = 404,
                        statusRequest = false,
                        httpMessage = "Usuario no encontrado"
                    };
                }
            }


            try
            {
                var newPurchase = SetPurchaseDB(model, userUma, transactionIdentifier);
                await _aplicationRepositoryData.InsertAsync(newPurchase);

                return new CreatePurchasePseResponseDto
                {
                    Purchase_id = newPurchase.Id.ToString(),
                    Payment_id = transactionIdentifier,
                    CreateDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
                    httpCode = 200,
                    statusRequest = true,
                    httpMessage = "Compra creada exitosamente"
                };
            }
            catch (Exception esx)
            {
                _logger.LogError(esx, "Error al insertar Purchase en la DB. UserId: {UserId}, TransactionId: {TxId}", userUma?.PK_UserId, transactionIdentifier);

                return new CreatePurchasePseResponseDto
                {
                    Purchase_id = null,
                    Payment_id = null,
                    CreateDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
                    httpCode = 422,
                    statusRequest = false,
                    httpMessage = "Error interno al crear la compra"
                };
            }
        }





        private Purchase SetPurchaseDB(CreatePurchasePseRequestDto model, UserMaasApp? user, string externalOrder)
        {
            var purchase = new Purchase()
            {
                CardNumber = model.CardNumber,
                UserId = user?.PK_UserId,
                CognitoUserId = model.CognitoUserId != null ? Guid.Parse(model.CognitoUserId) : null,
                Names = model.Names,
                LastNames = model.LastNames,
                IdentificationTypeId = model.IdentificationTypeId,
                Phone = model.Phone,
                Email = model.Email,
                Address = model.Address,
                RechargeAmount = model.RechargeAmount,
                ExternalOrder = externalOrder,
                IvaAmount = model.IvaAmount,
                CostAmount = model.CostAmount,
                CustomerIp = model.CustomerIp,
                IdentificationNumber = model.IdentificationNumber,
                ClientId = model.ClientId,
                CreateDate = DateTime.Now,
            };
            return purchase;
        }

        private static string GenerateTransactionIdentifier(string cardNumber)
        {
            // 1. Tiempo: 6 dígitos (HHmmss)
            string tiempo = DateTime.UtcNow.ToString("HHmmss");

            // 2. Correlativo: Usamos módulo 10,000,000 para asegurar que 
            // nunca exceda los 7 dígitos (va de 0 a 9,999,999)
            int correlativo = Math.Abs(Interlocked.Increment(ref _contador) % 10000000);

            // 3. Construcción del segmento de 30 dígitos:
            // tarejeta(16) + tiempo (6) + origen (1) + correlativo (7 con ceros a la izquierda)
            var transactionIdentifier = cardNumber + tiempo + Variable.ORIGENMS_IDPAGO + correlativo.ToString("D7");
            return transactionIdentifier;
        }
    }
}