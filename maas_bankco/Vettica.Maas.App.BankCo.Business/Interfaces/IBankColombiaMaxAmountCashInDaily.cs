using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.BankCo.Business.Interfaces.Base;

namespace Vettica.Maas.App.BankCo.Business.Interfaces
{
    public interface IBankColombiaMaxAmountCashInDaily : IBusiness
    {
        Task<bool> ValidateMaxAmountCashInDaily(string relationShipId);
    }
}
