using AutoMapper;
using Microsoft.AspNetCore.Http;
using System.Linq.Expressions;
using System.Security.Claims;
using Vettica.Maas.App.MTParking.Bussiness.IBusiness;
using Vettica.Maas.App.MTParking.Common.Application;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;

namespace Vettica.Maas.App.MTParking.Bussiness.Business
{
    public class SessionInvoiceNotificationBusiness : ISessionInvoiceNotificationBusiness
    {
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IRetrieveNameAllyApiKey _retrieveNameAllyApiKey;
        private readonly IRetrievePaymentCheckBusiness _retrievePaymentCheckBusiness;

        public SessionInvoiceNotificationBusiness(IMapper mapper,
                                                  IHttpContextAccessor httpContextAccessor,
                                                  IAplicationRepository aplicationRepository,
                                                  IRetrieveNameAllyApiKey retrieveNameAllyApiKey,
                                                  IRetrievePaymentCheckBusiness retrievePaymentCheckBusiness)
        {
            this._mapper = mapper;
            this._httpContextAccessor = httpContextAccessor;
            this._aplicationRepository = aplicationRepository;
            this._retrieveNameAllyApiKey = retrieveNameAllyApiKey;
            this._retrievePaymentCheckBusiness = retrievePaymentCheckBusiness;
        }

        public async Task<CommonPropertyResponseDto> SessionInvoiceNotificationBusinessAsync(SessionInvoiceNotificationRequestDto model)
        {
            var api_key = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var ally = this._retrieveNameAllyApiKey.GetApiKeyNameAlly(api_key);

            var entity = this._mapper.Map<MTParkingSessionInvoiceNotification>(model);
            entity.Ally = ally;

            var validateSessionInvoiceNotification = await ValidateSessionInvoiceNotification(model, ally);
            if (validateSessionInvoiceNotification.httpCode != 200)
                return validateSessionInvoiceNotification;

            if (ally == "MITTE")
                entity.SessionId = await RetrievePaymentCheck(entity.AssignedRightId);

            await this._aplicationRepository.InsertAsync(entity);

            return SetCommonPropertyResponse(200, true);
        }

        #region METODOS_PRIVADOS


        private async Task<CommonPropertyResponseDto>ValidateSessionInvoiceNotification(SessionInvoiceNotificationRequestDto model,string ally)
        {
            Expression<Func<MTParkingCreateSession, bool>> ez = e => e.SessionId == model.sessionId && e.Ally == ally;
            var session = await this._aplicationRepository.GetFirstOrDefaultAsync(ez);
            if (session == null)
                return SetCommonPropertyResponse(404, false, "The session not exists");
            else if (!session.EndedSession)
                return SetCommonPropertyResponse(422, false, "The session has not been notified as close");

            Expression<Func<MTParkingSessionInvoiceNotification, bool>> ex = e => e.SessionId == model.sessionId &&
                                                                                  e.AssignedRightId == model.assignedRightId &&
                                                                                  e.Ally == ally;
            var sessionInvoiceNotification = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            if (sessionInvoiceNotification != null)
                return SetCommonPropertyResponse(422, false, "The invoice has already been notified");

            return SetCommonPropertyResponse(200, true);
        }

        private async Task<string?> RetrievePaymentCheck(string assignedRightId)
        {
            var response = await this._retrievePaymentCheckBusiness.RetrievePaymentCheckBusinessAsync(assignedRightId);

            if (response.httpCode >= 200 && response.httpCode <= 299 && response.data != null)
                return GetSessionIdByAssignedRightId(response.data, assignedRightId);

            return null;
        }

        public static string? GetSessionIdByAssignedRightId(RetrievePaymentCheckResponse model, string assignedRightId)
        {
            return model.segments.FirstOrDefault(s => s.assignedRightId == assignedRightId)?.
                                                     sessionId ??
                                                     model.segments[0].sessionId;
        }

        private CommonPropertyResponseDto SetCommonPropertyResponse(int code, bool status, string message = "")
        {
            return new CommonPropertyResponseDto
            {
                httpCode = code,
                statusRequest = status,
                moreInformation = message
            };
        }

        #endregion
    }
}

