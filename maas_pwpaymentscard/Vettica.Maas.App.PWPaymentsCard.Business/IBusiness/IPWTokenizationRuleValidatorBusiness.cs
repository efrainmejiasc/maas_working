using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;

namespace Vettica.Maas.App.PWPaymentsCard.Business.IBusiness
{
    public interface IPWTokenizationRuleValidatorBusiness
    {
        Task<PWTokenizeCustomerCardResponseDto> TokenizeCustomerCardBusinessAsync(TokenizeCustomerCardRequestDto model);
    }
}