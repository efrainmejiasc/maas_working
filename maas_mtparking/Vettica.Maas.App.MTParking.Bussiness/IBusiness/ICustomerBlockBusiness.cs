using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;


namespace Vettica.Maas.App.MTParking.Bussiness.IBusiness
{
    public interface ICustomerBlockBusiness
    {
        Task<CustomerBlockResponseDto> CustomerBlockAsync(CustomerBlockRequestDto model);
    }
}
