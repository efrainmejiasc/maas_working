using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class JobMonitorBusiness : IJobMonitorBusiness
    {
        private readonly IScheduler _scheduler;

        public JobMonitorBusiness(IScheduler scheduler)
        {
            this._scheduler = scheduler;
        }

        public async Task<bool> IsJobRunningAsync(string jobName)
        {
            if (string.IsNullOrWhiteSpace(jobName))
                throw new ArgumentNullException("El nombre de la tarea programada no puede ser nulo o vacio", nameof(jobName));

            jobName = jobName.Trim();

            var executingJobs = await _scheduler.GetCurrentlyExecutingJobs();

            return executingJobs.Any(ctx => string.Equals(ctx.JobDetail.Key.Name, jobName, StringComparison.Ordinal));
        }

        public bool IsWindowBeforeTwoMinutes()
        {
            var now = DateTime.Now;
            //aqui valida si esta dentro de las 7 de la mañana y de las 9 de la noche para que ejecute el codigo sino devuelve true

            var today8 = new DateTime(now.Year, now.Month, now.Day, 8, 0, 0);
            var today22 = new DateTime(now.Year, now.Month, now.Day, 22, 0, 0);

            if (now < today8)
            {
                var minutesTo8 = (today8 - now).TotalMinutes;
                if (minutesTo8 < 2)
                    return false;
            }

            if (now < today22)
            {
                var minutesTo22 = (today22 - now).TotalMinutes;
                if (minutesTo22 < 2)
                    return false;
            }

            return true;
        }

        public bool IsDeferredValid(DateTime fechaCreacion, string brand)
        {
            var hoy = DateTime.Today;
            var fechaRegistro = fechaCreacion.Date;

            // Calcular diferencia en días
            TimeSpan diferencia = hoy - fechaRegistro;
            double diasTranscurridos = diferencia.TotalDays;

            // Si brand es null, vacío o solo espacios, usar límite de 15 días
            if (string.IsNullOrWhiteSpace(brand))
                return diasTranscurridos <= 15;

            // Validar según la marca de la tarjeta
            switch (brand.ToUpper())
            {
                case "VISA":
                    return diasTranscurridos <= 30;

                case "MASTERCARD":
                    return diasTranscurridos <= 30;

                default:
                    // Para cualquier otra marca, usar el límite inferior (15 días)
                    return diasTranscurridos <= 15;
            }
        }
    }
}
