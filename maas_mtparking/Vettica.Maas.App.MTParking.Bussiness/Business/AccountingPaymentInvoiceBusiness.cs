using AutoMapper;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Common.Application;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;
using Vettica.Maas.App.MTParking.Infrastructure.Services;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class AccountingPaymentInvoiceBusiness : IAccountingPaymentInvoiceBusiness
    {
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IMaasHttpRequestService _maasHttpRequestService;
        private readonly OrchestratorEndPointUrlSettings _orchestratorEndPointUrlSettings;
        private readonly IOptions<MTBusinessVariablesSettings> _mtBusinessVariablesSettings;

   
        public AccountingPaymentInvoiceBusiness(IAplicationRepository aplicationRepository,
                                                IMaasHttpRequestService maasHttpRequestService, 
                                                OrchestratorEndPointUrlSettings orchestratorEndPointUrlSettings,
                                                IOptions<MTBusinessVariablesSettings> mtBusinessVariablesSettings)
        {
            this._aplicationRepository = aplicationRepository;
            this._maasHttpRequestService = maasHttpRequestService;
            this._mtBusinessVariablesSettings = mtBusinessVariablesSettings;
            this._orchestratorEndPointUrlSettings = orchestratorEndPointUrlSettings;
        }

        public async Task<CommonPropertyResponseDto> AccountingPaymentInvoiceRequestDtoAsync(string cognitoUserId, string sessionId, string transactionId)
        {
            var userMaasApp = await this.RetrieveUserMaasAppInfo(cognitoUserId);
            if (userMaasApp == null)
                return SetResponse(404, false, "UserMaasApp not found");
            
            var endedSession = await RetrieveMTParkingEndedSessionInfo(sessionId);
            if(endedSession == null)
                return SetResponse(404, false, "MTParkingEndedSession not found");

            var mtParkingCustomer = await this.RetrieveMTParkingCustomerInfo(cognitoUserId);
            if (mtParkingCustomer == null)
                return SetResponse(404, false, "MTParkingCustomer not found");

            var modelRequest = RetrieveAccountingPaymentInvoiceRequest(userMaasApp,mtParkingCustomer,endedSession,transactionId);
            var url = this._orchestratorEndPointUrlSettings.UrlBase + this._orchestratorEndPointUrlSettings.PaymentInvoice;
            var json_content = JsonConvert.SerializeObject(modelRequest);

            var response = await this._maasHttpRequestService.PostCommonAsync<CommonPropertyResponseDto,CommonPropertyResponseDto>(url, json_content);
            var mtAccountingPaymentInvoice = MTAccountingPaymentInvoice(modelRequest, cognitoUserId,sessionId, response.httpCode,response.moreInformation);

            await this._aplicationRepository.InsertAsync(mtAccountingPaymentInvoice);

            return response;
        }

        private CommonPropertyResponseDto SetResponse(int httpCode,
                                                      bool statusRequest,
                                                      string moreInformation = "")
        {
            return new CommonPropertyResponseDto()
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                moreInformation = moreInformation,
            };
        }


        private  AccountingPaymentInvoiceRequestDto RetrieveAccountingPaymentInvoiceRequest(UserMaasApp userMaasApp , 
                                                                                           MTParkingCustomer mtParkingCustomer,
                                                                                           MTParkingEndedSession endedSession,
                                                                                           string transactionId)
        {
            var valorTotalServicio = endedSession.AmountDue - endedSession.AmountPaid;
            var valorComision = CalcularComision(valorTotalServicio);
            var valorServicio = valorTotalServicio - valorComision;

            var request = new AccountingPaymentInvoiceRequestDto
            {
                UserId = (int)userMaasApp.PkUserId,
                PaymentConcept = 5,//Tipo de pago
                Name = userMaasApp.FirstName + " " + userMaasApp.FirstLastName,
                Email = userMaasApp.Email != null ? userMaasApp.Email : mtParkingCustomer.Email,
                Phone = userMaasApp.PhoneNumber != null ? userMaasApp.PhoneNumber : mtParkingCustomer.PhoneNumber,
                Address = userMaasApp.Address != null ? userMaasApp.Address : "Desconocida" ,
                IdentificationNumber = userMaasApp.Identification != null ? userMaasApp.Identification : mtParkingCustomer.IdentificationNumber,
                IdentificationType = 13, // CC
                PaymentMethod = 7, // CREDIT_CARD
                Amount = "0",
                Subtotal = valorComision.ToString("F2", CultureInfo.InvariantCulture),
                Totalbase = valorTotalServicio.ToString("F2", CultureInfo.InvariantCulture),
                Commission = valorComision.ToString("F2", CultureInfo.InvariantCulture),
                Discount = "0",
                ExpirationDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
                PaymentDate= endedSession.PaymentDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                Reference = transactionId,
                InvoiceType = 4 // 4 = Parking
            };

            return request;
        }

        private MTAccountingPaymentInvoice MTAccountingPaymentInvoice(AccountingPaymentInvoiceRequestDto model, 
                                                                      string cognitoUserId,
                                                                      string sessionId,
                                                                      int httpcode,
                                                                      string moreInformation)
        {
            return  new MTAccountingPaymentInvoice
            {
                UserId = model.UserId,
                CognitoUserId= cognitoUserId,
                SessionId = sessionId,
                PaymentConcept = model.PaymentConcept,
                Amount = decimal.Parse(model.Amount, CultureInfo.InvariantCulture),
                SubTotal = decimal.Parse(model.Subtotal, CultureInfo.InvariantCulture),
                Totalbase = decimal.Parse(model.Totalbase, CultureInfo.InvariantCulture),
                Discount = decimal.Parse(model.Discount, CultureInfo.InvariantCulture),
                Commission = decimal.Parse(model.Commission, CultureInfo.InvariantCulture),
                PaymentDate = Convert.ToDateTime(model.PaymentDate),
                PaymentMethod = model.PaymentMethod,
                Reference = model.Reference,
                ExpirationDate = Convert.ToDateTime(model.ExpirationDate),
                CreateDate = DateTime.Now,
                HttpCodeResponse = httpcode,
                HttpMessageResponse = httpcode >= 400 ? moreInformation : "OK",
                PayloadRequest = JsonConvert.SerializeObject(model),
            };
        }


        private async Task<UserMaasApp> RetrieveUserMaasAppInfo(string cognitoUserId)
        {
            var guidCognitoUserId = Guid.Parse(cognitoUserId);
            Expression<Func<UserMaasApp, bool>> um = e => e.CognitoUserId == guidCognitoUserId;
            return await this._aplicationRepository.GetLastFirstOrDefaultAsync(um);
        }

        private async Task<MTParkingCustomer> RetrieveMTParkingCustomerInfo(string cognitoUserId)
        {
            Expression<Func<MTParkingCustomer, bool>> um = e => e.CognitoUserId == cognitoUserId;
            return await this._aplicationRepository.GetLastFirstOrDefaultAsync(um);
        }

        private async Task<MTParkingEndedSession> RetrieveMTParkingEndedSessionInfo(string sessionId)
        {
            Expression<Func<MTParkingEndedSession, bool>> um = e => e.SessionId == sessionId ;
            return await this._aplicationRepository.GetFirstOrDefaultAsync(um);
        }

        private decimal CalcularComision(decimal valorTotalServicio)
        {
            return Utilities.CalcularComisionDesdeTotal(valorTotalServicio,
                                                        this._mtBusinessVariablesSettings.Value.IntermediateAmount,
                                                        this._mtBusinessVariablesSettings.Value.MaxCommission,
                                                        this._mtBusinessVariablesSettings.Value.MinCommission,
                                                        this._mtBusinessVariablesSettings.Value.IvaPorcent,
                                                        this._mtBusinessVariablesSettings.Value.PorcentFactorCommission,
                                                        this._mtBusinessVariablesSettings.Value.PorcentOnDemandPayment);
        }
    }
}
