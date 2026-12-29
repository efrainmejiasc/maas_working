using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.BankCo.Business.Interfaces.Base;

namespace Vettica.Maas.App.BankCo.Business.Interfaces
{
    public interface IBankColombiaMaxAlmNumber:IBusiness
    {
        Task<bool> GetNumberAlmByFirmwareMobile(string firmwareMobile);
    }
}
