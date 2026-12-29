using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using Vettica.Maas.App.BankCo.Data.ContextDb;
using Vettica.Maas.App.BankCo.Data.IRepositories;
using Vettica.Maas.App.BankCo.Data.ModelsContext;
using Vettica.Maas.App.BankCo.Data.Repositories.Base;

namespace Vettica.Maas.App.BankCo.Data.Repositories
{
    public class BankCoUserWalletRepository : EFBaseRepositoryAsync<BankcoUserWallet, int>, IBankCoUserWalletRepository
    {
        public BankCoUserWalletRepository(ApplicationContext context) : base(context)
        {
        }

        public async Task<BankcoUserWallet> InsertBankCoUserWalletAsync(BankcoUserWallet model)
        {
            await Context.AddAsync(model);
            return model;
        }

        public async Task<BankcoUserWallet> GetBankCoUserWalletByDocumentAsync(string documentType, string documentNumber, CancellationToken cancellationToken = default)
        {
            return await Context.BankcoUserWallet
                        .Where(uw => uw.DocumentType.ToUpper() == documentType.ToUpper() && uw.DocumentNumber == documentNumber && uw.UserEnabled)
                        .OrderByDescending(uw => uw.CreateDate)
                        .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<BankcoUserWallet> GetBankCoUserWalletEnableByEmailAsync(string email, bool userEnabled, CancellationToken cancellationToken = default)
        {
            return await Context.BankcoUserWallet.AsNoTracking()
                        .Where(uw => uw.Email.ToUpper() == email.ToUpper() && uw.UserEnabled == userEnabled)
                        .OrderByDescending(uw => uw.CreateDate)
                        .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<BankcoUserWallet> GetBankCoUserWalletEnableByCognitoUserIdAsync(Guid cognitoUserId, bool userEnabled, CancellationToken cancellationToken = default)
        {
            return await Context.BankcoUserWallet
                        .Where(uw => uw.CognitoUserId == cognitoUserId && uw.UserEnabled == userEnabled)
                        .OrderByDescending(uw => uw.CreateDate)
                        .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<BankcoUserWallet> GetBankCoUserWalletEnableByFirmwareMobilAsync(string firmWareMobil, bool userEnabled, CancellationToken cancellationToken = default)
        {
            return await Context.BankcoUserWallet.AsNoTracking()
                        .Where(uw => uw.FirmwareMobile == firmWareMobil && uw.UserEnabled == userEnabled)
                        .OrderByDescending(uw => uw.CreateDate)
                        .FirstOrDefaultAsync(cancellationToken);
        }


        public async Task<BankcoUserWallet> GetBankCoUserWalletByFirmwareMobilAsync(string firmWareMobil, CancellationToken cancellationToken = default)
        {
            return await Context.BankcoUserWallet.AsNoTracking()
                        .Where(uw => uw.FirmwareMobile == firmWareMobil)
                        .OrderByDescending(uw => uw.CreateDate)
                        .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<BankcoUserWallet> GetBankCoUserWalletByFirmwareMobilAsync(string firmWareMobil, bool userEnabled, CancellationToken cancellationToken = default)
        {
            return await Context.BankcoUserWallet.AsNoTracking()
                        .Where(uw => uw.FirmwareMobile == firmWareMobil && uw.UserEnabled == userEnabled)
                        .OrderByDescending(uw => uw.CreateDate)
                        .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<BankcoUserWallet> GetBankCoUserWalletByFirmwareMobilAsync(string firmWareMobil, bool userEnabled, string enrollmentKey, CancellationToken cancellationToken = default)
        {
            return await Context.BankcoUserWallet
                        .Where(uw => uw.FirmwareMobile == firmWareMobil && uw.UserEnabled == userEnabled && uw.EnrollmentKey == enrollmentKey)
                        .OrderByDescending(uw => uw.CreateDate)
                        .FirstOrDefaultAsync(cancellationToken);
        }


        public async Task<List<BankcoUserWallet>> GetBankCoUserWalletListByFirmwareMobilAsync(string firmWareMobil, bool userEnabled, CancellationToken cancellationToken = default)
        {
            return await Context.BankcoUserWallet.AsNoTracking()
                           .Where(uw => uw.FirmwareMobile == firmWareMobil && uw.UserEnabled == userEnabled)
                           .OrderByDescending(uw => uw.CreateDate)
                           .ToListAsync(cancellationToken);
        }

        public async Task<List<BankcoUserWallet>> GetBankCoUserWalletListByFirmwareMobilAsync(string firmWareMobil, CancellationToken cancellationToken = default)
        {
            return await Context.BankcoUserWallet.AsNoTracking()
                           .Where(uw => uw.FirmwareMobile == firmWareMobil)
                           .OrderByDescending(uw => uw.CreateDate)
                           .ToListAsync(cancellationToken);
        }


        public async Task<List<BankcoUserWallet>> GetBankCoUserWalletListByFirmwareMobilAsync(string firmWareMobil, string phoneNumber, CancellationToken cancellationToken = default)
        {
            return await Context.BankcoUserWallet.AsNoTracking()
                           .Where(uw => uw.FirmwareMobile == firmWareMobil && uw.PhoneNumber == phoneNumber)
                           .OrderByDescending(uw => uw.CreateDate)
                           .ToListAsync(cancellationToken);
        }


        public async Task<BankcoUserWallet> GetBankCoUserWalletByRelationShipIdAsync(string relationShipId, bool userEnabled, CancellationToken cancellationToken = default)
        {
            return await Context.BankcoUserWallet
                        .Where(uw => uw.RelationShipId == relationShipId && uw.UserEnabled == userEnabled)
                        .OrderByDescending(uw => uw.CreateDate)
                        .FirstOrDefaultAsync(cancellationToken);
        }




        public async Task<BankcoUserWallet> UpdateBankCoUserWalletAsync(BankcoUserWallet model, string fromMethod)
        {

            var objUserWallet = await GetBankCoUserWalletByFirmwareMobilAsync(model.FirmwareMobile, false);

            if (objUserWallet == null && fromMethod == "acceptTermsConditions")
            {
                var errorMsg = $"ERROR AL INTENTAR CALM : " + System.Text.Json.JsonSerializer.Serialize(model);
                Console.WriteLine(errorMsg);
                throw (new Exception("No se encontro registro al aceptar los terminos CALM"));
            }


            if (objUserWallet != null)
            {
                //CREACION ALM
                if (fromMethod == "getTermsConditions")
                {
                    objUserWallet.DocumentType = model.DocumentType;
                    objUserWallet.DocumentNumber =  model.DocumentNumber;
                    objUserWallet.BirthDate = model.BirthDate;
                    objUserWallet.IssuedDate = model.IssuedDate;
                    objUserWallet.ProductTermsVersion = model.ProductTermsVersion;
                    objUserWallet.EnrollmentKey = model.EnrollmentKey;
                    objUserWallet.Syncronization = model.Syncronization;
                    objUserWallet.CreateDate = model.CreateDate;
                    objUserWallet.UserEnabled = model.UserEnabled;

                    objUserWallet.Name = string.Empty;
                    objUserWallet.SurName = string.Empty;
                    objUserWallet.Email = string.Empty;
                    objUserWallet.PhoneNumber = string.Empty;
                    objUserWallet.Key = string.Empty;
                    objUserWallet.RelationShipId = string.Empty;
                    objUserWallet.PinPassword = string.Empty;
                    objUserWallet.NumberMasked = string.Empty;

                }
                else if (fromMethod == "acceptTermsConditions")
                {
                    objUserWallet.Name = model.Name;
                    objUserWallet.SurName = model.SurName;
                    objUserWallet.BirthDate = model.BirthDate;
                    objUserWallet.Email = model.Email;
                    objUserWallet.PhoneNumber = model.PhoneNumber;
                    objUserWallet.ProductTermsVersion = model.ProductTermsVersion;
                    objUserWallet.EnrollmentKey = model.EnrollmentKey;
                    objUserWallet.EmailNoPrivate = model.EmailNoPrivate;
                    objUserWallet.TyCAcceptanceDate = model.TyCAcceptanceDate;
                }
                else if (fromMethod == "createProduct")
                {
                    objUserWallet.RelationShipId = model.RelationShipId;
                    objUserWallet.Syncronization = model.Syncronization;
                    objUserWallet.UserEnabled = model.UserEnabled;
                    objUserWallet.NumberMasked = model.NumberMasked;
                }
                //SINCRONIZACION ALM
                else if (fromMethod == "customerValidate")
                {
                    objUserWallet.Name = model.Name;
                    objUserWallet.SurName = model.SurName;
                    objUserWallet.DocumentType = model.DocumentType;
                    objUserWallet.DocumentNumber = model.DocumentNumber;
                    objUserWallet.IssuedDate = model.IssuedDate;
                    objUserWallet.BirthDate = model.BirthDate;
                    objUserWallet.Email = model.Email;
                    objUserWallet.EmailNoPrivate = model.EmailNoPrivate;
                    objUserWallet.PhoneNumber = model.PhoneNumber;
                    objUserWallet.ProductTermsVersion = model.ProductTermsVersion;
                    objUserWallet.EnrollmentKey = model.EnrollmentKey;
                    objUserWallet.Syncronization = model.Syncronization;
                    objUserWallet.CreateDate = model.CreateDate;
                    objUserWallet.UserEnabled = model.UserEnabled;

                    objUserWallet.Key = string.Empty;
                    objUserWallet.RelationShipId = string.Empty;
                    objUserWallet.PinPassword = string.Empty;
                    objUserWallet.NumberMasked = string.Empty;
                }
                else if (fromMethod == "customerAuthenticate")
                {
                    objUserWallet.EnrollmentKey = model.EnrollmentKey;
                    objUserWallet.Key = model.Key;
                }
                else if (fromMethod == "registerTerms")
                {
                    objUserWallet.ProductTermsVersion = model.ProductTermsVersion;
                    objUserWallet.EnrollmentKey = model.EnrollmentKey;
                    objUserWallet.TyCAcceptanceDate = model.TyCAcceptanceDate;
                }
                else if (fromMethod == "listProduct")
                {
                    objUserWallet.NumberMasked = model.NumberMasked;
                }
                else if (fromMethod == "enrollmentRegister")
                {
                    objUserWallet.EnrollmentKey = model.EnrollmentKey;
                    objUserWallet.RelationShipId = model.RelationShipId;
                    objUserWallet.Syncronization = model.Syncronization;
                    objUserWallet.UserEnabled = model.UserEnabled;
                }

                this.Context.ChangeTracker.Entries<BankcoUserWallet>().ToList().ForEach(e => e.State = EntityState.Detached);
                this.Context.BankcoUserWallet.Update(objUserWallet);
                await this.Context.SaveChangesAsync();

            }
            return model;
        }

        public void Update(BankcoUserWallet user)
        {
            this.Context.BankcoUserWallet.Update(user);
        }


        public async Task<List<BankcoUserWallet>> DeleteUserLogic(string firmwareMobile, string phoneNumber)
        {
            var lst = await GetBankCoUserWalletListByFirmwareMobilAsync(firmwareMobile, phoneNumber);
            if (lst != null && lst.Count > 0)
            {
                foreach (var x in lst)
                {
                    x.UserEnabled = false;
                    x.DocumentType = string.Empty;
                    x.DocumentNumber = string.Empty;
                }

                this.Context.ChangeTracker.Entries<BankcoUserWallet>().ToList().ForEach(e => e.State = EntityState.Detached);
                this.Context.BankcoUserWallet.UpdateRange(lst);
                await this.Context.SaveChangesAsync();
            }

            return lst;
        }


        public async Task<List<BankcoUserWallet>> DisableUserBankcoWallet(string firmwareMobile)
        {
            var lst = await GetBankCoUserWalletListByFirmwareMobilAsync(firmwareMobile);
            if (lst.Count > 0)
            {
                foreach (var x in lst)
                {
                    x.UserEnabled = false;
                    x.DocumentType = string.Empty;
                    x.DocumentNumber = string.Empty;
                    x.RelationShipId = string.Empty;
                    x.Syncronization = false;
                    x.Name = string.Empty;
                    x.SurName = string.Empty;
                    x.ProductTermsVersion = 0;
                    x.EnrollmentKey = string.Empty;
                    x.Key = string.Empty;
                    x.Email = string.Empty;
                    x.PhoneNumber = string.Empty;
                }

                this.Context.ChangeTracker.Entries<BankcoUserWallet>().ToList().ForEach(e => e.State = EntityState.Detached);
                this.Context.BankcoUserWallet.UpdateRange(lst);
                await this.Context.SaveChangesAsync();
            }

            return lst;
        }


        public async Task<bool> ExistsFirwareMobile(string firmwareMobile)
        {
            var lst = await GetBankCoUserWalletListByFirmwareMobilAsync(firmwareMobile, true);

            if (lst.Count > 0)
                return true;

            return false;
        }

        public async Task<BankcoUserWallet> GetBankCoUserWalletByDocumentAsync(string documentNumber,  CancellationToken cancellationToken = default)
        {
            return await Context.BankcoUserWallet
                  .Where(uw => uw.DocumentNumber == documentNumber)
                  .OrderByDescending(uw => uw.CreateDate)
                  .FirstOrDefaultAsync(cancellationToken);
        }



        public async Task<BankcoUserWallet> GetBankCoUserWalletByDocumentAsync(string documentNumber, bool userEnabled, CancellationToken cancellationToken = default)
        {
            return await Context.BankcoUserWallet
                  .Where(uw => uw.DocumentNumber == documentNumber && uw.UserEnabled == userEnabled)
                  .OrderByDescending(uw => uw.CreateDate)
                  .FirstOrDefaultAsync(cancellationToken);
        }



        public async Task<bool> ExistsUser(string identification, CancellationToken cancellationToken = default)
        {
            var user = await GetBankCoUserWalletByDocumentAsync(identification);
            if (user == null) return false;

            return true;
        }


        public async Task<bool> ExistsUser(string identification,  bool userEnabled , CancellationToken cancellationToken = default)
        {
            var user = await GetBankCoUserWalletByDocumentAsync(identification,userEnabled);
            if (user == null) return false;

            return true;
        }

        public async Task<bool>  UserRenewRsi (string identification, string relationShipId)
        {
            var user = await GetBankCoUserWalletByDocumentAsync(identification, true);
            if (user != null)
            {
                user.RelationShipId = relationShipId;
                this.Context.BankcoUserWallet.Update(user);
                await this.Context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<BankcoUserWallet> DeleteUserBankcoWallet(string documentNumber)
        {
            var buw = this.Context.BankcoUserWallet.Where(x => x.DocumentNumber == documentNumber).FirstOrDefault();
            if (buw != null)
            {
                //buw.UserEnabled = false;
                //this.Context.ChangeTracker.Entries<BankcoUserWallet>().ToList().ForEach(e => e.State = EntityState.Detached);
                //this.Context.BankcoUserWallet.Update(buw);

                this.Context.BankcoUserWallet.Remove(buw);
                await this.Context.SaveChangesAsync();
            }

            return buw;
        }
    }
}
