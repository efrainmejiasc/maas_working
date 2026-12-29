using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Quartz;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Business.Business.CroneTask.TaskPaymentsDeferred.IApplication;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.Models;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Data.Repositories;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business.CroneTask.TaskPaymentsDeferred
{
    public class PWTaskRetryCancel : IJob
    {
        private readonly ILogger<PWTaskRetryCancel> _logger;
        private readonly EnvironmentVariables _environmentVariables;
        private readonly ITaskRecoveryPaymentHelper _taskRecoveryPaymentHelper;



        public PWTaskRetryCancel(ILogger<PWTaskRetryCancel> logger,
                                 EnvironmentVariables environmentVariables,
                                 ITaskRecoveryPaymentHelper taskRecoveryPaymentHelper)
        {
            this._logger = logger;
            this._environmentVariables = environmentVariables;
            this._taskRecoveryPaymentHelper = taskRecoveryPaymentHelper;
        }


        /// <summary>
        /// Define un intervalo de tiempo para seleccionar transacciones diferidas con error:
        /// - <paramref name="minCreateDate"/> marca el inicio establecido a días antes de la fecha actual (00:00 horas).
        /// - <paramref name="maxCreateDate"/> marca el final establecido a la fecha actual(00:00 horas).
        ///
        /// Se procesan solo las transacciones con estado "ERROR" creadas dentro del rango establecido,
        /// que tengan habilitada la cancelación directa y pertenezcan a los módulos especificados.
        /// Este rango garantiza el análisis de transacciones fallidas en un periodo controlado,
        /// evitando procesar registros demasiado antiguos y manteniendo un horizonte de tiempo relevante
        /// para la gestión de errores y reprocesamiento del sistema.
        /// </summary>
        public async Task Execute(IJobExecutionContext context)
        {
            var listModuleOnlyCredit = await this._taskRecoveryPaymentHelper.RetrieveModulePaymentMethodCardCredit();
            var lstModuleName = listModuleOnlyCredit.Where(s => s.ModuleName != null).Select(s => s.ModuleName.ToLower()).ToList();

            var currentTime = DateTime.Now;
            var minCreateDate = currentTime.AddDays(this._environmentVariables.TaskRetryCancelIntervalMinDay).Date;
            var maxCreateDate = currentTime.AddDays(this._environmentVariables.TaskRetryCancelIntervalMaxDay).Date;

            var listToRetryCancel = await this._taskRecoveryPaymentHelper.RetrievePwDeferredTransactionDirectCancel(minCreateDate, maxCreateDate, lstModuleName);

            if (!listToRetryCancel.Any())
            {
                return;
            }


            var lstPWDeferredTransactionUpdate = new List<PWDeferredTransaction>();

            foreach (var retryCancel in listToRetryCancel)
            {
                try
                {
                    var responseCancel = await ProcessCancelDirectAsync(retryCancel, listToRetryCancel);
                    if (responseCancel != null)
                        lstPWDeferredTransactionUpdate.Add(responseCancel);
                }
                catch (Exception ex)
                {
                    this._logger.LogError($"Error Retry_Cancel:{ex.Message} : {ex.StackTrace}");
                }

            }


        }


        private async Task<PWDeferredTransaction> ProcessCancelDirectAsync(PWDeferredTransaction item,
                                                                           List<PWDeferredTransaction> listPWDeferredTransaction)
        {
            PWDeferredTransaction? updateItem = null;

            updateItem = await this._taskRecoveryPaymentHelper.TryCancelDeferredTransactionAsync(item, listPWDeferredTransaction);
            return updateItem;
        }


    }
}
