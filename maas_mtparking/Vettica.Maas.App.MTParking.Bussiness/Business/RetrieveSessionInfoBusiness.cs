using AutoMapper;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Common.Application;
using Vettica.Maas.App.MTParking.Constants.ConfigSectionClass;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class RetrieveSessionInfoBusiness : IRetrieveSessionInfoBusiness
    {
        private readonly IMapper _mapper;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IOptions<MTBusinessVariablesSettings> _mtBusinessVariablesSettings;
        public RetrieveSessionInfoBusiness(IMapper mapper,
                                           IAplicationRepository aplicationRepository,
                                           IOptions<MTBusinessVariablesSettings> mtBusinessVariablesSettings)
        {
            this._mapper = mapper;
            this._aplicationRepository = aplicationRepository;
            this._mtBusinessVariablesSettings = mtBusinessVariablesSettings;
        }


        public async Task<RetrieveSessionInfoResponseDto> RetrieveSessionInfoBusinessAsync(RetrieveSessionInfoRequestDto model)
        {
            if (model == null || model.data == null || !model.data.Any())
                return SetResponse(400, false, "Solicitud invalida", null);

            var lstSessions = new List<RetrieveSessionInfoResponse>();

            foreach (var item in model.data)
            {
                var singleSession = await GetMTParkingEndedSessions(item.maasAppId, item.maasAppIdParent);
                if (singleSession != null)
                    lstSessions.Add(await MapSession(singleSession, item.maasAppId, item.maasAppIdParent));
                else
                    lstSessions.Add(MapNotFound(item.maasAppId, item.maasAppIdParent));
            }


            return SetResponse(200, true, "Success", lstSessions);
        }

        #region METODOS_PRIVADOS

        private async Task<MTParkingCreateSession> GetMTParkingCreateSessions(string sessionId)
        {
            Expression<Func<MTParkingCreateSession, bool>> ex = e => e.SessionId == sessionId;
            var session =  await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            return session;

        }
        private async Task<MTParkingEndedSession> GetMTParkingEndedSessions(string maasAppId, string? maasAppIdParent)
        {
            var session = new MTParkingEndedSession();
            Expression<Func<MTParkingEndedSession, bool>> ex = e => e.MaasAppId == maasAppId;
            session =  await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            if (session == null && !string.IsNullOrEmpty(maasAppIdParent))
            {
                ex = e => e.MaasAppId == maasAppIdParent;
                session =  await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            }

            return session;
        }

        private async Task<RetrieveSessionInfoResponse> MapSession(MTParkingEndedSession session, string maasAppId, string? maasAppIdParent)
        {
            var item = this._mapper.Map<RetrieveSessionInfoResponse>(session);
            var createSession = await GetMTParkingCreateSessions(session.SessionId);

            var valorTotalServicio = session.AmountDue - session.AmountPaid;
            var valorComision = CalcularComision(valorTotalServicio);
            var valorServicio = valorTotalServicio - valorComision;

            item.totalAmount  = valorTotalServicio;
            item.amountBase   = valorServicio;
            item.commission   = valorComision;
            item.createDate = createSession?.ActualStart ?? item.createDate;
            item.placeName = createSession?.PlaceName ?? item.placeName;

            item.details = new Details
            {
                maasAppId = maasAppId,
                maasAppIdParent = maasAppIdParent,
                code = 200
            };

            return item;
        }

        public RetrieveSessionInfoResponse MapNotFound(string maasAppId, string? maasAppIdParent) 
        {
            return new RetrieveSessionInfoResponse
            {
                   details = new Details
                   {
                       maasAppId = maasAppId,
                       maasAppIdParent = maasAppIdParent,
                       code = 404
                   }
            };
        }

        private RetrieveSessionInfoResponseDto SetResponse(int httpCode,
                                                           bool statusRequest,
                                                           string moreInformation,
                                                           List<RetrieveSessionInfoResponse> data = null)
        {
            return new RetrieveSessionInfoResponseDto
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                moreInformation = moreInformation,
                data = data
            };
        }

        private decimal CalcularComision(decimal valorTotalServicio)
        {
            return Utilities.CalcularComisionDesdeTotal(valorTotalServicio,
                                                        this._mtBusinessVariablesSettings.Value.IntermediateAmount,
                                                        this._mtBusinessVariablesSettings.Value.MaxCommission,
                                                        this._mtBusinessVariablesSettings.Value.MinCommission,
                                                        this._mtBusinessVariablesSettings.Value.IvaPorcent,
                                                        this._mtBusinessVariablesSettings.Value.PorcentFactorCommission,
                                                        this._mtBusinessVariablesSettings.Value.PorcentOnDemandPayment);
        }


        #endregion
    }
}
