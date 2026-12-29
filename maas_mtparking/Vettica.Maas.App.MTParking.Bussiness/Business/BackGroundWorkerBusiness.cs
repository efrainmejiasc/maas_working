using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Common.Application;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class BackGroundWorkerBusiness
	{
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<BackGroundWorkerBusiness> _logger;

        public BackGroundWorkerBusiness(IServiceScopeFactory scopeFactory, 
                                                  ILogger<BackGroundWorkerBusiness> logger)
        {
            this._scopeFactory = scopeFactory;
            this._logger = logger;
        }

        public void TaskBackGroundWorker(Func<IServiceProvider, Task> backgroundTask)
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var scopedProvider = scope.ServiceProvider;

                    await backgroundTask(scopedProvider);
                }
                catch (Exception ex)
                {
                    this._logger.LogError(ex, "Error ejecutando tarea en segundo plano");
                }
            });
        }
    }
}
