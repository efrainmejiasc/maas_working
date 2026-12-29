using Microsoft.EntityFrameworkCore;
using Vettica.Maas.App.BankCo.Data.ContextDb;
using Vettica.Maas.App.BankCo.Data.IRepositories;
using Vettica.Maas.App.BankCo.Data.ModelsContext;
using Vettica.Maas.App.BankCo.Data.Repositories.Base;

namespace Vettica.Maas.App.BankCo.Data.Repositories
{
    public class UserMaasAppRepository : EFBaseRepositoryAsync<UserMaasApp, long>, IUserMaasAppRepository
    {
        public UserMaasAppRepository(ApplicationContext context) : base(context)
        {
        }

        public async Task<UserMaasApp> GetUserMaasAppAsync(string firmWareMobile)
        {
            var userMaasApp = await this.Context.UserMaasApp.AsNoTracking()
                             .Where(uw => uw.FirmwareMobile == firmWareMobile)
                             .OrderByDescending(uw => uw.CreateDate)
                             .FirstOrDefaultAsync();

            return userMaasApp;
        }

        public async Task<UserMaasApp> GetUserMaasAppAsync(string firmWareMobile, string identification , bool isEnable = true)
        {
           var userMaasApp = await this.Context.UserMaasApp
                            .Where(uw => uw.FirmwareMobile == firmWareMobile
                             && uw.PhoneNumber != null
                             && uw.Identification == identification 
                             && uw.IsEnable == isEnable )
                            .OrderByDescending(uw => uw.CreateDate)
                            .FirstOrDefaultAsync();

           return userMaasApp;
        }


        public async Task<List<UserMaasApp>> GetUserMaasAppListAsync(string firmWareMobile,bool isEnable = true)
        {
            var userMaasApp = await this.Context.UserMaasApp.AsNoTracking()
                             .Where(uw => uw.FirmwareMobile == firmWareMobile
                              && uw.PhoneNumber != null 
                              && uw.Identification != null
                              && uw.IsEnable == isEnable)
                             .OrderByDescending(uw => uw.CreateDate)
                             .ToListAsync();

            return userMaasApp;
        }

        public async Task<List<UserMaasApp>> GetUserMaasAppListAsync(string firmWareMobile)
        {
            var userMaasApp = await this.Context.UserMaasApp
                             .Where(uw => uw.FirmwareMobile == firmWareMobile
                              && uw.IsEnable == true)
                             .OrderByDescending(uw => uw.CreateDate)
                             .ToListAsync();

            return userMaasApp;
        }


        public async Task<List<UserMaasApp>> GetUserMaasAppListAsync(string firmWareMobile,string phoneNumber)
        {
            var userMaasApp = await this.Context.UserMaasApp
                             .Where(uw => uw.FirmwareMobile == firmWareMobile
                              && uw.PhoneNumber == phoneNumber)
                             .OrderByDescending(uw => uw.CreateDate)
                             .ToListAsync();

            return userMaasApp;
        }


        public async Task<List<UserMaasApp>> GetUserMaasAppListAsync(string firmWareMobile, string identification, bool isEnable = true)
        {
            var userMaasApp = await this.Context.UserMaasApp.AsNoTracking()
                             .Where(uw => (uw.FirmwareMobile == firmWareMobile || uw.FirmwareMobile == null)
                                          && uw.Identification == identification
                                          && uw.IsEnable == isEnable)
                             .OrderByDescending(uw => uw.CreateDate)
                             .ToListAsync();

            return userMaasApp;
        }


        public async Task<UserMaasApp>  UpdateUserMaasApp (UserMaasApp model)
        {
            var userMaasApp = await GetUserMaasAppAsync(model.FirmwareMobile, model.Identification);
            if (userMaasApp != null)
            {
                userMaasApp.FirstName = model.FirstName;
                userMaasApp.FirstLastName = model.FirstLastName;
                userMaasApp.Email = model.Email;
                userMaasApp.Identification = model.Identification;
                userMaasApp.PhoneNumber = model.PhoneNumber;
                userMaasApp.IsEnable = true;

                this.Context.ChangeTracker.Entries<UserMaasApp>().ToList().ForEach(e => e.State = EntityState.Detached);
                this.Context.UserMaasApp.Update(userMaasApp);
                await Context.SaveChangesAsync();
            }

            return userMaasApp;
        }


        public async Task<List<UserMaasApp>> UpdateUserMaasApp(string firmwareMobile, string phoneNumber, string firstName, string firstSurname ,string identification = "")
        {
            var lst = await GetUserMaasAppListAsync(firmwareMobile);
            if (lst != null && lst.Count > 0)
            {
                foreach (var x in lst)
                {
                    x.PhoneNumber = phoneNumber;
                    x.FirstName = firstName;
                    x.FirstLastName = firstSurname;
                    x.Identification = !string.IsNullOrEmpty(identification) ? identification : x.Identification;
                }

                this.Context.ChangeTracker.Entries<UserMaasApp>().ToList().ForEach(e => e.State = EntityState.Detached);
                this.Context.UserMaasApp.UpdateRange(lst);
                await Context.SaveChangesAsync();
            }

            return lst;
        }



        public async Task<List<UserMaasApp>> DeleteUserLogic(string firmwareMobile , string phoneNumber)
        {
            var lst = await GetUserMaasAppListAsync(firmwareMobile, phoneNumber);
            if (lst != null && lst.Count > 0)
            { 
                foreach( var x in lst)
                {
                    x.FirmwareMobile = null;
                    x.PhoneNumber = null;
                    x.FirstName = null;
                    x.FirstLastName = null;
                    x.SecondName = null; 
                    x.SecondLastName = null;
                    x.Identification = null;
                    x.IsEnable = false;
                    x.PinId = null;
                    x.LinkedWallet = false;
                    x.OperationId = null;
                    x.SesionId = null;
                }

                this.Context.ChangeTracker.Entries<UserMaasApp>().ToList().ForEach(e => e.State = EntityState.Detached);
                this.Context.UserMaasApp.UpdateRange(lst);
                await Context.SaveChangesAsync();
            }
            return lst;
        }

    }
}
