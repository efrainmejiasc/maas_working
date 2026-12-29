using Vettica.Maas.App.BankCo.Dtos.Application.Response;

namespace Vettica.Maas.App.BankCo.Common.Utilities
{
    public class SetGenericResponse
    {
        public static GenericResponseDto SetGenericResponseDto(int errorCode, 
                                                               string mensaje, 
                                                               bool ok, 
                                                               string httpCode = "", 
                                                               string httpMessage = "" , 
                                                               string moreInformation = "",
                                                               int id = 0,
                                                               string track = "")
                                                              
        {
            return new GenericResponseDto()
            {
                Id = id,
                ErrorCode = errorCode,
                Ok = ok,
                Mensaje = mensaje,
                HttpCode = httpCode,
                HttpMessage = httpMessage,
                MoreInformation = moreInformation,
                Track = track,
            };
        }
    }
}
 