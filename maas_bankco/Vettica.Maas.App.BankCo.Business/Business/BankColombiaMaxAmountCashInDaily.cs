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
    public class BankColombiaMaxAmountCashInDaily: IBankColombiaMaxAmountCashInDaily
    {
        private readonly IBankcoCashInRepository _bankcoCashInRepository;
        public BankColombiaMaxAmountCashInDaily(IBankcoCashInRepository bankcoCashInRepository)
        {
            _bankcoCashInRepository = bankcoCashInRepository;
        }

        public async Task<bool> ValidateMaxAmountCashInDaily(string relationShipId)
        {
            var sumDaily = await this._bankcoCashInRepository.GetMaxAmountCashInDaily(relationShipId);

            if (sumDaily > Variable.MaxAmountCashInDaily)
                return true;

            return false;
        }


    }
}
