using Vettica.Maas.App.BankCo.Dtos.BankColombiaDtos.Response;
using Vettica.Maas.App.BankCo.Infrastructure.Interfaces.Base;

namespace Vettica.Maas.App.BankCo.Infrastructure.Interfaces
{
    public interface IBankColombiaHttpRequestService : IService
    {
        Task<T> GetBankColombiaApiResponseWithHeaders<T>(string url, string access_token, string scope_header = "", string ip = "", string firmwareMobile = "") where T : CommonPropertyResponseDto;

        //Task<T> GetBankColombiaApiResponse<T>(string url, string access_token, string scope_header = "", string ip = "", string firmwareMobile = "") where T : CommonPropertyResponseDto;
        Task<T> PostBankColombiaApply<T>(string url, string access_token, string json_content, string scope_header = "", string ip = "", string firmwareMobile = "",string documentNumber = "") where T : CommonPropertyStrResponseDto;
        Task<T> PostBankColombiaApiResponse<T>(string url, string access_token, string json_content, string scope_header = "", string ip = "", string firmwareMobile = "", string documentNumber = "",
                                                                                                                                                                           string operatingSystem = "",
                                                                                                                                                                           string deviceModel = "",
                                                                                                                                                                           string osVersion = "",
                                                                                                                                                                           string operator1 = "") where T : CommonPropertyResponseDto;
    }
}
