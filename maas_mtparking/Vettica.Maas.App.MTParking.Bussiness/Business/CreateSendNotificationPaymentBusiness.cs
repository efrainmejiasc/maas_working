using AutoMapper;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Bussiness.MapperProfile;
using Vettica.Maas.App.MTParking.Common.Application;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.Models;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Data.Repositories;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class CreateSendNotificationPaymentBusiness : ICreateSendNotificationPaymentBusiness
    {
        private readonly IMapper _mapper;
        private readonly IMapperExplicit _mapperExplicit;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IParkingSessionRepository _parkingSessionRepository;
        private readonly ISendNotificationPaymentBusiness _sendNotificationPaymentBusiness;
        private readonly IOptions<MTBusinessVariablesSettings> _mtBusinessVariablesSettings;
        public CreateSendNotificationPaymentBusiness(IMapper mapper,
                                                     IMapperExplicit mapperExplicit,
                                                     IAplicationRepository aplicationRepository,
                                                     IParkingSessionRepository parkingSessionRepository,
                                                     ISendNotificationPaymentBusiness sendNotificationPaymentBusiness,
                                                     IOptions<MTBusinessVariablesSettings> mtBusinessVariablesSettings)
        {
            this._mapper = mapper;
            this._mapperExplicit = mapperExplicit;
            this._aplicationRepository = aplicationRepository;
            this._parkingSessionRepository = parkingSessionRepository;
            this._sendNotificationPaymentBusiness = sendNotificationPaymentBusiness;
            this._mtBusinessVariablesSettings = mtBusinessVariablesSettings;
        }


        public async Task<SendNotificationPaymentOnDemandResponseDto> CreateSendNotificationPaymentBusinessAsync(SendNotificationPaymentOnDemandRequestDto model)
        {
            var infoSessionNotificationPayment = await this._parkingSessionRepository.InfoSendNotificationPaymentRequestAsync(model.maasAppId);
            if (infoSessionNotificationPayment == null)
                return SetResponse(404, false, "Sesion no encontrada");

            infoSessionNotificationPayment = CalculateAmounts(infoSessionNotificationPayment);
            var requestModel = this._mapperExplicit.CreateSendNotificationPaymentRequestDto(infoSessionNotificationPayment);
            var sendNotificationPaymentResponse = await this._sendNotificationPaymentBusiness.SendNotificationPaymentBusinessAsync(infoSessionNotificationPayment.ally, model.maasAppId, requestModel);

            return SetResponse(sendNotificationPaymentResponse.httpCode, 
                               sendNotificationPaymentResponse.statusRequest, 
                               sendNotificationPaymentResponse.moreInformation,
                               infoSessionNotificationPayment.sessionId,
                               infoSessionNotificationPayment.ally);
        }

        private SendNotificationPaymentOnDemandResponseDto SetResponse(int httpCode,
                                                                       bool statusRequest,
                                                                       string moreInformation,
                                                                       string sessionId = null,
                                                                       string ally = null)
        {
            return new SendNotificationPaymentOnDemandResponseDto
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                moreInformation = moreInformation,
                data = new SendNotificationPaymentOnDemandResponse
                {
                    sessionId = sessionId,
                    ally = ally
                }
            };
        }

        private InfoSendNotificationPaymentModel CalculateAmounts(InfoSendNotificationPaymentModel model)
        {
            model.amount1 =  model.totalAmount - Convert.ToDouble(CalcularComisionDesdeTotal(Convert.ToDecimal(model.totalAmount)));
            model.amount2 = Convert.ToDouble(CalcularComision(Convert.ToDecimal(model.amount1)));
            return model;
        }

        private int CalcularComision(decimal amount)
        {
            return Utilities.CalcularComision(amount,
                                              this._mtBusinessVariablesSettings.Value.IntermediateAmount,
                                              this._mtBusinessVariablesSettings.Value.MaxCommission,
                                              this._mtBusinessVariablesSettings.Value.MinCommission,
                                              this._mtBusinessVariablesSettings.Value.IvaPorcent,
                                              this._mtBusinessVariablesSettings.Value.PorcentOnDemandPayment);
        }

        private decimal CalcularComisionDesdeTotal(decimal valorTotalServicio)
        {
            return Utilities.CalcularComisionDesdeTotal(valorTotalServicio,
                                                        this._mtBusinessVariablesSettings.Value.IntermediateAmount,
                                                        this._mtBusinessVariablesSettings.Value.MaxCommission,
                                                        this._mtBusinessVariablesSettings.Value.MinCommission,
                                                        this._mtBusinessVariablesSettings.Value.IvaPorcent,
                                                        this._mtBusinessVariablesSettings.Value.PorcentFactorCommission,
                                                        this._mtBusinessVariablesSettings.Value.PorcentOnDemandPayment);
        }

    }
}
