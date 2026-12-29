using Quartz;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business.CroneTask.TaskRestrictionCard
{
    public class PWTaskRestrictionAddCardResetBusiness : IJob
    {
        private readonly EnvironmentVariables _environmentVariables;
        private readonly IRestrictionAddCardRepository _restrictionAddCardRepository;
        public PWTaskRestrictionAddCardResetBusiness(EnvironmentVariables environmentVariables,
                                                 IRestrictionAddCardRepository restrictionAddCardRepository)
        {
            _environmentVariables = environmentVariables;
            _restrictionAddCardRepository = restrictionAddCardRepository;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            await _restrictionAddCardRepository.DeletePwRestrictionCardAdd(_environmentVariables.TimeDayRestrictionAddCard);
        }
    }
}
