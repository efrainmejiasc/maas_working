using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PsePayments.Core.Constants;
using Vettica.Maas.App.PsePayments.Core.DTOs.Response;
using Vettica.Maas.App.PsePayments.Core.Interfaces;
using Vettica.Maas.App.PsePayments.Core.Interfaces.PWService;

namespace Vettica.Maas.App.Application
{
    public class PWListBankBusiness : IPWListBankBusiness
    {
        private readonly PWEndPointUrlSettings _pWEndPointUrlSettings;
        private readonly IPWHttpService _pWHttpService;
        private readonly ILogger<PWListBankBusiness> _logger;
        public PWListBankBusiness(PWEndPointUrlSettings pWEndPointUrlSettings,
                                          IPWHttpService pWHttpService,
                             ILogger<PWListBankBusiness> logger)
        {
            _pWEndPointUrlSettings = pWEndPointUrlSettings;
            _pWHttpService = pWHttpService;
            _logger = logger;
        }

        public async Task<BankListResponseDto> GetBankListAsync()
        {
            var listBankResponse = await _pWHttpService
                .GetHttpRequestApi<BankListResponseDto>(_pWEndPointUrlSettings.BankListPSE);

            // Siempre inicializamos la lista para evitar nulls en el controlador
            listBankResponse.Bancos ??= new List<BancoDto>();

            // Validamos si el httpCode indica éxito
            if (listBankResponse.httpCode is >= 200 and <= 299)
            {
                if (!string.IsNullOrWhiteSpace(listBankResponse.objJson))
                {
                    try
                    {
                        listBankResponse.Bancos = JsonConvert.DeserializeObject<List<BancoDto>>(listBankResponse.objJson)
                                                  ?? new List<BancoDto>();
                    }
                    catch (JsonException ex)
                    {
                        // Log del error con contexto del JSON
                        _logger.LogError(ex,
                            "Error al deserializar la lista de bancos. Json recibido: {Json}",
                            listBankResponse.objJson);

                        listBankResponse.Bancos = new List<BancoDto>();
                        listBankResponse.httpMessage = "Error al procesar la respuesta de la lista de bancos.";
                        listBankResponse.statusRequest = false;
                    }
                }
            }
            else
            {
                // Si la API respondió con error, aseguramos un mensaje claro
                listBankResponse.httpMessage ??=
                    $"Error en la llamada a BankList API. Código HTTP: {listBankResponse.httpCode}";
                listBankResponse.statusRequest = false;
            }

            return listBankResponse;
        }
    }
}
