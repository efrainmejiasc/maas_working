using Quartz;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Common.Application;
using Vettica.Maas.App.MTParking.Data.IRepositories;

namespace Vettica.Maas.App.MTParking.Bussiness.Business.CroneTask
{
    public class AutomaticAccessUnlockedCustomerBusiness : IJob
    {
        private readonly IUpdateCustomerBusiness _updateCustomerBusiness;
        private readonly IParkingSessionCustomerRepository _parkingSessionCustomerRepository;

        public AutomaticAccessUnlockedCustomerBusiness(IUpdateCustomerBusiness updateCustomerBusiness,
                                                        IParkingSessionCustomerRepository parkingSessionCustomerRepository)
        {
            this._updateCustomerBusiness = updateCustomerBusiness;
            this._parkingSessionCustomerRepository = parkingSessionCustomerRepository;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            Console.WriteLine("BEGIN: TASK AUTOMATIC_ACCESS_UNLOCKED_CUSTOMER " + DateTime.Now.ToString());
            try
            {
                var customers = await this._parkingSessionCustomerRepository.CustomerToUnlocked();

                if (customers.Count() == 0)
                {
                    Console.WriteLine("END NOT_RECORD: TASK AUTOMATIC_ACCESS_UNLOCKED_CUSTOMER " + DateTime.Now.ToString());
                    return;
                }

                var automaticAccess = true;
                foreach (var item in customers)
                {
                    var request = SetUpdateCustomerRequestDto.SetUpdateCustomerRequest(item, automaticAccess);
                    var response = await this._updateCustomerBusiness.UpdateCustomerBusinessAsync(request);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: AutomaticAccessUnlockedCustomerBusiness \n {ex.StackTrace.ToString()}");
            }
            Console.WriteLine("END: TASK AUTOMATIC_ACCESS_UNLOCKED_CUSTOMER " + DateTime.Now.ToString());
        }

    }
}
