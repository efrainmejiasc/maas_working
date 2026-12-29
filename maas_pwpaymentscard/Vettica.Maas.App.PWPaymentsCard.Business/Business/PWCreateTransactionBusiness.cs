using AutoMapper;
using Newtonsoft.Json;
using System.Linq.Expressions;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;
using Vettica.Maas.App.PWPaymentsCard.Infrastructure.IServices;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWCreateTransactionBusiness : IPWCreateTransactionBusiness
    {
        private readonly PWEndPointUrlSettings _endPointUrlSettings;
        private readonly IPWHttpRequestService _pwHttpRequestservice;
        private readonly PWAuthSettings _pwAuthSettings;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly IMapper _mapper;
        public PWCreateTransactionBusiness(IPWHttpRequestService pwHttpRequestservice,
                                           PWEndPointUrlSettings endPointUrlSettings,
                                           PWAuthSettings pwAuthSettings,
                                           IAplicationRepository aplicationRepository,
                                           IMapper mapper)
        {
            this._pwHttpRequestservice = pwHttpRequestservice;
            this._endPointUrlSettings = endPointUrlSettings;
            this._pwAuthSettings = pwAuthSettings;
            this._aplicationRepository = aplicationRepository;
            this._mapper = mapper;
        }
        public async Task<CreateTransactionResponseDto> CreateTransactionBusinessAsync(CreateTransactionRequestDto model)
        {
            model.moduleName = model.external_order == "Add card" ? "TokenizeCard" : model.moduleName;

            var resultObjCreateTransaction = new PWCreateTransactionResponseDto();
            if (string.IsNullOrEmpty(model.amount) || Convert.ToDecimal(model.amount) == 0)
            {
                resultObjCreateTransaction.httpCode = 422;
                resultObjCreateTransaction.statusRequest = false;
                resultObjCreateTransaction.moreInformation = "El monto de la transaccion debe ser mayor a cero";
                return this._mapper.Map<CreateTransactionResponseDto>(resultObjCreateTransaction);
            }

            var modelRequest = this._mapper.Map<PWCreateTransactionRequestDto>(model);
            modelRequest.form_id = GetFormId(model.moduleName);
            modelRequest.terminal_id = GetTerminalId(model.moduleName);
            modelRequest.additionalData =  model.external_order == "Add card" ? "TokenizeCard" : !string.IsNullOrEmpty(model.moduleName) ? model.moduleName : modelRequest.additionalData;
            var maasAppId = string.Empty;

            if (!string.IsNullOrEmpty(model.internal_procces)) //Para cualquier proceso que desee conservar el model.MaasAppId
                maasAppId = model.external_order;
            else if (string.IsNullOrEmpty(model.internal_procces))
                maasAppId = modelRequest.external_order;

            model.external_order = string.Empty;
            model.external_order = (model.external_order == "Add card" || string.IsNullOrEmpty(model.external_order)) ?
                                    Guid.NewGuid().ToString().Replace("-", "") :
                                    model.external_order;

            modelRequest.external_order = model.external_order;

            Expression<Func<PWTransaction, bool>> ex = e => e.Order == model.external_order;
            var exitsTransaction = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            if (exitsTransaction != null)
            {
                resultObjCreateTransaction.httpCode = 422;
                resultObjCreateTransaction.statusRequest = false;
                resultObjCreateTransaction.moreInformation = "Ya existe una external_order: " + model.external_order;
                return this._mapper.Map<CreateTransactionResponseDto>(resultObjCreateTransaction);
            }

            var validationHash = string.Empty;
            var objCreateTransaction = await this._pwHttpRequestservice.PostHttpRequestApiTc<PWCreateTransactionRequestDto,
                                                                                             PWCreateTransactionResponseDto>
                                                                                             (this._endPointUrlSettings.CreateTransaction,
                                                                                              modelRequest,
                                                                                              model.cognitoUserId);

            if (objCreateTransaction.httpCode >= 200 && objCreateTransaction.httpCode <= 299)
            {
                if (!string.IsNullOrEmpty(objCreateTransaction.objJson))
                {
                    resultObjCreateTransaction = JsonConvert.DeserializeObject<PWCreateTransactionResponseDto>(objCreateTransaction.objJson);
                    resultObjCreateTransaction.httpCode = objCreateTransaction.httpCode;
                    resultObjCreateTransaction.statusRequest = objCreateTransaction.statusRequest;

                    if (resultObjCreateTransaction.data != null)
                    {
                        if (!string.IsNullOrEmpty(resultObjCreateTransaction.data.jsonresponse))
                        {
                            resultObjCreateTransaction.dataInternal = JsonConvert.DeserializeObject<DataInternalCreateTransactionResponse>(objCreateTransaction.data.jsonresponse);
                            validationHash = resultObjCreateTransaction.dataInternal.validation_hash;
                        }
                    }
                    else
                        resultObjCreateTransaction.moreInformation = objCreateTransaction.objJson.Length <= 200 ? objCreateTransaction.objJson : string.Empty;
                }
                else
                    resultObjCreateTransaction.moreInformation = "Payments Way respondio OK, pero sin datos";


                var transaccion = SetPWTransactionDB(modelRequest,
                                                     resultObjCreateTransaction.data.id,
                                                     resultObjCreateTransaction.status,
                                                     maasAppId,
                                                     validationHash,
                                                     model.cognitoUserId,
                                                     model.additionalData,
                                                     model.moduleName);

                await this._aplicationRepository.InsertAsync(transaccion);
                await UpdatePWDeferredTransactionAsync(maasAppId, objCreateTransaction.httpCode, resultObjCreateTransaction.data.idstatus.nombre, model.moduleName);
            }
            else
            {
                await UpdatePWDeferredTransactionAsync(maasAppId, objCreateTransaction.httpCode, "FAILED", model.moduleName);
                return this._mapper.Map<CreateTransactionResponseDto>(objCreateTransaction);
            }


            var transaction = this._mapper.Map<CreateTransactionResponseDto>(resultObjCreateTransaction);
            transaction.data.maasAppId = maasAppId;
            return transaction;
        }


        #region METODOS_PRIVADOS

        private PWTransaction SetPWTransactionDB(PWCreateTransactionRequestDto x,
                                                 string pwId,
                                                 bool pwResponseStatus,
                                                 string maasAppId,
                                                 string pwValidationHash,
                                                 string cognitoUserId,
                                                 string additionalData,
                                                 string moduleName)
        {
            var transaction = new PWTransaction()
            {
                PwResponsePersonId = x.idperson,
                Order = x.external_order,
                MaasAppId = maasAppId,
                Amount = Math.Ceiling(Convert.ToDecimal(x.amount)),
                CurrencyCode = x.currencycode,
                AdditionalData = maasAppId == "Add card" ? "TokenizeCard" : (string.IsNullOrEmpty(moduleName) ? "No suministrado" : moduleName),
                CreateDate = Utilities.TimeColombia(),
                Ip = x.ip,
                PwResponseTransactionId = pwId,
                PwResponseStatus = pwResponseStatus,
                PwResponseValidationHash = pwValidationHash,
                CognitoUserId = cognitoUserId,
                ModuleName = string.IsNullOrEmpty(moduleName) ? "Generic" : moduleName,
            };

            return transaction;
        }

        private async Task<PWDeferredTransaction> UpdatePWDeferredTransactionAsync(string maasAppid, int httpCode, string status, string moduleName)
        {
            if (string.IsNullOrEmpty(moduleName))
                return null;

            if (moduleName.ToLower() != "cabify" && moduleName.ToLower() != "parking")
                return null;

            Expression<Func<PWDeferredTransaction, bool>> um = e => e.MaasAppId == maasAppid;
            var pwDeferredTransaction = await _aplicationRepository.GetFirstOrDefaultAsync(um);
            if (pwDeferredTransaction != null)
            {
                if (httpCode >= 400 || status.ToUpper().Trim() != "CREADA")
                {
                    pwDeferredTransaction.Status = PaymentWorkflowStatus.ERROR_CREATE_TRANSACTION.ToString() + "_" + httpCode.ToString();
                    return await this._aplicationRepository.UpdateEntityNotTrackingAsync(pwDeferredTransaction);
                }
            }

            return null;
        }

        public int GetFormId(string moduleName)
        {
            return this._pwAuthSettings.FormIdCabify;
        }


        public int GetTerminalId(string moduleName)
        {
            return this._pwAuthSettings.TerminalIdCabify;
        }

        #endregion

    }
}
