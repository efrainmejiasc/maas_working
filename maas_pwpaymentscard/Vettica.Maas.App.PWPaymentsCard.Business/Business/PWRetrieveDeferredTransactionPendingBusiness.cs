using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWRetrieveDeferredTransactionPendingBusiness : IPWRetrieveDeferredTransactionPendingBusiness
    {
        private readonly IMapper _mapper;
        private readonly IAplicationRepository _aplicationRepository;
        public PWRetrieveDeferredTransactionPendingBusiness(IMapper mapper,
                                                            IAplicationRepository aplicationRepository)
        {
            this._mapper = mapper;
            this._aplicationRepository = aplicationRepository;
        }

        public async Task<RetrieveDeferredTransactionPendingResponseDto> PWRetrieveDeferredTransactionPending(string cognitoUserId, long userMaasAppId)
        {
            cognitoUserId = await GetCognitoUserId(cognitoUserId, userMaasAppId);
            if (string.IsNullOrEmpty(cognitoUserId))
                return SetResponse(404, false, "Usuario no encontrado");

            var lstDeferredTransaction = await GetDeferredTransactionPending(cognitoUserId);
            if (lstDeferredTransaction == null || lstDeferredTransaction.Count == 0)
                return SetResponse(404, false, "No se encontraron transacciones diferidas pendientes");

            var data = this._mapper.Map<List<RetrieveDeferredTransactionPendingResponse>>(lstDeferredTransaction);

            return SetResponse(200, true, $"Transacciones pendientes: {data.Count}", data);
        }

        #region METODOS_PRIVADOS

        private async Task<string> GetCognitoUserId(string cognitoUserId, long userMaasAppId)
        {
            var result = string.Empty;
            if (!string.IsNullOrEmpty(cognitoUserId))
                result = cognitoUserId;
            else if (userMaasAppId > 0)
                result = (await GetUserMaasApp(userMaasAppId))?.CognitoUserId.ToString();

            return result;

        }

        private async Task<UserMaasApp> GetUserMaasApp(long userMaasAppId)
        {
            Expression<Func<UserMaasApp, bool>> exn = e => e.PkUserId == userMaasAppId && e.IsEnable;
            var objUserMaasApp = await _aplicationRepository.GetLastFirstOrDefaultAsync(exn);
            return objUserMaasApp;

        }

        private async Task<List<PWDeferredTransaction>> GetDeferredTransactionPending(string cognitoUserId)
        {
            Expression<Func<PWDeferredTransaction, bool>> query = x =>
                x.CognitoUserId == cognitoUserId &&
                !x.DirectCancel &&
                (
                    // CASO 1: Si NO tiene Parent, forzamos que sea ERROR
                    (string.IsNullOrEmpty(x.MaasAppIdParent) && x.Status.Contains("ERROR_CONFIRMED")) ||

                    // CASO 2: Si SÍ tiene Parent, permitimos los estados específicos
                    (!string.IsNullOrEmpty(x.MaasAppIdParent) &&
                        (x.Status.Contains("REFUSED") ||
                         x.Status.Contains("ERROR_CANCELED") ||
                         x.Status.Contains("ERROR_CONFIRMED") ||
                         x.Status.Contains("ERROR_CREATE_TRANSACTION") ||
                         x.Status.Contains("ERROR_CREATE_ORDER") ||
                         x.Status.Contains("ERROR_EXECUTE_ORDER")
                         ))
                );

            var lst = await _aplicationRepository.GetToListAsync(query);

            return (lst ?? new List<PWDeferredTransaction>())
                .OrderBy(x => x.CreateDate)
                .ToList();
        }

        private static RetrieveDeferredTransactionPendingResponseDto SetResponse(int httpCode,
                                                                                 bool statusRequest,
                                                                                 string moreInformation,
                                                                                 List<RetrieveDeferredTransactionPendingResponse> data = null)
        {
            var response = new RetrieveDeferredTransactionPendingResponseDto
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                moreInformation = moreInformation,
                data = data
            };

            return response;
        }

        #endregion
    }
}