using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.BankCo.Business.Interfaces;
using Vettica.Maas.App.BankCo.Constants.SectionClass;
using Vettica.Maas.App.BankCo.Data.IRepositories;

namespace Vettica.Maas.App.BankCo.Business.Business
{
    public class BankColombiaMaxAlmNumber : IBankColombiaMaxAlmNumber
    {
        private readonly IBankCoUserWalletRepository _bankCoUserWalletRepository;
        public BankColombiaMaxAlmNumber(IBankCoUserWalletRepository bankCoUserWalletRepository)
        {
            this._bankCoUserWalletRepository = bankCoUserWalletRepository;
        }

        public async Task<bool> GetNumberAlmByFirmwareMobile(string firmwareMobile)
        {
            var almSByFirmware = await this._bankCoUserWalletRepository.GetBankCoUserWalletListByFirmwareMobilAsync(firmwareMobile,true);
            if(almSByFirmware.Count >= Variable.MaxAlmNumber)
                return true;

            return false;
        }
    }
}
