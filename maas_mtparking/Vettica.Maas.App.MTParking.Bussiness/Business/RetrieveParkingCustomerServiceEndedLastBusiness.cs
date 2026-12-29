using AutoMapper;
using Microsoft.Extensions.Options;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Common.Application;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;
using static Vettica.Maas.App.MTParking.Common.Application.EnumCommon;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class RetrieveParkingCustomerServiceEndedLastBusiness : IRetrieveParkingCustomerServiceEndedLastBusiness
    {
        private readonly IMapper _mapper;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IParkingSessionCustomerRepository _parkingSessionCustomerRepository;
        private readonly IAppCryptographySecurityBussiness _appCryptographySecurityBussiness;
        IOptions<MTBusinessVariablesSettings> _mtBusinessVariablesSettings;


        public RetrieveParkingCustomerServiceEndedLastBusiness(IMapper mapper,
                                                               IAplicationRepository aplicationRepository,
                                                               IOptions<MTBusinessVariablesSettings> mtBusinessVariablesSettings,
                                                               IParkingSessionCustomerRepository parkingSessionCustomerRepository,
                                                               IAppCryptographySecurityBussiness appCryptographySecurityBussiness)
        {
            this._mapper = mapper;
            this._aplicationRepository = aplicationRepository;
            this._mtBusinessVariablesSettings = mtBusinessVariablesSettings;
            this._parkingSessionCustomerRepository = parkingSessionCustomerRepository;
            this._appCryptographySecurityBussiness = appCryptographySecurityBussiness;
        }

        public async Task<RetrieveParkingCustomerServiceEndedLastAppResponseDto> RetrieveParkingCustomerServiceEndedLastBusinessAsync(string cognitoUserId)
        {

            Expression<Func<MTParkingCustomer, bool>> ex = e => e.CognitoUserId == cognitoUserId && e.Enabled;
            var customerRecord = await this._aplicationRepository.GetToListAsync(ex);
            if (customerRecord.Count == 0)
            {
                return new RetrieveParkingCustomerServiceEndedLastAppResponseDto
                {
                    httpCode = 404,
                    statusRequest = false,
                    moreInformation = "No existe registro en MTParkingCustomer"
                };
            }

            List<RetrieveParkingCustomerServiceEndedLastResponse> endedServices = new();
            List<RetrieveParkingCustomerServiceEndedLastResponse> customerServices = new();
            foreach (var customer in customerRecord)
            {
                customerServices = await this._parkingSessionCustomerRepository.RetrieveParkingCustomerServiceEndedLast(customer.Type, customer.LocalIdentifier);
                if (customerServices.Count > 0)
                    endedServices.AddRange(customerServices);

                customerServices = new();
            }

            if (endedServices.Count == 0)
            {
                return new RetrieveParkingCustomerServiceEndedLastAppResponseDto
                {
                    httpCode = 404,
                    statusRequest = false,
                    moreInformation = "Sin servicios para creacion tickets"
                };
            }

            customerServices = new();
            customerServices.AddRange(endedServices.OrderByDescending(service => service.CreateDate).Take(10));

            foreach (var item in customerServices)
            {
                var paymentsSession = await RetrievePaymentsSession(item.SessionId);
                var amountPaid = item.PaymentStatus == "PAID" ? 0M : paymentsSession.Where(x => x.SessionId == item.SessionId).Sum(x =>x.AmountDeferred);
                var amountPending = item.PaymentStatus == "PAID" ? 0M : (Convert.ToDecimal(item.AmountDue) - Convert.ToDecimal(item.AmountPaid)) - amountPaid;

                item.EnlapsedTime = Utilities.GetElapsedHoursAndMinutes(Convert.ToDateTime(item.ActualStart), Convert.ToDateTime(item.ActualEnd));
                item.AmountDue = item.PaymentStatus == "PAID" ? 0M : Convert.ToDecimal(item.AmountDue);
                item.TotalAmount = item.PaymentStatus == "PAID" ? 0M : Convert.ToDecimal(item.AmountDue) - Convert.ToDecimal(item.AmountPaid);
                item.SurchargeAmount = item.PaymentStatus == "PAID"  ? 0M : CommissionAmount(item.TotalAmount) ;
                item.BasicAmount = item.PaymentStatus == "PAID" ? 0M: item.TotalAmount - item.SurchargeAmount ;
                item.AmountPending = item.PaymentStatus == "PAID"  ? 0M : amountPending;
                var minutesElapsed = Utilities.CalculateMinutesElapsed(Convert.ToDateTime(item.ActualStart), Convert.ToDateTime(item.ActualEnd));
                if (minutesElapsed > 0)
                    item.AmountMinute = item.TotalAmount / minutesElapsed;
                else
                    item.AmountMinute = 0; 

                if (!string.IsNullOrEmpty(item.MaasAppId))
                {
                    var dataCardCustomer = await this._parkingSessionCustomerRepository.RetrieveDataCardCustomer(item.MaasAppId);
                    if (dataCardCustomer != null)
                    {
                        item.CardBrand = dataCardCustomer.CardBrand;
                        item.CardLastFourNumber = this._appCryptographySecurityBussiness.Decrypted(dataCardCustomer.CardLastFourNumber);
                    }
                }
            }

            var isBlocked = false;

            var servicesPending = customerServices.Where(x => x.PaymentStatus.ToUpper() == SessionWorkFlow.PENDING.ToString()).ToList();
            if (servicesPending.Count > 0)
                isBlocked = true;

            var listaOrdenada = customerServices.OrderByDescending(x => x.ActualStart).ToList();

            var result = new RetrieveParkingCustomerServiceEndedLastAppResponseDto
            {
                httpCode = 200,
                statusRequest = true,
                data = listaOrdenada,
                IsBlocked = isBlocked
            };


            return result;
        }
        private int CommissionAmount(decimal amount)
        {
            return Utilities.CalcularComisionDesdeTotal(amount,
                                                        this._mtBusinessVariablesSettings.Value.IntermediateAmount,
                                                        this._mtBusinessVariablesSettings.Value.MaxCommission,
                                                        this._mtBusinessVariablesSettings.Value.MinCommission,
                                                        this._mtBusinessVariablesSettings.Value.IvaPorcent,
                                                        this._mtBusinessVariablesSettings.Value.PorcentFactorCommission,
                                                        this._mtBusinessVariablesSettings.Value.PorcentOnDemandPayment);

        }

        private async Task<List<MTParkingDeferredPayment>> RetrievePaymentsSession (string sessionId) 
        {          
            Expression<Func<MTParkingDeferredPayment, bool>> ex = e => e.SessionId == sessionId;
            var paymentRecords = await this._aplicationRepository.GetToListAsync(ex);
            return paymentRecords;
         }
    }
}
