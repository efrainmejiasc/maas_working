using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PsePayments.Core.DTOs.Request;
using Vettica.Maas.App.PsePayments.Core.DTOs.Response;

namespace Vettica.Maas.App.PsePayments.Core.Interfaces
{
    public interface IPWCreatePurchasePseBusiness
    {
        Task<CreatePurchasePseResponseDto> CreatePurchasePseAsync(CreatePurchasePseRequestDto model);
    }
}
