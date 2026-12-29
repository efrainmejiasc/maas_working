using Vettica.Maas.App.MTParking.Dtos.Response;

namespace Vettica.Maas.App.MTParking.Common.Application
{
    public class SetCommonPropertyResponse
    {
        public static T SetClassResponse<T>(T response,
                                            bool statusRequest,
                                            int httpCode,
                                            string moreInformation) where T : CommonPropertyResponseDto
        {
            response.statusRequest = statusRequest;
            response.httpCode = httpCode;
            response.moreInformation = moreInformation;

            return response;
        }
    }
}
