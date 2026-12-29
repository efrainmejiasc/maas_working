using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PsePayments.Core.DTOs.Request;
using Vettica.Maas.App.PsePayments.Core.DTOs.Response;
using Vettica.Maas.App.PsePayments.Core.Entities;
using Vettica.Maas.App.PsePayments.Core.Interfaces;

namespace Vettica.Maas.App.Application
{
    public class PWGetPaymentStatusBusiness : IPWGetPaymentStatusBusiness
    {
        private readonly IAplicationRepositoryDataMaas _aplicationRepositoryDataMaas;
        private readonly IAplicationRepositoryData _aplicationRepositoryData;
        private readonly ICardTransactionBusiness _cardTransactionBusiness;
        private readonly ILogger<PWGetPaymentStatusBusiness> _logger;
        public PWGetPaymentStatusBusiness(ILogger<PWGetPaymentStatusBusiness> logger,
                                                IAplicationRepositoryDataMaas aplicationRepositoryDataMaas,
                                                    IAplicationRepositoryData aplicationRepositoryData,
                                                     ICardTransactionBusiness cardTransactionBusiness)
        {
            _logger = logger;
            _aplicationRepositoryDataMaas = aplicationRepositoryDataMaas;
            _aplicationRepositoryData = aplicationRepositoryData;
            _cardTransactionBusiness = cardTransactionBusiness;
        }

        public async Task<GetPaymentStatusResponseDto> GetPaymentStatusAsync(string paymentId)
        {
            var response = new GetPaymentStatusResponseDto();

            var purchase = await _aplicationRepositoryData.GetFirstOrDefaultAsync<Purchase>(p => p.ExternalOrder == paymentId);
            var payment = await _aplicationRepositoryData.GetFirstOrDefaultAsync<Payment>(p => p.ExternalOrder == paymentId);

            switch (payment.PaymentStatusId)
            {
                case 2:
                    //exitoso
                    response = BuildResponse(payment, purchase, "EXITOSO");
                    break;

                case 3:
                    response = BuildResponse(payment, purchase, "PENDIENTE");
                    break;

                case 4:
                    response = BuildResponse(payment, purchase, "FALLIDO");
                    break;

                default:

                    break;

            }
            return response;
        }

        private GetPaymentStatusResponseDto BuildResponse(Payment payment, Purchase purchase, string status)
        {
            return new GetPaymentStatusResponseDto
            {
                Status = new StatusDto
                {
                    Display = status,
                    Id = payment.PaymentStatusId,
                },
                CardNumber = purchase.CardNumber,
                CustomerPhone = purchase.Phone,
                PaymentType = "PSE",
                RechargedAmount = purchase.RechargeAmount,
                CostAmount = purchase.CostAmount,
                TotalAmount = payment.TotalAmount,
                CreatedDate = purchase.CreateDate,
                BankName = payment.BankName,
                httpCode = 200,
                moreInformation = "Estado de pago consultado",
                statusRequest = true,
                httpMessage = "Estado de pago consultado",


            };
        }
    }
}
