using Vettica.Maas.App.BankCo.Data.IRepositories.Base;
using Vettica.Maas.App.BankCo.Data.ModelsContext;
using Vettica.Maas.App.BankCo.Data.Repositories.Base;

namespace Vettica.Maas.App.BankCo.Data.IRepositories
{
    public interface IUserMaasAppRepository : ICrudRepositoryAsync<UserMaasApp, long>, IRepository
    {
        Task<UserMaasApp> UpdateUserMaasApp(UserMaasApp model);
        Task<UserMaasApp> GetUserMaasAppAsync(string firmWareMobile);
        Task<List<UserMaasApp>> GetUserMaasAppListAsync(string firmWareMobile);
        Task<List<UserMaasApp>> DeleteUserLogic(string firmwareMobile, string phoneNumber);
        Task<List<UserMaasApp>> GetUserMaasAppListAsync(string firmWareMobile, string phoneNumber);
        Task<List<UserMaasApp>> GetUserMaasAppListAsync(string firmWareMobile, bool isEnable = true);
        Task<List<UserMaasApp>> GetUserMaasAppListAsync(string firmWareMobile, string identification, bool isEnable = true);
        Task<List<UserMaasApp>> UpdateUserMaasApp(string firmwareMobile, string phoneNumber,  string firstName, string firstSurname, string identification = "");
    }
}
