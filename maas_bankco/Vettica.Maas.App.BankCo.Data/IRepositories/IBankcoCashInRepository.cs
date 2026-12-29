using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.BankCo.Data.IRepositories.Base;
using Vettica.Maas.App.BankCo.Data.ModelsContext;

namespace Vettica.Maas.App.BankCo.Data.IRepositories
{
    public interface IBankcoCashInRepository : IRepository
    {
        Task<double> GetMaxAmountCashInDaily(string relationShipId);
        Task<BankcoCashIn> InsertBankcoCashInAsync(BankcoCashIn model);
        Task<List<BankcoCashIn>> GetBankcoCashInAsync(string firmwareMobile, string relationShipId);
    }
}
