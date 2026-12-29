using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.BankCo.Data.ContextDb;
using Vettica.Maas.App.BankCo.Data.IRepositories;
using Vettica.Maas.App.BankCo.Data.ModelsContext;

namespace Vettica.Maas.App.BankCo.Data.Repositories
{
    public class BankcoCashInRepository : IBankcoCashInRepository
    {
        private readonly ApplicationContext _applicationContext;
        public BankcoCashInRepository(ApplicationContext applicationContext) 
        {
            this._applicationContext = applicationContext;
        }


        public async Task<BankcoCashIn> InsertBankcoCashInAsync (BankcoCashIn model)
        {
            await _applicationContext.AddAsync(model);
            _applicationContext.SaveChanges();
            return model;
        }

        public async Task<List<BankcoCashIn>> GetBankcoCashInAsync(string firmwareMobile, string relationShipId)
        {
            return await _applicationContext.BankcoCashIn
                        .Where(ci => ci.FirmwareMobile == firmwareMobile && ci.RelationShipId == relationShipId)
                        .OrderByDescending(uw => uw.CreateDate)
                        .ToListAsync();
        }

        public async Task<double> GetMaxAmountCashInDaily(string relationShipId)
        {
            var currentDate = DateTime.Now.Date;
            var sumDaily = await _applicationContext.BankcoCashIn
                                .Where(ci => ci.RelationShipId == relationShipId && ci.CreateDate.Date == currentDate)
                                .SumAsync(ci => ci.Amount);

            return sumDaily;
        }
    }
}
