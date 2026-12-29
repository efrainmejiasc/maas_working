using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;


namespace Vettica.Maas.App.PWPaymentsCard.Common.Application
{
    public class SetCommonPropertyResponse
    {
        public static T SetClassResponse<T>(T response, bool statusRequest, int httpCode, string httpMessage, string moreInformation) where T : CommonPropertyResponseDto
        {
            response.statusRequest = statusRequest;
            response.httpCode = httpCode;
            response.httpMessage = httpMessage;
            response.moreInformation = moreInformation;

            return response;
        }


    }
}
