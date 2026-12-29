using Microsoft.Extensions.Logging;
using Quartz;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using Vettica.Maas.App.PWPaymentsCard.Business.Business.CroneTask.TaskPaymentsDeferred.Application;
using Vettica.Maas.App.PWPaymentsCard.Business.Business.CroneTask.TaskPaymentsDeferred.IApplication;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.Models;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business.CroneTask.TaskPaymentsDeferred
{
    public class PWTaskRecoveryPaymentDailysBusiness : IJob
    {
        private readonly ILogger<PWTaskRecoveryPaymentDailysBusiness> _logger;
        private readonly EnvironmentVariables _environmentVariables;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly ITaskRecoveryPaymentHelper _taskRecoveryPaymentHelper;


        public PWTaskRecoveryPaymentDailysBusiness(EnvironmentVariables _environmentVariables,
                                                   IAplicationRepository aplicationRepository,
                                                   ITaskRecoveryPaymentHelper taskRecoveryPaymentHelper,
                                                   ILogger<PWTaskRecoveryPaymentDailysBusiness> logger)
        {
            this._logger = logger;
            this._environmentVariables = _environmentVariables;
            this._aplicationRepository = aplicationRepository;
            this._taskRecoveryPaymentHelper = taskRecoveryPaymentHelper;
        }


        public async Task Execute(IJobExecutionContext context)
        {
            var listModuleOnlyCredit = await this._taskRecoveryPaymentHelper.RetrieveModulePaymentMethodCardCredit();
            var lstModuleName = listModuleOnlyCredit.Where(s => s.ModuleName != null).Select(s => s.ModuleName.ToLower()).ToList();

            var currentTime = DateTime.Now;
            var minCreateDate = currentTime.AddDays(this._environmentVariables.TaskRecoveryIntervalMinDay).Date;
            var maxCreateDate = currentTime.AddDays(this._environmentVariables.TaskRecoveryIntervalMaxDay).Date;
            var hoursAgo = currentTime.AddHours(this._environmentVariables.HoursAgo);

            var listToRecovery = await this._taskRecoveryPaymentHelper.RetrievePwDeferredTransactionRecovery(minCreateDate, maxCreateDate, lstModuleName, hoursAgo);

            if (!listToRecovery.Any())
            {
                return;
            }

            var customerCards = await this._taskRecoveryPaymentHelper.RetrieveCustomerCards(listToRecovery);
            if (!customerCards.Any())
            {
                this._logger.LogError("No se recuperaron tarjetas - task_recovery");
                return;
            }

            var lstPWDeferredTransactionUpdate = new List<PWDeferredTransaction>();

            foreach (var recovery in listToRecovery)
            {
                try
                {
                    var responseRecovery = await this._taskRecoveryPaymentHelper.ProcessDeferredTransactionAsync(recovery, customerCards);
                    if (responseRecovery != null)
                        lstPWDeferredTransactionUpdate.Add(responseRecovery);
                }
                catch (Exception ex)
                {
                    this._logger.LogError($"Error Retry_Recovery:{ex.Message} : {ex.StackTrace}");
                }

            }
        }
    }
}
