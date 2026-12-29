using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.MTParking.Bussiness.IBusiness
{
    public interface IExecuteOnDemandQuotePaymentBusiness
    {
        Task<PWExecuteOnDemandQuotePaymentCustomerResponseAppDto> ExecuteOnDemandQuotePaymentAsync(PWExecuteOnDemandQuotePaymentCustomerRequestAppDto model);
    }
}
