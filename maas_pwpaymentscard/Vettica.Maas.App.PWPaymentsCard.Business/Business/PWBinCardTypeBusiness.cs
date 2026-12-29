using AutoMapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWBinCardTypeBusiness : IPWBinCardTypeBusiness
    {
        private readonly PWAuthSettings _pwAuthSettings;
        private readonly PWEndPointUrlSettings _endPointUrlSettings;
        private readonly IPWHttpRequestService _pwHttpRequestservice;

        public PWBinCardTypeBusiness(PWAuthSettings pwAuthSettings,
                                     PWEndPointUrlSettings endPointUrlSettings,
                                     IPWHttpRequestService _pwHttpRequestservice)
        {
            this._pwAuthSettings = pwAuthSettings;
            this._endPointUrlSettings = endPointUrlSettings;
            this._pwHttpRequestservice = _pwHttpRequestservice;
        }


        public async Task<PWBinCardTypeResponseDto> BinCardTypeAsync(string bin)
        {
            var first_six = FirstSixCharacter(bin);
            if (string.IsNullOrEmpty(first_six))
                return SetResponse(422, false, "El bin debe contener 6 caracteres minimos");

            var identification_number = ConvertStrFirstSixToNumeric(first_six);
            if (identification_number == 0)
                return SetResponse(422, false, "Formato invalido para BIN");

            var terminalId = Convert.ToInt32(this._pwAuthSettings.TerminalIdCabify);
            var modelRequest = new PWBinCardTypeRequestDto
            {
                bin = identification_number,
                terminalId = terminalId
            };

            var objResponse = await this._pwHttpRequestservice.PostHttpRequestApiTc<PWBinCardTypeRequestDto,
                                                                                    PWBinCardTypeResponseDto>
                                                                                    (this._endPointUrlSettings.BinCardType,
                                                                                     modelRequest);
            if (objResponse.httpCode >= 200 && objResponse.httpCode <= 299)
            {
                var response = JsonConvert.DeserializeObject<BinCardTypeResponse>(objResponse.objJson);
                if (IsSameBin(modelRequest.bin, response.bin))
                    objResponse.data = response;
                else
                    return SetResponse(422, false, "El bin de la respuesta no coincide con el bin de la solicitud");
            }

            return objResponse;
        }

        #region METODOS_PRIVADOS

        private string FirstSixCharacter(string str_bin)
        {
            if (string.IsNullOrEmpty(str_bin))
                return string.Empty;

            str_bin = str_bin.Trim();

            return str_bin.Length < 6 ? string.Empty : str_bin.Substring(0, 6);
        }

        private int ConvertStrFirstSixToNumeric(string first_six)
        {
            if (int.TryParse(first_six, out int valor))
                return valor;

            return 0;
        }

        private bool IsSameBin(int binRequest, int binResponse)
        {
            return binRequest == binResponse;
        }

        private PWBinCardTypeResponseDto SetResponse(int httpCode,
                                                     bool statusRequest,
                                                     string moreInformation,
                                                     BinCardTypeResponse data = null)
        {
            return new PWBinCardTypeResponseDto()
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                moreInformation = moreInformation,
                data = data
            };
        }

        #endregion


    }
}
