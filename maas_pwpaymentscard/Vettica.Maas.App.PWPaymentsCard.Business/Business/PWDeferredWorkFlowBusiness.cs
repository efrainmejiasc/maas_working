using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System.Linq.Expressions;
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
    public class PWDeferredWorkFlowBusiness : IPWDeferredWorkFlowBusiness
    {
        private readonly PWAuthSettings _pwAuthSettings;
        private readonly EnvironmentVariables _environmentVariables;
        private readonly IAplicationRepository _aplicationRepository;
        private readonly BackGroundWorkerBusiness _backGroundWorkerBusiness;
        private readonly IPWSaveCardSecureBusiness _pwSaveCardSecureBusiness;
        private readonly IPWCreateTransactionBusiness _pwCreateTransactionBusiness;
        private readonly IPWCreateDeferredOrderBusiness _pwCreateDeferredOrderBusiness;
        private readonly IPWExecuteDeferredOrderBusiness _pwExecuteDeferredOrderBusiness;
        private readonly IAppCryptographySecurityBussiness _appCryptographySecurityBussiness;

        public PWDeferredWorkFlowBusiness(PWAuthSettings pwAuthSettings,
                                          EnvironmentVariables environmentVariables,
                                          IAplicationRepository aplicationRepository,
                                          BackGroundWorkerBusiness backGroundWorkerBusiness,
                                          IPWSaveCardSecureBusiness pwSaveCardSecureBusiness,
                                          IPWCreateTransactionBusiness pWCreateTransactionBusiness,
                                          IPWCreateDeferredOrderBusiness pwCreateDeferredOrderBusiness,
                                          IPWExecuteDeferredOrderBusiness pwExecuteDeferredOrderBusiness,
                                          IAppCryptographySecurityBussiness appCryptographySecurityBussiness)
        {
            this._pwAuthSettings = pwAuthSettings;
            this._environmentVariables = environmentVariables;
            this._aplicationRepository = aplicationRepository;
            this._backGroundWorkerBusiness = backGroundWorkerBusiness;
            this._pwSaveCardSecureBusiness = pwSaveCardSecureBusiness;
            this._pwCreateTransactionBusiness = pWCreateTransactionBusiness;
            this._pwCreateDeferredOrderBusiness = pwCreateDeferredOrderBusiness;
            this._pwExecuteDeferredOrderBusiness = pwExecuteDeferredOrderBusiness;
            this._appCryptographySecurityBussiness = appCryptographySecurityBussiness;
        }

        public async Task<DeferredWorkFlowResponseDto> PWDeferredWorkFlowBussinessAsync(DeferredWorkFlowRequestDto model, string fromProccess = "")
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
            var transationRequest = SetTransaction(model, person.PwResponsePersonId);
            var maasAppId = transationRequest.external_order;

            await CreateDeferredTransaction(model, maasAppId, PaymentWorkflowStatus.START_CREATE.ToString(), fromProccess);

            var transationResponse = await this._pwCreateTransactionBusiness.CreateTransactionBusinessAsync(transationRequest);
            if (transationResponse.httpCode >= 400)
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
                                               "Error en OVER_DEFERRED_PAYMENT-Create_Transaction");

                return SetResponse(transationResponse.httpCode, false, "Create_Transaction: " + transationResponse.httpMessage);
            }

            var customerCard = await GetPWCustomerCardAsync(model.cognitoUserId, model.pwCustomerCardId);
            if (customerCard == null)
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
                                               "Error en OVER_DEFERRED_PAYMENT-Tarjeta no encontrada");

                return SetResponse(404, false, "Tarjeta no encontrada");
            }

            var tokenizeCard = await GetPWTokenizeCardAsync(model.cognitoUserId, customerCard.CardLastFourNumber, customerCard.CardExpiration);
            if (tokenizeCard == null)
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
                                               "Error en OVER_DEFERRED_PAYMENT-Tarjeta no tokenizada");

                return SetResponse(404, false, "Tarjeta no tokenizada");
            }

            var createOrderRequest = SetCreateDeferredOrder(model, transationResponse.data.id, tokenizeCard.PwResponseCustomerId);

            var createOrderResponse = await this._pwCreateDeferredOrderBusiness.CreateDeferredOrderBusinessAsync(createOrderRequest, maasAppId);
            if (createOrderResponse.httpCode >= 400)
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
                                               "Error en OVER_DEFERRED_PAYMENT-Create_DeferredOrder");

                return SetResponse(createOrderResponse.httpCode, false, "Create_DeferredOrder: " + createOrderResponse.httpMessage);
            }

            await UpdatePwDeferredTransaction(model.cognitoUserId, maasAppId, transationResponse.data.id);

            var executeOrderRequest = SetExcuteDeferredOrder(model.cognitoUserId,
                                                             model.pwCustomerCardId,
                                                             createOrderResponse.data.item.order.uuid,
                                                             transationResponse.data.id,
                                                             model.ip);


            var executeOrderResponse = await this._pwExecuteDeferredOrderBusiness.ExecuteDeferredOrderBusinessAsync(executeOrderRequest);
            if (executeOrderResponse.httpCode >= 400)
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
                                               "Error en OVER_DEFERRED_PAYMENT-Execute_DeferredOrder");

                return SetResponse(executeOrderResponse.httpCode, false, "Execute_DeferredOrder: " + executeOrderResponse.httpMessage);
            }

            await CreateDeferredTransaction(model, maasAppId, PaymentWorkflowStatus.PENDING_CONFIRMATION.ToString(), fromProccess, transationResponse.data.id);

            if (string.IsNullOrEmpty(fromProccess))
            {
                SendSmsAsync(true, moduleServicio.ModulePaymentMethodCardId, phoneNumber, model.moduleName);
            }

            return SetResponse(200, true, "SUCCESS", model.cognitoUserId, maasAppId, transationResponse.data.id, createOrderResponse.data.item.order.uuid, model.amount, model.pwCustomerCardId);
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

        private CreateTransactionRequestDto SetTransaction(DeferredWorkFlowRequestDto model, string idPerson)
        {
            //MAASAPPID
            var transactionIdentifier = Utilities.MaasAppIdGenerate(8);

            var transaction = new CreateTransactionRequestDto
            {
                cognitoUserId = model.cognitoUserId,
                form_id = GetFormId(model.moduleName),
                terminal_id = GetTerminalId(model.moduleName),
                idperson = idPerson,
                amount = model.amount,
                external_order = transactionIdentifier,
                ip = model.ip,
                additionalData = model.additionalData,
                currencycode = model.currencyCode,
                internal_procces = PaymentWorkflowStatus.DEFERRED_TRANSACTION.ToString(),
                moduleName = model.moduleName,
            };

            return transaction;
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
                originalTransaction.Status = PaymentWorkflowStatus.PENDING_CONFIRMATION.ToString();
                await this._aplicationRepository.UpdateEntityNotTrackingAsync(originalTransaction);
            }
        }

        private CreateDeferredOrderRequestDto SetCreateDeferredOrder(DeferredWorkFlowRequestDto model,
                                                                     string idTransaction,
                                                                     string customerExternalId)
        {
            var createOrder = new CreateDeferredOrderRequestDto
            {
                cognitoUserId = model.cognitoUserId,
                pwCustomerCardId = model.pwCustomerCardId,
                amount = model.amount,
                customer_ext_id = customerExternalId,
                secure = "",
                url_post = "",
                url_ok = "www.ok.com",
                url_ko = "www.ko.com",
                description = "Create_DeferredOrder",
                reference = idTransaction,
                dynamic_descriptor = "Creacion de orden preautorizada",
                moduleName = model.moduleName,
                extra_data = new ExtraDataCreateOrderTcClientRequest
                {
                    payment = new PaymentCreateOrderTcClientRequest
                    {
                        installments = 1,
                    }
                }
            };
            return createOrder;
        }

        private ExecuteOrderTcClientRequestDto SetExcuteDeferredOrder(string cognitoUserId,
                                                                      int pwCustomerCardId,
                                                                      string orderuuId,
                                                                      string transactionId,
                                                                      string ip)
        {
            var executeOrder = new ExecuteOrderTcClientRequestDto
            {
                cognitoUserId = cognitoUserId,
                pwCustomerCardId = pwCustomerCardId,
                order_uuid = orderuuId,
                idtransaction = Convert.ToInt32(transactionId),
                customer_ip = ip,
                successResponse = true
            };
            return executeOrder;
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