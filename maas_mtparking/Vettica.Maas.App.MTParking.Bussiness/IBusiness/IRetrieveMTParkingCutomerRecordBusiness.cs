using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.MTParking.Bussiness.IBusiness
{
    public interface IRetrieveMTParkingCutomerRecordBusiness
    {
        Task<RetrieveMTParkingCustomerRecordAppResponseDto> RetrieveMTParkingCutomerRecordBusinessAsync(string cognitoUserId);
    }
}
