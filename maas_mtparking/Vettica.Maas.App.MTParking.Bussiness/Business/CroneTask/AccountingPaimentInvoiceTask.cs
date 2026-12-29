using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.Models;
using Vettica.Maas.App.MTParking.Data.ModelsContext;

namespace Vettica.Maas.App.MTParking.Bussiness.Business.CroneTask
{
    public class AccountingPaimentInvoiceTask : IJob
    {
        private readonly IAccountingPaymentInvoiceBusiness _accountingPaymentInvoiceBusiness;
        private readonly IParkingSessionRepository _parkingSessionRepository;
        private readonly EnvironmentVariablesSettings _environmentVariablesSettings;
        public AccountingPaimentInvoiceTask(IParkingSessionRepository parkingSessionRepository,
                                            IAccountingPaymentInvoiceBusiness accountingPaymentInvoiceBusiness,
                                            EnvironmentVariablesSettings environmentVariablesSettings)
        {
            this._environmentVariablesSettings = environmentVariablesSettings;
            this._accountingPaymentInvoiceBusiness = accountingPaymentInvoiceBusiness;
            this._parkingSessionRepository = parkingSessionRepository;
        }

        public async Task Execute(IJobExecutionContext context)
        {
             var sessionToAccountingInvoicePayment = await RetrieveSessionToAccountingInvoicePayment();
            if(sessionToAccountingInvoicePayment == null)
                return;


            foreach (var session in sessionToAccountingInvoicePayment)
            {
                await this._accountingPaymentInvoiceBusiness.AccountingPaymentInvoiceRequestDtoAsync
                                                           (
                                                             session.CognitoUserId, 
                                                             session.SessionId, session.TransactionId
                                                           );
            }


        }

        private async Task<List<InfoSessionsJoinModel>> RetrieveSessionToAccountingInvoicePayment()
        {
            return await this._parkingSessionRepository.InfoSessionToAccountingInvoicePaymentRequestAsync
                         (this._environmentVariablesSettings.TaskRestrictionPaymentInvoiceNumDays);
        }
    }
}
