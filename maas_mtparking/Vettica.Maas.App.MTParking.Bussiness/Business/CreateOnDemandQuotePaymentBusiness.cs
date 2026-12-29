using AutoMapper;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Request;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response;
using Vettica.Maas.App.MTParking.Infrastructure.IServices;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class CreateOnDemandQuotePaymentBusiness : ICreateOnDemandQuotePaymentBusiness
    {
        private readonly IMapper _mapper;
        private readonly MTEndPointUrlSettings _mtEndPointUrlSettings;
        private readonly IMTHttpRequestService _mtHttpRequestService;
        private readonly IAplicationRepository _aplicationRepository;
        public CreateOnDemandQuotePaymentBusiness(IMapper mapper,
                                                  IMTHttpRequestService mtHttpRequestService,
                                                  MTEndPointUrlSettings mtEndPointUrlSettings,
                                                  IAplicationRepository aplicationRepository)
        {
            this._mapper = mapper;
            this._mtHttpRequestService = mtHttpRequestService;
            this._mtEndPointUrlSettings = mtEndPointUrlSettings;
            this._aplicationRepository = aplicationRepository;
        }

        public async Task<CreateOnDemandQuotePaymentResponseDto> CreateOnDemandQuotePaymentAsync(CreateOnDemandQuotePaymentRequestAppDto model)
        {
            var request = this._mapper.Map<CreateOnDemandQuotePaymentRequestDto>(model);
            request.issuanceTime = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");

            var response = await this._mtHttpRequestService.PostHttpRequestApiParking<CreateOnDemandQuotePaymentRequestDto,
                                                                                      CreateOnDemandQuotePaymentResponseDto>
                                                                                      (this._mtEndPointUrlSettings.UrlBase +
                                                                                      this._mtEndPointUrlSettings.CreateOnDemandQuotePayment +
                                                                                      model.quoteId,
                                                                                      request);

            var paymentOnDemandQuote = SetPaymentOnDemandQuote(model, response.httpCode, response.moreInformation, request.issuanceTime);
            await this._aplicationRepository.InsertAsync(paymentOnDemandQuote);

            return response;
        }


        private MTPaymentOnDemandQuote SetPaymentOnDemandQuote(CreateOnDemandQuotePaymentRequestAppDto model, int httpCode, string description, string issuanceTime)
        {
            return new MTPaymentOnDemandQuote
            {
                CognitoUserId = model.cognitoUserId,
                PlaceId = model.placeId,
                QuoteId = model.quoteId,
                IssuanceTime = issuanceTime,
                CustomerId = model.customerId,
                SessionId = model.sessionId,
                MaasAppId = model.payment.transactionId,
                CredentialType = model.credentials.type,
                LocalIdentifier = model.credentials.localIdentifier,
                Currency = model.payment.currency,
                PaymentType1 = model.payment.paymentLine[0].type,
                PaymentAmount1 = model.payment.paymentLine[0].amount,
                PaymentType2 = model.payment.paymentLine[1].type,
                PaymentAmount2 = model.payment.paymentLine[1].amount,
                TaxIncluded = model.payment.taxIncluded,
                HttpResponseCode = httpCode,
                ResponseDescription = description,
                CreateDate = DateTime.Now
            };
        }

    }
}



//Create On-Demand via Quote

//Este proceso permite registrar un pago para una actividad de estacionamiento utilizando una cotización que contiene el precio del servicio para un período específico entre dos fechas y horas.
//Parámetros:

//    quoteId(string): (Requerido)La cotización que se usa para calcular el monto base del estacionamiento.

//    externalId (string): Identificación de la transacción en el sistema del emisor.

//    issuanceTime (string): (Requerido)La fecha y hora en la que se realiza la compra.

//    credentials (array): Conjunto de pruebas de identificación del usuario y/o vehículo, como:
//        localIdentifier(string): Valor libre del credencial.
//        type (enum): Tipo de credencial (placa, ticket, e-ticket, código de barras, bluetooth, permiso, código QR).

//    payment (object): (Requerido)Información necesaria para registrar el pago:
//        transactionId(number): (Requerido)Identificación de la transacción proporcionada al usuario.
//        receipt (object): Comprobante de pago en formato BASE64.
//        currency (string): (Requerido)Moneda en formato de 3 letras (por ejemplo, USD).
//        taxIncluded (boolean): (Requerido)Indica si el monto incluye el impuesto.
//        paymentLine (object): (Requerido)Detalle de los elementos de pago, que incluyen:
//        type(enum): Tipo de monto (base, recargo, comisión, descuento, impuesto, propina).
//        code (enum): Código que detalla el tipo de cargo, como recargos o impuestos.
//        amount (number): Monto asociado con esta línea.
//        details (object): Detalles adicionales de las tarifas aplicadas.

//Este proceso es útil para gestionar y registrar pagos de estacionamiento de manera eficiente, utilizando una cotización previa para calcular los costos.
