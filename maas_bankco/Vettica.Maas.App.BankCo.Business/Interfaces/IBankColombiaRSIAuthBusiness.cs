using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.BankCo.Business.Interfaces.Base;
using Vettica.Maas.App.BankCo.Dtos.Application.Request;
using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;

namespace Vettica.Maas.App.BankCo.Business.Interfaces
{
     public interface IBankColombiaRSIAuthBusiness : IBusiness
    {
        Task<BankCoRSIAuthResponseDto> RSIAuthenticationBusinessAsync(RSIAuthRequestDto model);
    }
}
