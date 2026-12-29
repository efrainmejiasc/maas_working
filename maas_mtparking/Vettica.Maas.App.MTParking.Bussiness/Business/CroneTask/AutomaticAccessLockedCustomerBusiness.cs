using Newtonsoft.Json;
using Quartz;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Common.Application;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.MTParking.Bussiness.Business.CroneTask
{
    public class AutomaticAccessLockedCustomerBusiness : IJob
    {
        private readonly IUpdateCustomerBusiness _updateCustomerBusiness;
        private readonly IParkingSessionCustomerRepository _parkingSessionCustomerRepository;
        public AutomaticAccessLockedCustomerBusiness(IUpdateCustomerBusiness updateCustomerBusiness,
                                                     IParkingSessionCustomerRepository parkingSessionCustomerRepository)
        {
            this._updateCustomerBusiness = updateCustomerBusiness;
            this._parkingSessionCustomerRepository = parkingSessionCustomerRepository;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            Console.WriteLine("BEGIN: TASK AUTOMATIC_ACCESS_LOCKED_CUSTOMER " + DateTime.Now.ToString());
            try
            {
                var sessionsPending = await this._parkingSessionCustomerRepository.RetrievePendingRecordsGreater1Day();

                if (sessionsPending.Count() == 0)
                {
                    Console.WriteLine("END NOT_RECORD: TASK AUTOMATIC_ACCESS_LOCKED_CUSTOMER " + DateTime.Now.ToString());
                    return;
                }

                var customerToLocked = new List<RetrieveCustomerWithSession>();
                var sessionsActive = await this._parkingSessionCustomerRepository.RetrieveWithActiveService();
                if (sessionsActive.Count() > 0)
                {
                    foreach (var item in sessionsPending)
                    {
                        var existsActive = sessionsActive.Where(x => x.CognitoUserId == item.CognitoUserId).FirstOrDefault();
                        Console.WriteLine($"Session Activa : " + JsonConvert.SerializeObject(existsActive, Newtonsoft.Json.Formatting.Indented));
                        if (existsActive == null)
                            customerToLocked.Add(item);
                    }
                }
                else
                    customerToLocked = sessionsPending;

                var automaticAccess = false;
                foreach (var item in customerToLocked)
                {
                    var request = SetUpdateCustomerRequestDto.SetUpdateCustomerRequest(item, automaticAccess);
                    var response = await this._updateCustomerBusiness.UpdateCustomerBusinessAsync(request);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: AutomaticAccessLockedCustomerBusiness \n {ex.StackTrace.ToString()}");
            }
            Console.WriteLine("END: TASK AUTOMATIC_ACCESS_LOCKED_CUSTOMER " + DateTime.Now.ToString());
        }


    }
}
