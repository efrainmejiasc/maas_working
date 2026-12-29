using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.RoutePlanner.Common.Application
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
