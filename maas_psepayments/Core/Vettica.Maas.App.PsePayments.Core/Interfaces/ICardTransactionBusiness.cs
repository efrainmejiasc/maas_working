using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PsePayments.Core.DTOs.Request;
using Vettica.Maas.App.PsePayments.Core.DTOs.Response;

namespace Vettica.Maas.App.PsePayments.Core.Interfaces
{
    public interface ICardTransactionBusiness
    {
        Task<CashInCardResponseDto> CashinCardAsync(CashinCardRequestDto model);
        Task<T> Post<T>(string url, string json_content = "") where T : new();
    }
}
