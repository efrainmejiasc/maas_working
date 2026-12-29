using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Business.IAwsBusiness;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Request;

namespace Vettica.Maas.App.PWPaymentsCard.Business.Business
{
    public class PWWorkFlowDirectBusiness : IPWWorkFlowDirectBusiness
    {
        private readonly IMapper _mapper;
        private readonly PWAuthSettings _pwAuthSettings;
        private readonly EnvironmentVariables _environmentVariables;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly BackGroundWorkerBusiness _backGroundWorkerBusiness;
        private readonly IPWCreateTransactionBusiness _pwCreateTransactionBusiness;
        private readonly IPWCreateOrderTcClientBusiness _pwCreateOrderTcClientBusiness;
        private readonly IPWExecuteOrderTcClientBusiness _pwExecuteOrderTcClientBusiness;
        private readonly IAppCryptographySecurityBussiness _appCryptographySecurityBussiness;

        public PWWorkFlowDirectBusiness(IMapper mapper,
                                        PWAuthSettings pwAuthSettings,
                                        EnvironmentVariables environmentVariables,
                                        IAplicationRepository aplicationRepository,
                                        BackGroundWorkerBusiness backGroundWorkerBusiness,
                                        IPWCreateTransactionBusiness pWCreateTransactionBusiness,
                                        IPWCreateOrderTcClientBusiness pwCreateOrderTcClientBusiness,
                                        IPWExecuteOrderTcClientBusiness pwExecuteOrderTcClientBusiness,
                                        IAppCryptographySecurityBussiness appCryptographySecurityBussiness)
        {
            this._mapper = mapper;
            this._pwAuthSettings = pwAuthSettings;
            this._environmentVariables = environmentVariables;
            this._aplicationRepository = aplicationRepository;
            this._backGroundWorkerBusiness = backGroundWorkerBusiness;
            this._pwCreateTransactionBusiness = pWCreateTransactionBusiness;
            this._appCryptographySecurityBussiness = appCryptographySecurityBussiness;
            this._pwCreateOrderTcClientBusiness = pwCreateOrderTcClientBusiness;
            this._pwExecuteOrderTcClientBusiness = pwExecuteOrderTcClientBusiness;
        }

        public async Task<DeferredWorkFlowResponseDto> PWDeferredWorkFlowDirectBussinessAsync(DeferredWorkFlowRequestDto model, string fromProccess = "")
        {
            var userMaasAppClient = await GetUserMaasAppAsync(model.cognitoUserId);
            if (userMaasAppClient == null)
                return SetResponse(404, false, "No existe registro UserMaasApp");

            var moduleServicio = await GetModuleServicioAsync(model.moduleName);
            if (moduleServicio == null)
                return SetResponse(404, false, "No existe el servicio: " + model.moduleName);

            var phoneNumber = await RetrievePhoneNumberAsync(model.cognitoUserId);
            model.moduleName = moduleServicio.ModuleName;
            model.amountDebit = decimal.TryParse(model.amount, out var amount) ? Math.Ceiling(amount) : 0;

            if (model.amountDebit <= 0)
                return SetResponse(422, false, "No se pueden crear ordenes AMOUNT = " + model.amount);

            var person = await GetPWPersonAsync(model.cognitoUserId);
            if (person == null)
            {
                SendSmsAsync(false, moduleServicio.ModulePaymentMethodCardId, phoneNumber, model.moduleName);
                return SetResponse(404, false, "Usuario no encontrado");
            }

            model.ip = string.IsNullOrEmpty(model.ip) ? Utilities.RandomColombiaBogotaIPv4() : model.ip;
            var maasAppId = Utilities.MaasAppIdGenerate(8);

            await CreateDeferredTransaction(model, maasAppId, PaymentWorkflowStatus.START_CREATE.ToString(), fromProccess);

            var createTransactionRequest = SetTransaction(model, person.PwResponsePersonId, maasAppId);
            var createTransactionResponse = await this._pwCreateTransactionBusiness.CreateTransactionBusinessAsync(createTransactionRequest);
            if (createTransactionResponse.httpCode >= 400)
            {
                await CreateDeferredTransaction(model, maasAppId, PaymentWorkflowStatus.ERROR_CREATE_TRANSACTION.ToString(), fromProccess);

                if (string.IsNullOrEmpty(fromProccess))
                    SendSmsAsync(false, moduleServicio.ModulePaymentMethodCardId, phoneNumber, model.moduleName);
                else
                    SendSmsAndUpdateUserStatus(false,
                                               moduleServicio.ModulePaymentMethodCardId,
                                               phoneNumber,
                                               model.moduleName,
                                               userMaasAppClient.PkUserId,
                                               true,
                                               "Error en OVER_DEFERRED_PAYMENT-Create_Transaction");

                return SetResponse(createTransactionResponse.httpCode, false, "Create_Transaction: " + createTransactionResponse.httpMessage);
            }

            var createOrderRequest = SetCreateOrder(model, createTransactionResponse.data.id);
            var createOrderResponse = await this._pwCreateOrderTcClientBusiness.CreateOrderTcClientBusinessAsync(createOrderRequest);
            if (createOrderResponse.httpCode >= 400)
            {
                await CreateDeferredTransaction(model, maasAppId, PaymentWorkflowStatus.ERROR_CREATE_ORDER.ToString(), fromProccess, createTransactionResponse.data.id);

                if (string.IsNullOrEmpty(fromProccess))
                    SendSmsAsync(false, moduleServicio.ModulePaymentMethodCardId, phoneNumber, model.moduleName);
                else
                    SendSmsAndUpdateUserStatus(false,
                                               moduleServicio.ModulePaymentMethodCardId,
                                               phoneNumber,
                                               model.moduleName,
                                               userMaasAppClient.PkUserId,
                                               true,
                                               "Error en OVER_DEFERRED_PAYMENT-Create_OrderTcClient");

                return SetResponse(createOrderResponse.httpCode, false, "Create_OrderTcClient: " + createOrderResponse.httpMessage);
            }


            Expression<Func<PWTransaction, bool>> exx = e => e.PwResponseTransactionId == createTransactionResponse.data.id;
            var objPwTransaction = await this._aplicationRepository.GetFirstOrDefaultAsync(exx);
            if (objPwTransaction == null)
            {
                if (string.IsNullOrEmpty(fromProccess))
                    SendSmsAsync(false, moduleServicio.ModulePaymentMethodCardId, phoneNumber, model.moduleName);
                else
                    SendSmsAndUpdateUserStatus(false,
                                               moduleServicio.ModulePaymentMethodCardId,
                                               phoneNumber,
                                               model.moduleName,
                                               userMaasAppClient.PkUserId,
                                               true,
                                               "Error en OVER_DEFERRED_PAYMENT-Transaccion no encontrada PWTransaction");

                return SetResponse(404, false, "Transaccion no encontrada PWTransaction");
            }

            var executeOrderRequest = SetExecuteOrder(model, createOrderResponse.data.order.uuid, Convert.ToInt32(createTransactionResponse.data.id));
            var executeOrderResponse = await this._pwExecuteOrderTcClientBusiness.ExecuteOrderTcClientBusinessAsync(executeOrderRequest);
            if (executeOrderResponse.httpCode >= 400 || (executeOrderResponse.data.code == 200 && executeOrderResponse.data.order.status.ToUpper() != "SUCCESS"))
            {
                await CreateDeferredTransaction(model, maasAppId, PaymentWorkflowStatus.ERROR_EXECUTE_ORDER.ToString(), fromProccess, createTransactionResponse.data.id);
                if (string.IsNullOrEmpty(fromProccess))
                    SendSmsAsync(false, moduleServicio.ModulePaymentMethodCardId, phoneNumber, model.moduleName);
                else
                    SendSmsAndUpdateUserStatus(false,
                                               moduleServicio.ModulePaymentMethodCardId,
                                               phoneNumber,
                                               model.moduleName,
                                               userMaasAppClient.PkUserId,
                                               true,
                                               "Error en OVER_DEFERRED_PAYMENT-Execute_OrderTcClient");

                return SetResponse(executeOrderResponse.httpCode, false, "Execute_DeferredOrder: " + executeOrderResponse.httpMessage);
            }

            model.moduleName = string.IsNullOrEmpty(model.moduleName) ? "No Definido" : model.moduleName;
            var paymentPending = await GetPendingPayment(model.cognitoUserId);
            if (!paymentPending)
                UpdateUserStatus(userMaasAppClient.PkUserId, model.moduleName, false, "No Pago pendiente");

            await CreateDeferredTransaction(model, maasAppId, PaymentWorkflowStatus.CONFIRMED.ToString(), fromProccess, objPwTransaction.PwResponseTransactionId.ToString());

            return SetResponse(200,
                                  true,
                                  "SUCCESS",
                                  model.cognitoUserId,
                                  maasAppId, objPwTransaction.PwResponseTransactionId.ToString(),
                                  executeOrderRequest.order_uuid,
                                  model.amount, model.pwCustomerCardId);
        }



        #region METODOS_PRIVADOS

        private async Task<UserMaasApp> GetUserMaasAppAsync(string cognitoUserId)
        {
            Expression<Func<UserMaasApp, bool>> ex = e => e.CognitoUserId == Guid.Parse(cognitoUserId);
            var userMaasAppClient = await this._aplicationRepository.GetLastFirstOrDefaultAsync(ex);
            return userMaasAppClient;
        }

        private async Task<ModulePaymentMethodCard> GetModuleServicioAsync(string moduleName)
        {
            Expression<Func<ModulePaymentMethodCard, bool>> ex = e => e.ModuleName.ToLower() == moduleName.ToLower() && e.Enabled;
            var moduleServicio = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            return moduleServicio;
        }

        private async Task<PWPerson> GetPWPersonAsync(string cognitoUserId)
        {
            Expression<Func<PWPerson, bool>> ex = e => e.CognitoUserId == cognitoUserId && e.Enabled;
            var person = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            return person;
        }

        private async Task<PWCustomerCard> GetPWCustomerCardAsync(string cognitoUserId, int pwCustomerCardId)
        {
            Expression<Func<PWCustomerCard, bool>> ex = e => e.CognitoUserId == cognitoUserId &&
                                                             e.PwCustomerCardId == pwCustomerCardId &&
                                                             e.Enabled;
            var customerCard = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            return customerCard;
        }

        private async Task<PWTokenizeCustomerCard> GetPWTokenizeCardAsync(string cognitoUserId, string cardLastFourNumber, string cardExpiration)
        {
            Expression<Func<PWTokenizeCustomerCard, bool>> ex = e => e.CardLastFourNumber == cardLastFourNumber &&
                                                                 e.CardExpiration == cardExpiration &&
                                                                 e.CognitoUserId == cognitoUserId;
            var tokenizeCard = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            return tokenizeCard;
        }

        private async Task<PWDeferredTransaction> UpdatePwDeferredTransaction(string cognitoUserId, string maasAppId, string transactionId)
        {
            if (string.IsNullOrEmpty(maasAppId))
                return null;

            Expression<Func<PWDeferredTransaction, bool>> ez = e => e.CognitoUserId == cognitoUserId &&
                                                                    (e.MaasAppId == maasAppId ||
                                                                     e.MaasAppIdParent == maasAppId);
            var pwDeferredTransaction = await this._aplicationRepository.GetFirstOrDefaultAsync(ez);
            if (pwDeferredTransaction != null)
            {
                pwDeferredTransaction.PwResponseTransactionId = transactionId;
            }

            return pwDeferredTransaction;
        }

        private DeferredWorkFlowResponseDto SetResponse(int httpCode,
                                                        bool status,
                                                        string description,
                                                        string cognitoUserId = "",
                                                        string maasAppId = "",
                                                        string transactionId = "",
                                                        string order_uuid = "",
                                                        string amount = "",
                                                        int pwCustomerCardId = 0)
        {
            return new DeferredWorkFlowResponseDto()
            {
                httpCode = httpCode,
                statusRequest = status,
                moreInformation = description,
                data = new DeferredWorkFlowResponse
                {
                    cognitoUserId = cognitoUserId,
                    transactionId = transactionId,
                    order_uuid = order_uuid,
                    maasAppId = maasAppId,
                    amount = amount,
                    pwCustomerCardId = pwCustomerCardId
                }
            };
        }

        private CreateTransactionRequestDto SetTransaction(DeferredWorkFlowRequestDto model, string idPerson, string maasAppId)
        {


            var transaction = new CreateTransactionRequestDto
            {
                cognitoUserId = model.cognitoUserId,
                form_id = GetFormId(model.moduleName),
                terminal_id = GetTerminalId(model.moduleName),
                idperson = idPerson,
                amount = model.amount,
                external_order = maasAppId,
                ip = model.ip,
                additionalData = model.additionalData,
                currencycode = model.currencyCode,
                internal_procces = PaymentWorkflowStatus.DEFERRED_TRANSACTION.ToString(),
                moduleName = model.moduleName,
            };

            return transaction;
        }

        private CreateOrderTcClientRequestDto SetCreateOrder(DeferredWorkFlowRequestDto model,
                                                             string idTransaction)
        {
            var createOrderRequest = new CreateOrderTcClientRequestDto()
            {
                cognitoUserId = model.cognitoUserId,
                url_ok = "www.miurlok.com",
                url_ko = "www.miurlko.com",
                description = model.additionalData,
                reference = idTransaction,
                dynamic_descriptor = model.additionalData + " " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                moduleName = model.moduleName,
                extra_data = new ExtraDataCreateOrderTcClientRequestApp
                {
                    payment = new PaymentCreateOrderTcClientRequestApp
                    {
                        installments = 1
                    }
                }
            };

            return createOrderRequest;
        }

        private ExecuteOrderTcClientRequestDto SetExecuteOrder(DeferredWorkFlowRequestDto model, string orderuuid, int transactionId)
        {
            var executeOrderRequest = new ExecuteOrderTcClientRequestDto()
            {
                cognitoUserId = model.cognitoUserId,
                order_uuid = orderuuid,
                pwCustomerCardId = model.pwCustomerCardId,
                customer_ip = model.ip,
                idtransaction = transactionId,
                successResponse = true
            };

            return executeOrderRequest;
        }

        private async Task CreateDeferredTransaction(DeferredWorkFlowRequestDto model, string maasAppId, string status, string fromProccess, string pwTransactionId = "")
        {
            Expression<Func<PWDeferredTransaction, bool>> ez = e => e.MaasAppId == maasAppId && e.CognitoUserId == model.cognitoUserId;
            if (!string.IsNullOrEmpty(model.maasAppParentId))
                ez = e => e.CognitoUserId == model.cognitoUserId && (e.MaasAppId == maasAppId || e.MaasAppIdParent == model.maasAppParentId);

            var originalTransaction = await this._aplicationRepository.GetFirstOrDefaultAsync(ez);
            if (originalTransaction == null)
            {
                var newTransaction = new PWDeferredTransaction
                {
                    CognitoUserId = model.cognitoUserId,
                    MaasAppId = maasAppId,
                    MaasAppIdParent = !string.IsNullOrEmpty(model.maasAppParentId) ? model.maasAppParentId : null,
                    DeferredAmount = model.amountDebit,
                    DeferredAmountFinal = string.IsNullOrEmpty(fromProccess) ? null : model.amountDebit,
                    DeferredAmountDifference = null,
                    DeferredAmountDebit = null,
                    Status = status,
                    StatusOK = false,
                    Confirm = false,
                    Cancel = false,
                    CreateDate = DateTime.Now,
                    ConfirmationDate = null,
                    PwCustomerCardId = model.pwCustomerCardId,
                    ModuleName = model.moduleName,
                    PwResponseTransactionId = !string.IsNullOrEmpty(pwTransactionId) ? pwTransactionId : string.Empty,
                    ParentPwTransactionId = string.Empty
                };

                await this._aplicationRepository.InsertAsync(newTransaction);
            }
            else
            {
                originalTransaction.PwResponseTransactionId = pwTransactionId;
                originalTransaction.ParentPwTransactionId = model.parentPwTransactionId;
                originalTransaction.Status = PaymentWorkflowStatus.CONFIRMED.ToString();
                originalTransaction.Confirm = true;
                originalTransaction.StatusOK = true;
                originalTransaction.ConfirmationDate = DateTime.Now;
                if (originalTransaction.DeferredAmount == originalTransaction.DeferredAmountFinal)
                {
                    originalTransaction.DeferredAmountDifference = 0;
                    originalTransaction.DeferredAmountDebit = originalTransaction.DeferredAmountFinal;
                }
                else if (originalTransaction.DeferredAmount > originalTransaction.DeferredAmountFinal)
                {
                    originalTransaction.DeferredAmountDifference = originalTransaction.DeferredAmount - originalTransaction.DeferredAmountFinal;
                    originalTransaction.DeferredAmountDebit = originalTransaction.DeferredAmountFinal;
                }
                else if (originalTransaction.DeferredAmount < originalTransaction.DeferredAmountFinal)
                {
                    originalTransaction.DeferredAmountDifference = originalTransaction.DeferredAmountFinal - originalTransaction.DeferredAmount;
                    originalTransaction.DeferredAmountDebit = originalTransaction.DeferredAmountFinal;
                }
                await this._aplicationRepository.UpdateEntityNotTrackingAsync(originalTransaction);
            }
        }

        private void SendSmsAsync(bool typeSms, int module, string phoneNumber, string moduleName)
        {
            if (string.IsNullOrEmpty(phoneNumber))
                return;
            if (moduleName.ToLower() != "parking")
                return;

            var smsRequest = new SendSmsRequestDto
            {
                phoneNumber = phoneNumber,
                typeSms = typeSms,
                module = module
            };

            this._backGroundWorkerBusiness.TaskBackGroundWorker(async scopedProvider =>
            {
                var smsSend = scopedProvider.GetRequiredService<ISendSmsBusiness>();
                await smsSend.SendSmsAsync(smsRequest);
            });
        }


        private async Task<string> RetrievePhoneNumberAsync(string cognitoUserId)
        {
            Expression<Func<UserMaasApp, bool>> ex = e => e.CognitoUserId == Guid.Parse(cognitoUserId);
            var userMaasApp = await this._aplicationRepository.GetFirstOrDefaultAsync(ex);
            if (userMaasApp == null || string.IsNullOrEmpty(userMaasApp.PhoneNumber))
            {
                var strUserMassApp = userMaasApp != null ? JsonConvert.SerializeObject(userMaasApp) : "null";
                var phoneNumber = userMaasApp != null && !string.IsNullOrEmpty(userMaasApp.PhoneNumber) ? userMaasApp.PhoneNumber : string.Empty;

                return string.Empty;
            }

            return userMaasApp.PhoneNumber;
        }

        private void SendSmsAndUpdateUserStatus(bool typeSms,
                                                int module,
                                                string phoneNumber,
                                                string moduleName,
                                                long? userId = null,
                                                bool? status = null,
                                                string description = null)
        {
            // Validar si hay algo para hacer antes de crear el worker
            bool shouldSendSms = !string.IsNullOrEmpty(phoneNumber) && moduleName.ToLower() == "parking";
            bool shouldUpdateUser = !typeSms && userId.HasValue && status.HasValue;

            if (!shouldSendSms && !shouldUpdateUser)
                return;

            this._backGroundWorkerBusiness.TaskBackGroundWorker(async scopedProvider =>
            {
                // Enviar SMS solo si hay número y es módulo Parking
                if (shouldSendSms)
                {
                    var smsRequest = new SendSmsRequestDto
                    {
                        phoneNumber = phoneNumber,
                        typeSms = typeSms,
                        module = module
                    };

                    var smsSend = scopedProvider.GetRequiredService<ISendSmsBusiness>();
                    await smsSend.SendSmsAsync(smsRequest);
                }

                // Actualizar usuario solo si typeSms es false
                if (shouldUpdateUser)
                {
                    var blockUserRequest = SetCommonClass.SetCustomerBlockRequest(
                        userId.Value,
                        status.Value,
                        description ?? string.Empty,
                        moduleName
                    );

                    var customerBlock = scopedProvider.GetRequiredService<ICustomerBlockBusiness>();
                    await customerBlock.CustomerBlockAsync(blockUserRequest);
                }
            });
        }

        private void UpdateUserStatus(long userId, string moduleName, bool status, string description)
        {
            var blockUserRequest = SetCommonClass.SetCustomerBlockRequest(userId, status, description, moduleName);
            this._backGroundWorkerBusiness.TaskBackGroundWorker(async scopedProvider =>
            {
                var customerBlock = scopedProvider.GetRequiredService<ICustomerBlockBusiness>();
                await customerBlock.CustomerBlockAsync(blockUserRequest);
            });
        }

        private PaymentOperationResponseDto SetCardVerificationPay(int httpCode,
                                                                  bool statusRequest,
                                                                  string moreInformation = "")
        {
            return new PaymentOperationResponseDto()
            {
                httpCode = httpCode,
                statusRequest = statusRequest,
                moreInformation = moreInformation,
            };
        }

        private async Task<bool> GetPendingPayment(string cognitoUserId)
        {
            Expression<Func<PWDeferredTransaction, bool>> query = pwDeferredTransaction => pwDeferredTransaction.CognitoUserId == cognitoUserId &&
                                                                                          !pwDeferredTransaction.DirectCancel &&
                                                                                             ((pwDeferredTransaction.Status.Contains("ERROR_CANCELED") ||
                                                                                                pwDeferredTransaction.Status.Contains("ERROR_CONFIRMED")) ||
                                                                                                 (!string.IsNullOrEmpty(pwDeferredTransaction.MaasAppIdParent) &&
                                                                                                 (
                                                                                                    pwDeferredTransaction.Status.Contains("ERROR_CREATE_TRANSACTION") ||
                                                                                                    pwDeferredTransaction.Status.Contains("ERROR_CREATE_ORDER") ||
                                                                                                    pwDeferredTransaction.Status.Contains("ERROR_EXECUTE_ORDER") ||
                                                                                                    pwDeferredTransaction.Status.Contains("REFUSED")
                                                                                                 )));

            var lstDeferredTransactionPending = await _aplicationRepository.GetToListAsync(query);

            if (lstDeferredTransactionPending.Count == 0)
                return false;

            return true;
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
