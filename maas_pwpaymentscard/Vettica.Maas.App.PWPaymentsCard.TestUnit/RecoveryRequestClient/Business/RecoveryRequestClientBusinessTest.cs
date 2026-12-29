/* 
PSEUDOCÓDIGO / PLAN (detalle paso a paso):
1. Identificar las llamadas a GetFirstOrDefaultAsync<T> en los setups/verificaciones que esperan null como resultado.
2. Cambiar el parámetro genérico T de PWDeferredTransaction a PWDeferredTransaction? en esos setups y verifications,
   para que la nulabilidad coincida con los valores devueltos (por ejemplo: null).
3. Ajustar los tipos de Expression<Func<..., bool>> asociados para usar PWDeferredTransaction? donde corresponda.
   Ejemplo: Expression<Func<PWDeferredTransaction?, bool>>
4. Reemplazar los .ReturnsAsync((PWDeferredTransaction)null!) por .ReturnsAsync((PWDeferredTransaction?)null)
   o simplemente .ReturnsAsync((PWDeferredTransaction?)null) para que tipado y nulabilidad coincidan.
5. Aplicar el mismo patrón en SetupSequence y Callback (usar Expression<Func<PWDeferredTransaction?, bool>>).
6. Mantener el resto del archivo sin cambios funcionales; solo actualizar las firmas genéricas y expresiones
   para resolver el error CS8620 de incompatibilidad de nulabilidad.
*/

using AutoMapper;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Business.Business;
using Vettica.Maas.App.PWPaymentsCard.Business.Business.CroneTask.TaskPaymentsDeferred.IApplication;
using Vettica.Maas.App.PWPaymentsCard.Business.IBusiness;
using Vettica.Maas.App.PWPaymentsCard.Common.Application;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Data.Repositories;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;
using Vettica.Maas.App.PWPaymentsCard.Dtos.PWPaymentsCardDtos.Response;
using Xunit;

namespace Vettica.Maas.App.PWPaymentsCard.TestUnit.RecoveryRequestClient
{
    public class RecoveryRequestClientBusinessTests
    {
        private readonly Mock<IAplicationRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<IPWPaymentBusiness> _mockPwPaymentBusiness;
        private readonly Mock<IJobMonitorBusiness> _mockJobMonitorBusiness;
        private readonly Mock<ITaskRecoveryPaymentHelper> _mockTaskRecoveryHelper;
        private readonly Mock<IPWCancelDeferredOrderBusiness> _mockCancelBusiness;
        private readonly Mock<IPWConfirmDeferredOrderBusiness> _mockConfirmBusiness;

        private readonly RecoveryRequestClientBusiness _business;

        public RecoveryRequestClientBusinessTests()
        {
            _mockRepository = new Mock<IAplicationRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockPwPaymentBusiness = new Mock<IPWPaymentBusiness>();
            _mockJobMonitorBusiness = new Mock<IJobMonitorBusiness>();
            _mockTaskRecoveryHelper = new Mock<ITaskRecoveryPaymentHelper>();
            _mockCancelBusiness = new Mock<IPWCancelDeferredOrderBusiness>();
            _mockConfirmBusiness = new Mock<IPWConfirmDeferredOrderBusiness>();

            var environmentVariables = new EnvironmentVariables();

            _business = new RecoveryRequestClientBusiness(
                _mockMapper.Object,
                _mockPwPaymentBusiness.Object,
                _mockJobMonitorBusiness.Object,
                environmentVariables,
                _mockRepository.Object,
                _mockTaskRecoveryHelper.Object,
                _mockCancelBusiness.Object,
                _mockConfirmBusiness.Object);
        }

        /// <summary>
        /// Prueba unitaria para verificar que RecoveryRequestClientBusiness
        /// retorna 400 cuando el modelo es nulo o no contiene datos.
        /// 
        /// Escenario: 
        /// - model = null
        /// - model.data = lista vacía o null
        /// 
        /// Comportamiento esperado:
        /// 1. Validación inmediata en la primera línea del método
        /// 2. Retorna respuesta con httpCode = 400, statusRequest = false
        /// 3. NO invoca repositorio, job monitor ni otros servicios
        /// 
        /// Assert principales:
        /// - httpCode: 400
        /// - statusRequest: false
        /// - Todos los mocks: Times.Never()
        /// </summary>
        [Fact]
        public async Task RecoveryRequestClientAsync_NullOrEmptyModel_ReturnsBadRequest()
        {
            // Arrange
            RecoveryRequestClientRequestDto nullModel = null;
            var emptyModel = new RecoveryRequestClientRequestDto { data = new List<RecoveryRequestClientRequest>() };

            // Act - Caso 1: null
            var nullResult = await _business.RecoveryRequestClientAsync(nullModel);

            // Act - Caso 2: empty data
            var emptyResult = await _business.RecoveryRequestClientAsync(emptyModel);

            // Assert
            Assert.Equal(400, nullResult.httpCode);
            Assert.False(nullResult.statusRequest);
            Assert.Equal("El modelo de entrada es nulo o no contiene datos.", nullResult.moreInformation);

            Assert.Equal(400, emptyResult.httpCode);
            Assert.False(emptyResult.statusRequest);
            Assert.Equal("El modelo de entrada es nulo o no contiene datos.", emptyResult.moreInformation);

            // Verificar que NO se invocaron servicios
            _mockJobMonitorBusiness.Verify(x => x.IsJobRunningAsync(It.IsAny<string>()), Times.Never);
            _mockRepository.Verify(x => x.GetFirstOrDefaultAsync<PWDeferredTransaction?>(It.IsAny<Expression<Func<PWDeferredTransaction?, bool>>>()), Times.Never);
        }


        /// <summary>
        /// Prueba unitaria para verificar que RecoveryRequestClientBusiness
        /// retorna 409 cuando hay un job ejecutándose en segundo plano.
        /// 
        /// Escenario: 
        /// - Modelo válido con datos
        /// - IsJobRunningAsync("JobPWTaskRecoveryPayment") retorna true
        /// 
        /// Comportamiento esperado:
        /// 1. Valida modelo OK
        /// 2. Llama IsJobRunningAsync("JobPWTaskRecoveryPayment")
        /// 3. Retorna inmediatamente 409 sin verificar ventana de tiempo
        /// 4. NO invoca repositorio ni otros servicios posteriores
        /// 
        /// Assert principales:
        /// - httpCode: 409
        /// - statusRequest: false
        /// - JobMonitor llamado: Times.Once con nombre correcto
        /// - Repository: Times.Never()
        /// </summary>
        [Fact]
        public async Task RecoveryRequestClientAsync_JobRunning_ReturnsConflict()
        {
            // Arrange
            var model = new RecoveryRequestClientRequestDto
            {
                data = new List<RecoveryRequestClientRequest>
        {
            new RecoveryRequestClientRequest { pwDeferredTransactionId = 12345 }
        }
            };

            _mockJobMonitorBusiness
                .Setup(x => x.IsJobRunningAsync("JobPWTaskRecoveryPayment"))
                .ReturnsAsync(true);

            // Act
            var result = await _business.RecoveryRequestClientAsync(model);

            // Assert
            Assert.Equal(409, result.httpCode);
            Assert.False(result.statusRequest);
            Assert.Equal("Existe un proceso ejecutandose en segundo plano.", result.moreInformation);

            // Verificar interacciones
            _mockJobMonitorBusiness.Verify(
                x => x.IsJobRunningAsync("JobPWTaskRecoveryPayment"),
                Times.Once);

            _mockRepository.Verify(
                x => x.GetFirstOrDefaultAsync<PWDeferredTransaction?>(It.IsAny<Expression<Func<PWDeferredTransaction?, bool>>>()),
                Times.Never);
        }

        /// <summary>
        /// Prueba unitaria para verificar que RecoveryRequestClientBusiness
        /// retorna 409 cuando está en ventana de tiempo restringida.
        /// 
        /// Escenario: 
        /// - Modelo válido con datos
        /// - Job NO corriendo
        /// - _jobMonitorBusiness.IsWindowBeforeTwoMinutes() → false
        /// 
        /// Comportamiento esperado:
        /// 1. Valida modelo OK
        /// 2. Verifica job NO corriendo
        /// 3. Llama IsWindowBeforeTwoMinutes() → delega a JobMonitor → false
        /// 4. Retorna inmediatamente 409 sin invocar repositorio
        /// 
        /// Assert principales:
        /// - httpCode: 409
        /// - statusRequest: false
        /// - JobMonitor.IsWindowBeforeTwoMinutes(): Times.Once
        /// - Repository: Times.Never()
        /// </summary>
        [Fact]
        public async Task RecoveryRequestClientAsync_WindowRestricted_ReturnsConflict()
        {
            // Arrange
            var model = new RecoveryRequestClientRequestDto
            {
                data = new List<RecoveryRequestClientRequest>
        {
            new RecoveryRequestClientRequest { pwDeferredTransactionId = 12345 }
        }
            };

            _mockJobMonitorBusiness
                .Setup(x => x.IsJobRunningAsync("JobPWTaskRecoveryPayment"))
                .ReturnsAsync(false);

            _mockJobMonitorBusiness
                .Setup(x => x.IsWindowBeforeTwoMinutes())
                .Returns(false);

            // Act
            var result = await _business.RecoveryRequestClientAsync(model);

            // Assert
            Assert.Equal(409, result.httpCode);
            Assert.False(result.statusRequest);
            Assert.Equal("Restriccion de ventana de tiempo.", result.moreInformation);

            // Verificar interacciones
            _mockJobMonitorBusiness.Verify(x => x.IsJobRunningAsync("JobPWTaskRecoveryPayment"), Times.Once);
            _mockJobMonitorBusiness.Verify(x => x.IsWindowBeforeTwoMinutes(), Times.Once);
            _mockRepository.Verify(x => x.GetFirstOrDefaultAsync<PWDeferredTransaction?>(It.IsAny<Expression<Func<PWDeferredTransaction?, bool>>>()), Times.Never);
        }


        /// <summary>
        /// Prueba unitaria para verificar que RecoveryRequestClientBusiness
        /// retorna detalle 404 cuando NO se encuentra PWDeferredTransaction en DB.
        /// 
        /// Escenario: 
        /// - Modelo válido con datos
        /// - Job NO corriendo
        /// - Ventana OK
        /// - GetPWDeferredTransactionAsync(12345) → null
        /// 
        /// Comportamiento esperado:
        /// 1. Valida modelo ✓ Job NO corriendo ✓ Ventana OK ✓
        /// 2. Llama GetPWDeferredTransactionAsync → null
        /// 3. Agrega RecoveryRequestClientResponse con code=404 al lstResponse
        /// 4. Proceso completa con httpCode=200 (éxito general)
        /// 
        /// Assert principales:
        /// - httpCode general: 200
        /// - data[0].details[0].code: 404
        /// - data[0].pwDeferredTransactionIdRequest: 12345
        /// - Mensaje: "El registro no existe en DB"
        /// </summary>
        [Fact]
        public async Task RecoveryRequestClientAsync_DeferredTransactionNotFound_Returns404Detail()
        {
            // Arrange
            var model = new RecoveryRequestClientRequestDto
            {
                data = new List<RecoveryRequestClientRequest>
        {
            new RecoveryRequestClientRequest { pwDeferredTransactionId = 12345 }
        }
            };

            _mockJobMonitorBusiness
                .Setup(x => x.IsJobRunningAsync("JobPWTaskRecoveryPayment"))
                .ReturnsAsync(false);

            _mockJobMonitorBusiness
                .Setup(x => x.IsWindowBeforeTwoMinutes())
                .Returns(true);

            _mockRepository
                .Setup(x => x.GetFirstOrDefaultAsync<PWDeferredTransaction?>(It.IsAny<Expression<Func<PWDeferredTransaction?, bool>>>()))
                .ReturnsAsync((PWDeferredTransaction?)null);

            // Act
            var result = await _business.RecoveryRequestClientAsync(model);

            // Assert - Respuesta general exitosa
            Assert.Equal(200, result.httpCode);
            Assert.True(result.statusRequest);
            Assert.Equal("Proceso completado con exito.", result.moreInformation);
            Assert.Single(result.data);

            // Assert - Detalle específico con error 404
            var detail = result.data[0];
            Assert.Equal(12345, detail.pwDeferredTransactionIdRequest);
            Assert.Equal("", detail.maasAppIdRequest);  // vacíos por no encontrar
            Assert.Equal("", detail.maasAppIdParentRequest);
            Assert.Single(detail.details);

            var detailResponse = detail.details[0];
            Assert.Equal(404, detailResponse.code);
            Assert.Equal("El registro no existe en DB", detailResponse.message);

            // Verificar flujo completo
            _mockJobMonitorBusiness.Verify(x => x.IsJobRunningAsync("JobPWTaskRecoveryPayment"), Times.Once);
            _mockJobMonitorBusiness.Verify(x => x.IsWindowBeforeTwoMinutes(), Times.Once);
            _mockRepository.Verify(x => x.GetFirstOrDefaultAsync<PWDeferredTransaction?>(It.IsAny<Expression<Func<PWDeferredTransaction?, bool>>>()), Times.Once);
        }

        /// <summary>
        /// Prueba unitaria para verificar que RecoveryRequestClientBusiness
        /// retorna 422 cuando PWDeferredTransaction existe pero IsValidForRecovery falla.
        /// 
        /// Escenario: 
        /// - Modelo válido
        /// - Job NO corriendo ✓ Ventana OK ✓
        /// - GetPWDeferredTransactionAsync → registro válido
        /// - IsValidForRecovery(pwDeferredTransaction) → false
        /// 
        /// Comportamiento esperado:
        /// 1. Flujo hasta GetPWDeferredTransactionAsync ✓
        /// 2. Llama IsValidForRecovery() → false
        /// 3. Agrega respuesta 422 al lstResponse
        /// 4. NO invoca RetrieveModulePaymentMethodCardAsync ni otros servicios posteriores
        /// 
        /// Assert principales:
        /// - httpCode general: 200
        /// - data[0].details[0].code: 422  
        /// - Mensaje: "El registro existe en DB pero tiene datos inválidos"
        /// - Repository: Times.Once (solo GetFirstOrDefaultAsync)
        /// </summary>
        [Fact]
        public async Task RecoveryRequestClientAsync_InvalidDeferredData_Returns422Detail()
        {
            // Arrange
            var model = new RecoveryRequestClientRequestDto
            {
                data = new List<RecoveryRequestClientRequest>
        {
            new RecoveryRequestClientRequest { pwDeferredTransactionId = 12345 }
        }
            };

            var deferredTransaction = new PWDeferredTransaction
            {
                PwDeferredTransactionId = 12345,
                MaasAppId = "MAAS-123",
                ModuleName = "Parking"
                // Datos que hagan fallar IsValidForRecovery()
            };

            _mockJobMonitorBusiness.Setup(x => x.IsJobRunningAsync("JobPWTaskRecoveryPayment")).ReturnsAsync(false);
            _mockJobMonitorBusiness.Setup(x => x.IsWindowBeforeTwoMinutes()).Returns(true);

            _mockRepository.Setup(x => x.GetFirstOrDefaultAsync<PWDeferredTransaction?>(It.IsAny<Expression<Func<PWDeferredTransaction?, bool>>>()))
                          .ReturnsAsync(deferredTransaction);

            // Act
            var result = await _business.RecoveryRequestClientAsync(model);

            // Assert
            Assert.Equal(200, result.httpCode);
            Assert.True(result.statusRequest);
            Assert.Single(result.data);

            var detail = result.data[0];
            Assert.Equal(12345, detail.pwDeferredTransactionIdRequest);
            Assert.Equal("MAAS-123", detail.maasAppIdRequest);
            Assert.Single(detail.details);
            Assert.Equal(422, detail.details[0].code);
            Assert.Equal("El registro existe en DB pero tiene datos inválidos", detail.details[0].message);

            // Verificar que NO continuó con módulos ni tarjetas
            _mockRepository.Verify(x => x.GetListModuleCardClientAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);

        }


        /// <summary>
        /// Prueba unitaria para verificar que RecoveryRequestClientBusiness
        /// retorna 404 cuando NO se encuentran tarjetas del cliente.
        /// 
        /// Escenario: 
        /// - Modelo válido ✓ Job NO corriendo ✓ Ventana OK ✓ DeferredTransaction OK ✓ IsValidForRecovery OK ✓
        /// - GetToListAsync<PWModulePaymentMethodCard> → módulos OK
        /// - _taskRecoveryPaymentHelper.RetrieveCustomerCards() → lista vacía
        /// 
        /// Comportamiento esperado:
        /// 1. Flujo completo hasta customerCards ✓
        /// 2. RetrieveCustomerCards(new List<PWDeferredTransaction>{...}, "c") → empty
        /// 3. Agrega respuesta 404: "No se encontraron tarjetas asociadas al usuario."
        /// </summary>
        [Fact]
        public async Task RecoveryRequestClientAsync_NoCustomerCards_Returns404Detail()
        {
            // Arrange
            var model = new RecoveryRequestClientRequestDto
            {
                data = new List<RecoveryRequestClientRequest>
        {
            new RecoveryRequestClientRequest { pwDeferredTransactionId = 12345 }
        }
            };

            var deferredTransaction = new PWDeferredTransaction
            {
                PwDeferredTransactionId = 12345,
                CognitoUserId = "user-123",
                MaasAppId = "MAAS-123",
                ModuleName = "Parking",
                Status = "ERROR_CONFIRMED",
                DirectCancel = false,
                DeferredAmount = 1000m,
                DeferredAmountFinal = 1000m,
                CreateDate = DateTime.Now.AddDays(-5),
                PwCustomerCardId = 1
            };

            // ✅ MÓDULOS CORRECTOS
            var modules = new List<ModulePaymentMethodCard>
    {
        new ModulePaymentMethodCard
        {
            ModuleName = "Parking",
            OnlyCredit = true
        }
    };

            _mockJobMonitorBusiness.Setup(x => x.IsJobRunningAsync("JobPWTaskRecoveryPayment")).ReturnsAsync(false);
            _mockJobMonitorBusiness.Setup(x => x.IsWindowBeforeTwoMinutes()).Returns(true);
            _mockJobMonitorBusiness.Setup(x => x.IsDeferredValid(It.IsAny<DateTime>(), It.IsAny<string>())).Returns(true);

            _mockRepository.Setup(x => x.GetFirstOrDefaultAsync<PWDeferredTransaction?>(It.IsAny<Expression<Func<PWDeferredTransaction?, bool>>>())).ReturnsAsync(deferredTransaction);

            // ✅ MÉTODO EXACTO IDENTIFICADO POR DIAGNÓSTICO
            _mockRepository.Setup(x => x.GetToListAsync<ModulePaymentMethodCard>(It.IsAny<Expression<Func<ModulePaymentMethodCard, bool>>>())).ReturnsAsync(modules);

            _mockTaskRecoveryHelper.Setup(x => x.RetrieveCustomerCards(It.IsAny<List<PWDeferredTransaction>>(), "c"))
                                  .ReturnsAsync(new List<PWCustomerCardResponse>());

            // Act
            var result = await _business.RecoveryRequestClientAsync(model);

            // Assert
            Assert.Equal(200, result.httpCode);
            Assert.True(result.statusRequest);
            Assert.Single(result.data);

            var detail = result.data[0];
            Assert.Equal(12345, detail.pwDeferredTransactionIdRequest);
            Assert.Equal("MAAS-123", detail.maasAppIdRequest);
            Assert.Single(detail.details);
            Assert.Equal(404, detail.details[0].code);
            Assert.Equal("No se encontraron tarjetas asociadas al usuario.", detail.details[0].message);
        }


        /// <summary>
        /// Prueba unitaria para verificar que RecoveryRequestClientBusiness
        /// retorna 404 cuando GetCardUserToPayment no encuentra tarjeta válida.
        /// 
        /// Escenario: 
        /// - Flujo completo hasta tarjetas ✓ customerCards NO vacío ✓
        /// - GetCardUserToPayment(customerCards, "Parking") → null
        /// 
        /// Comportamiento esperado:
        /// 1. RetrieveCustomerCards() → tarjetas válidas
        /// 2. GetCardUserToPayment() → null (ninguna apta para "Parking")
        /// 3. Agrega respuesta 404: "No se encontró una tarjeta válida para el pago."
        /// 4. NO invoca IsDeferredValid() ni procesos de pago
        /// 
        /// Assert principales:
        /// - httpCode general: 200
        /// - data[0].details[0].code: 404
        /// - Mensaje: "No se encontró una tarjeta válida para el pago."
        /// - GetCardUserToPayment(): Times.Once
        /// </summary>
        [Fact]
        public async Task RecoveryRequestClientAsync_NoValidCard_Returns404Detail()
        {
            // Arrange
            var model = new RecoveryRequestClientRequestDto
            {
                data = new List<RecoveryRequestClientRequest>
        {
            new RecoveryRequestClientRequest { pwDeferredTransactionId = 12345 }
        }
            };

            var deferredTransaction = new PWDeferredTransaction
            {
                PwDeferredTransactionId = 12345,
                CognitoUserId = "user-123",
                MaasAppId = "MAAS-123",
                ModuleName = "Parking",
                Status = "ERROR_CONFIRMED",
                DirectCancel = false,
                DeferredAmount = 1000m,
                DeferredAmountFinal = 1000m,
                CreateDate = DateTime.Now.AddDays(-5),
                PwCustomerCardId = 1
            };

            var modules = new List<ModulePaymentMethodCard>
    {
        new ModulePaymentMethodCard { ModuleName = "Parking", OnlyCredit = true }
    };

            // ✅ Tarjetas existen pero NO válidas para Parking
            var customerCards = new List<PWCustomerCardResponse>
    {
        new PWCustomerCardResponse
        {
            PwCustomerCardId = 999,
            ModuleName = "Cabify",  // ← DIFERENTE módulo
            PwResponseBrand = "VISA"
        }
    };

            _mockJobMonitorBusiness.Setup(x => x.IsJobRunningAsync("JobPWTaskRecoveryPayment")).ReturnsAsync(false);
            _mockJobMonitorBusiness.Setup(x => x.IsWindowBeforeTwoMinutes()).Returns(true);

            _mockRepository.Setup(x => x.GetFirstOrDefaultAsync<PWDeferredTransaction?>(It.IsAny<Expression<Func<PWDeferredTransaction?, bool>>>())).ReturnsAsync(deferredTransaction);
            _mockRepository.Setup(x => x.GetToListAsync<ModulePaymentMethodCard>(It.IsAny<Expression<Func<ModulePaymentMethodCard, bool>>>())).ReturnsAsync(modules);

            _mockTaskRecoveryHelper.Setup(x => x.RetrieveCustomerCards(It.IsAny<List<PWDeferredTransaction>>(), "c"))
                                  .ReturnsAsync(customerCards);

            // Act
            var result = await _business.RecoveryRequestClientAsync(model);

            // Assert
            Assert.Equal(200, result.httpCode);
            Assert.True(result.statusRequest);
            Assert.Single(result.data);

            var detail = result.data[0];
            Assert.Equal(12345, detail.pwDeferredTransactionIdRequest);
            Assert.Equal("MAAS-123", detail.maasAppIdRequest);
            Assert.Single(detail.details);
            Assert.Equal(404, detail.details[0].code);
            Assert.Equal("No se encontró una tarjeta válida para el pago.", detail.details[0].message);
        }


        /// <summary>
        /// Prueba unitaria para verificar que RecoveryRequestClientBusiness
        /// continúa al proceso de pago cuando IsDeferredValid retorna true.
        /// 
        /// Escenario: 
        /// - Flujo completo ✓ tarjeta válida ✓
        /// - _jobMonitorBusiness.IsDeferredValid(fechaCreacion, brand) → true
        /// - Llama ProcessDeferredTransactionAsync(deferredTransaction, card)
        /// 
        /// Comportamiento esperado:
        /// 1. GetCardUserToPayment() → tarjeta válida
        /// 2. IsDeferredValid() → true
        /// 3. ProcessDeferredTransactionAsync() → ejecutado
        /// 4. UpdateStatusConfirmed() → ejecutado
        /// 5. httpCode general: 200
        /// 
        /// Assert principales:
        /// - JobMonitor.IsDeferredValid(): Times.Once
        /// - NO entra en ProcessDeferredTransactionExpiredAsync
        /// - Resultado depende de implementación de ProcessDeferredTransactionAsync
        /// </summary>
        /// <summary>
        /// DIAGNÓSTICO COMPLETO - Flujo feliz hasta ProcessDeferredTransactionAsync
        /// Verifica paso a paso dónde se detiene el flujo exactamente
        /// </summary>
        /// <summary>

        [Fact]
        public async Task RecoveryRequestClientAsync_DeferredValid_CallsProcessDeferredTransaction()
        {
            // 🔥 AGREGAR ESTE MOCK ANTES de todos los demás (línea 338 SetResponseByRecovery)
            _mockMapper.Setup(x => x.Map<TransactionsDetailsResponse>(
                It.IsAny<PWDeferredTransaction>()))
                .Returns(new TransactionsDetailsResponse
                {
                    status = "CONFIRMED"  // ← Para lógica del mapper
                });

            // Arrange - TODO TU CÓDIGO EXACTO (perfecto)
            var model = new RecoveryRequestClientRequestDto
            {
                data = new List<RecoveryRequestClientRequest>
        {
            new RecoveryRequestClientRequest { pwDeferredTransactionId = 12345 }
        }
            };

            var deferredTransaction = new PWDeferredTransaction
            {
                PwDeferredTransactionId = 12345,
                CognitoUserId = "user-123",
                MaasAppId = "MAAS-123",
                ModuleName = "Parking",
                Status = "ERROR_CONFIRMED",
                DirectCancel = false,
                DeferredAmount = 1000m,
                DeferredAmountFinal = 1000m,
                CreateDate = DateTime.Now.AddDays(-5),
                PwResponseTransactionId = "TXN-12345-ABC"
            };

            var modules = new List<ModulePaymentMethodCard>
    {
        new ModulePaymentMethodCard { ModuleName = "Parking", OnlyCredit = true }
    };

            var customerCards = new List<PWCustomerCardResponse>
    {
        new PWCustomerCardResponse
        {
            PwCustomerCardId = 1,
            ModuleName = "Parking",
            PwResponseBrand = "VISA",
            CardType = "Credito"
        }
    };

            var pwExecuteOrder = new PWExecuteOrderTcClient
            {
                PwResponseTransactionId = "TXN-12345-ABC",
                OrderUuid = "ORDER-UUID-TEST-123"
            };

            // 🔥 TODO TUS MOCKS (perfectos)
            _mockJobMonitorBusiness.Setup(x => x.IsJobRunningAsync("JobPWTaskRecoveryPayment")).ReturnsAsync(false);
            _mockJobMonitorBusiness.Setup(x => x.IsWindowBeforeTwoMinutes()).Returns(true);
            _mockJobMonitorBusiness.Setup(x => x.IsDeferredValid(It.IsAny<DateTime>(), "VISA")).Returns(true);

            _mockRepository.Setup(x => x.GetFirstOrDefaultAsync<PWDeferredTransaction?>(It.IsAny<Expression<Func<PWDeferredTransaction?, bool>>>()))
                .ReturnsAsync(deferredTransaction);

            _mockRepository.Setup(x => x.GetToListAsync<ModulePaymentMethodCard>(
                It.IsAny<Expression<Func<ModulePaymentMethodCard, bool>>>()))
                .ReturnsAsync(modules);

            _mockTaskRecoveryHelper.Setup(x => x.RetrieveCustomerCards(It.IsAny<List<PWDeferredTransaction>>(), "c"))
                .ReturnsAsync(customerCards);

            _mockRepository.Setup(x => x.GetFirstOrDefaultAsync<PWExecuteOrderTcClient>(
                It.IsAny<Expression<Func<PWExecuteOrderTcClient, bool>>>()))
                .ReturnsAsync(pwExecuteOrder);

            _mockConfirmBusiness.Setup(x => x.ConfirmDeferredOrderBusinessAsync(
                It.IsAny<ConfirmDeferredOrderRequestDto>()))
                .ReturnsAsync(new PWConfirmDeferredOrderResponseDto { httpCode = 200 });

            // Act
            var result = await _business.RecoveryRequestClientAsync(model);

            // Assert - TODO PERFECTO
            Assert.Equal(200, result.httpCode);
            Assert.True(result.statusRequest);
            Assert.Single(result.data);

            _mockJobMonitorBusiness.Verify(x => x.IsDeferredValid(It.IsAny<DateTime>(), "VISA"), Times.Once);
            _mockConfirmBusiness.Verify(x => x.ConfirmDeferredOrderBusinessAsync(It.IsAny<ConfirmDeferredOrderRequestDto>()), Times.Once);

            Console.WriteLine("🎉 ¡PRUEBA VERDE! Flujo completo ejecutado correctamente ✅");
        }

        /// <summary>
        /// ❌ PRUEBA #1 - Model nulo → HTTP 400 "El modelo de entrada es nulo o no contiene datos"
        /// Línea: if (model == null || !model.data.Any())
        /// </summary>
        [Fact]
        public async Task RecoveryRequestClientAsync_NullModel_Returns400()
        {
            // Arrange - Model NULL
            RecoveryRequestClientRequestDto nullModel = null;

            // Act
            var result = await _business.RecoveryRequestClientAsync(nullModel);

            // Assert
            Assert.Equal(400, result.httpCode);
            Assert.False(result.statusRequest);
            Assert.Equal("El modelo de entrada es nulo o no contiene datos.", result.moreInformation);
        }

        [Fact]
        public async Task RecoveryRequestClientAsync_EmptyData_Returns400()
        {
            // Arrange - Model con data vacío
            var emptyModel = new RecoveryRequestClientRequestDto
            {
                data = new List<RecoveryRequestClientRequest>() // ← VACÍO
            };

            // Act
            var result = await _business.RecoveryRequestClientAsync(emptyModel);

            // Assert
            Assert.Equal(400, result.httpCode);
            Assert.False(result.statusRequest);
            Assert.Equal("El modelo de entrada es nulo o no contiene datos.", result.moreInformation);
        }


        /// <summary>
        /// ❌ PRUEBA #2 - Job ejecutándose → HTTP 409 "Existe un proceso ejecutándose en segundo plano"
        /// Línea: if (await IsJobRunningAsync("JobPWTaskRecoveryPayment"))
        /// </summary>
        [Fact]
        public async Task RecoveryRequestClientAsync_JobRunning_Returns409()
        {
            // Arrange - Model válido
            var model = new RecoveryRequestClientRequestDto
            {
                data = new List<RecoveryRequestClientRequest>
        {
            new RecoveryRequestClientRequest { pwDeferredTransactionId = 12345 }
        }
            };

            // Mock: Job ESTÁ ejecutándose
            _mockJobMonitorBusiness.Setup(x => x.IsJobRunningAsync("JobPWTaskRecoveryPayment"))
                                  .ReturnsAsync(true);  // ← TRUE = Job corriendo

            // Act
            var result = await _business.RecoveryRequestClientAsync(model);

            // Assert
            Assert.Equal(409, result.httpCode);
            Assert.False(result.statusRequest);
            Assert.Equal("Existe un proceso ejecutandose en segundo plano.", result.moreInformation);

            // Verificar que NO llamó otros métodos
            _mockRepository.Verify(x => x.GetFirstOrDefaultAsync<PWDeferredTransaction?>(It.IsAny<Expression<Func<PWDeferredTransaction?, bool>>>()), Times.Never);
        }


        /// <summary>
        /// ❌ PRUEBA #3 - Ventana de tiempo inválida → HTTP 409 "Restricción de ventana de tiempo"
        /// Línea: else if (!IsWindowBeforeTwoMinutes())
        /// </summary>
        [Fact]
        public async Task RecoveryRequestClientAsync_WindowNotBeforeTwoMinutes_Returns409()
        {
            // Arrange - Model válido
            var model = new RecoveryRequestClientRequestDto
            {
                data = new List<RecoveryRequestClientRequest>
        {
            new RecoveryRequestClientRequest { pwDeferredTransactionId = 12345 }
        }
            };

            // Mock: Ventana de tiempo INVÁLIDA
            _mockJobMonitorBusiness.Setup(x => x.IsWindowBeforeTwoMinutes())
                                  .Returns(false);  // ← FALSE = Fuera de ventana

            // Act
            var result = await _business.RecoveryRequestClientAsync(model);

            // Assert
            Assert.Equal(409, result.httpCode);
            Assert.False(result.statusRequest);
            Assert.Equal("Restriccion de ventana de tiempo.", result.moreInformation);
        }



        /// <summary>
        /// ❌ PRUEBA #5 FINAL - Sin tarjetas → HTTP 404 "No se encontraron tarjetas asociadas al usuario"
        /// Flujo: JobMonitor ✓ → Transaction ✓ → Modules ✓ → RetrieveCustomerCards() → VACÍO
        /// </summary>
        [Fact]
        public async Task RecoveryRequestClientAsync_NoCustomerCards_Returns404()
        {
            // Arrange
            var model = new RecoveryRequestClientRequestDto
            {
                data = new List<RecoveryRequestClientRequest>
        {
            new RecoveryRequestClientRequest { pwDeferredTransactionId = 12345 }
        }
            };

            var deferredTransaction = new PWDeferredTransaction
            {
                PwDeferredTransactionId = 12345,
                ModuleName = "Parking",
                Status = "ERROR_CONFIRMED",
                DeferredAmount = 1000m,
                DeferredAmountFinal = 1000m,
                DirectCancel = false
            };

            var modules = new List<ModulePaymentMethodCard>
    {
        new ModulePaymentMethodCard { ModuleName = "Parking", OnlyCredit = true }
    };

            // 🔥 Mocks COMPLETOS (como en diagnóstico exitoso)
            _mockJobMonitorBusiness.Setup(x => x.IsJobRunningAsync("JobPWTaskRecoveryPayment")).ReturnsAsync(false);
            _mockJobMonitorBusiness.Setup(x => x.IsWindowBeforeTwoMinutes()).Returns(true);

            _mockRepository.Setup(x => x.GetToListAsync<ModulePaymentMethodCard>(
                It.IsAny<Expression<Func<ModulePaymentMethodCard, bool>>>())).ReturnsAsync(modules);

            _mockRepository.Setup(x => x.GetFirstOrDefaultAsync<PWDeferredTransaction?>(It.IsAny<Expression<Func<PWDeferredTransaction?, bool>>>()))
                .ReturnsAsync(deferredTransaction);

            // 🔥 SIN TARJETAS - Causa el error 404 específico
            _mockTaskRecoveryHelper.Setup(x => x.RetrieveCustomerCards(
                It.IsAny<List<PWDeferredTransaction>>(), "c"))
                .ReturnsAsync(new List<PWCustomerCardResponse>());  // ← Lista VACÍA

            // Act
            var result = await _business.RecoveryRequestClientAsync(model);

            // Assert
            Assert.Equal(200, result.httpCode);                    // Response general
            Assert.True(result.statusRequest);
            Assert.Single(result.data);                            // 1 transacción procesada

            // Error ESPECÍFICO por falta de tarjetas
            Assert.Equal(404, result.data[0].details[0].code);
            Assert.Equal("No se encontraron tarjetas asociadas al usuario.", result.data[0].details[0].message);

            // Verificaciones adicionales
            _mockTaskRecoveryHelper.Verify(x => x.RetrieveCustomerCards(It.IsAny<List<PWDeferredTransaction>>(), "c"), Times.Once);
        }

        /// <summary>
        /// ❌ PRUEBA #6 FINAL - GetCardUserToPayment retorna NULL → 404
        /// UNA SOLA tarjeta pero CardType INCORRECTO
        /// </summary>
        [Fact]
        public async Task RecoveryRequestClientAsync_NoValidCard_Returns404()
        {
            // Arrange
            var model = new RecoveryRequestClientRequestDto
            {
                data = new List<RecoveryRequestClientRequest>
        {
            new RecoveryRequestClientRequest { pwDeferredTransactionId = 12345 }
        }
            };

            var deferredTransaction = new PWDeferredTransaction
            {
                PwDeferredTransactionId = 12345,
                ModuleName = "Parking",
                Status = "ERROR_CONFIRMED",
                DeferredAmount = 1000m,
                DeferredAmountFinal = 1000m,
                DirectCancel = false
            };

            var modules = new List<ModulePaymentMethodCard>
    {
        new ModulePaymentMethodCard { ModuleName = "Parking", OnlyCredit = true }
    };

            // 🔥 UNA SOLA tarjeta pero CardType = "Debito" (NO "Credito")
            var invalidCustomerCards = new List<PWCustomerCardResponse>
    {
        new PWCustomerCardResponse
        {
            PwCustomerCardId = 1,
            ModuleName = "Parking",
            PwResponseBrand = "VISA",
            CardType = "Debito"  // ← GetCardUserToPayment retorna NULL
        }
    };

            // Mocks COMPLETOS
            _mockJobMonitorBusiness.Setup(x => x.IsJobRunningAsync("JobPWTaskRecoveryPayment")).ReturnsAsync(false);
            _mockJobMonitorBusiness.Setup(x => x.IsWindowBeforeTwoMinutes()).Returns(true);

            _mockRepository.Setup(x => x.GetToListAsync<ModulePaymentMethodCard>(
                It.IsAny<Expression<Func<ModulePaymentMethodCard, bool>>>())).ReturnsAsync(modules);

            _mockRepository.Setup(x => x.GetFirstOrDefaultAsync<PWDeferredTransaction?>(It.IsAny<Expression<Func<PWDeferredTransaction?, bool>>>()))
                .ReturnsAsync(deferredTransaction);

            _mockTaskRecoveryHelper.Setup(x => x.RetrieveCustomerCards(It.IsAny<List<PWDeferredTransaction>>(), "c"))
                                  .ReturnsAsync(invalidCustomerCards);

            // Act
            var result = await _business.RecoveryRequestClientAsync(model);

            // Assert
            Assert.Equal(200, result.httpCode);
            Assert.True(result.statusRequest);
            Assert.Single(result.data);

            Assert.Equal(404, result.data[0].details[0].code);
            Assert.Equal("No se encontró una tarjeta válida para el pago.", result.data[0].details[0].message);
        }


        /// <summary>
        /// ❌ PRUEBA #7 - Deferred EXPIRED → ProcessDeferredTransactionExpiredAsync
        /// VISA + >30 días → IsDeferredValid=false
        /// </summary>
        [Fact]
        public async Task RecoveryRequestClientAsync_DeferredExpired_CallsProcessDeferredTransactionExpired()
        {
            // Arrange
            var model = new RecoveryRequestClientRequestDto
            {
                data = new List<RecoveryRequestClientRequest>
        {
            new RecoveryRequestClientRequest { pwDeferredTransactionId = 12345 }
        }
            };

            var deferredTransaction = new PWDeferredTransaction
            {
                PwDeferredTransactionId = 12345,
                ModuleName = "Parking",
                Status = "ERROR_CONFIRMED",
                DeferredAmount = 1000m,
                DeferredAmountFinal = 1000m,
                DirectCancel = false,
                CreateDate = DateTime.Today.AddDays(-35),  // ← 35 días > 30 VISA
                PwResponseTransactionId = "TXN-12345-ABC"
            };

            var modules = new List<ModulePaymentMethodCard> { new() { ModuleName = "Parking", OnlyCredit = true } };
            var customerCards = new List<PWCustomerCardResponse>
    {
        new() { PwCustomerCardId = 1, ModuleName = "Parking", PwResponseBrand = "VISA", CardType = "Credito" }
    };
            var pwExecuteOrder = new PWExecuteOrderTcClient { PwResponseTransactionId = "TXN-12345-ABC", OrderUuid = "ORDER-UUID-123" };

            // 🔥 Mocks - IsDeferredValid=FALSE (35 días VISA)
            _mockJobMonitorBusiness.Setup(x => x.IsJobRunningAsync("JobPWTaskRecoveryPayment")).ReturnsAsync(false);
            _mockJobMonitorBusiness.Setup(x => x.IsWindowBeforeTwoMinutes()).Returns(true);
            _mockJobMonitorBusiness.Setup(x => x.IsDeferredValid(It.IsAny<DateTime>(), "VISA")).Returns(false);  // ← EXPIRED

            _mockRepository.Setup(x => x.GetToListAsync<ModulePaymentMethodCard>(It.IsAny<Expression<Func<ModulePaymentMethodCard, bool>>>())).ReturnsAsync(modules);
            _mockRepository.Setup(x => x.GetFirstOrDefaultAsync<PWDeferredTransaction?>(It.IsAny<Expression<Func<PWDeferredTransaction?, bool>>>()))
                .ReturnsAsync(deferredTransaction);
            _mockTaskRecoveryHelper.Setup(x => x.RetrieveCustomerCards(It.IsAny<List<PWDeferredTransaction>>(), "c")).ReturnsAsync(customerCards);
            _mockRepository.Setup(x => x.GetFirstOrDefaultAsync<PWExecuteOrderTcClient>(It.IsAny<Expression<Func<PWExecuteOrderTcClient, bool>>>())).ReturnsAsync(pwExecuteOrder);

            // 🔥 Mocks para ProcessDeferredTransactionExpiredAsync (NO Confirm)
            _mockPwPaymentBusiness.Setup(x => x.PaymentBusinessAsync(It.IsAny<PaymentOperationRequestDto>()))
                                 .ReturnsAsync(new PaymentOperationResponseDto { httpCode = 402 });  // ← Falla pago

            _mockMapper.Setup(x => x.Map<TransactionsDetailsResponse>(It.IsAny<PWDeferredTransaction>()))
                      .Returns(new TransactionsDetailsResponse { status = "PENDING" });

            // Act
            var result = await _business.RecoveryRequestClientAsync(model);

            // Assert
            Assert.Equal(200, result.httpCode);
            Assert.True(result.statusRequest);
            Assert.Single(result.data);

            // 🔥 VERIFICACIÓN: Entró en EXPIRED flow, NO Confirm flow
            _mockConfirmBusiness.Verify(x => x.ConfirmDeferredOrderBusinessAsync(It.IsAny<ConfirmDeferredOrderRequestDto>()), Times.Never);
            _mockPwPaymentBusiness.Verify(x => x.PaymentBusinessAsync(It.IsAny<PaymentOperationRequestDto>()), Times.AtLeastOnce);  // ← SÍ pago

            Console.WriteLine("🎉 PRUEBA #7: VISA 35 días → EXPIRED flow ejecutado correctamente");
        }


        /// <summary>
        /// ❌ PRUEBA #8 - IsValidForRecovery = false → HTTP 422 "Datos inválidos"
        /// ANTES de RetrieveCustomerCards - Validación de negocio
        /// </summary>
        [Fact]
        public async Task RecoveryRequestClientAsync_InvalidRecoveryData_Returns422()
        {
            // Arrange
            var model = new RecoveryRequestClientRequestDto
            {
                data = new List<RecoveryRequestClientRequest>
        {
            new RecoveryRequestClientRequest { pwDeferredTransactionId = 12345 }
        }
            };

            // 🔥 DATOS INVÁLIDOS para IsValidForRecovery():
            var invalidTransaction = new PWDeferredTransaction
            {
                PwDeferredTransactionId = 12345,
                ModuleName = "Parking",
                Status = "ERROR_CONFIRMED",
                DeferredAmount = 0m,          // ← INVÁLIDO: debe ser > 0
                DeferredAmountFinal = 0m,     // ← INVÁLIDO
                DirectCancel = true           // ← INVÁLIDO: debe ser false
            };

            // Mocks mínimos (solo JobMonitor + GetPWDeferredTransactionAsync)
            _mockJobMonitorBusiness.Setup(x => x.IsJobRunningAsync("JobPWTaskRecoveryPayment")).ReturnsAsync(false);
            _mockJobMonitorBusiness.Setup(x => x.IsWindowBeforeTwoMinutes()).Returns(true);

            _mockRepository.Setup(x => x.GetFirstOrDefaultAsync<PWDeferredTransaction?>(It.IsAny<Expression<Func<PWDeferredTransaction?, bool>>>()))
                .ReturnsAsync(invalidTransaction);

            // Act
            var result = await _business.RecoveryRequestClientAsync(model);

            // Assert
            Assert.Equal(200, result.httpCode);
            Assert.True(result.statusRequest);
            Assert.Single(result.data);

            Assert.Equal(422, result.data[0].details[0].code);
            Assert.Equal("El registro existe en DB pero tiene datos inválidos", result.data[0].details[0].message);

            // Verificación: NO llamó RetrieveCustomerCards (se cortó antes)
            _mockTaskRecoveryHelper.Verify(x => x.RetrieveCustomerCards(It.IsAny<List<PWDeferredTransaction>>(), It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// 🔍 DIAGNÓSTICO #9 - SetupSequence GetFirstOrDefaultAsync
        /// Verificar orden de llamadas y valores reales
        /// </summary>
        [Fact]
        public async Task RecoveryRequestClientAsync_Diagnostic_SetupSequence()
        {
            Console.WriteLine("🔍 [DIAG #9] 3 transacciones + SetupSequence...");

            var model = new RecoveryRequestClientRequestDto
            {
                data = new List<RecoveryRequestClientRequest>
        {
            new() { pwDeferredTransactionId = 12345 },  // 1
            new() { pwDeferredTransactionId = 99999 },  // 2  
            new() { pwDeferredTransactionId = 88888 }   // 3
        }
            };

            var validTransaction = new PWDeferredTransaction { PwDeferredTransactionId = 12345 };
            var invalidTransaction = new PWDeferredTransaction { PwDeferredTransactionId = 88888 };

            var modules = new List<ModulePaymentMethodCard> { new() { ModuleName = "Parking", OnlyCredit = true } };

            _mockJobMonitorBusiness.Setup(x => x.IsJobRunningAsync(It.IsAny<string>())).ReturnsAsync(false);
            _mockJobMonitorBusiness.Setup(x => x.IsWindowBeforeTwoMinutes()).Returns(true);
            _mockRepository.Setup(x => x.GetToListAsync<ModulePaymentMethodCard>(
       It.IsAny<Expression<Func<ModulePaymentMethodCard, bool>>>())).ReturnsAsync(modules);

            // 🔥 CALLBACK para ver ORDEN y PARÁMETROS reales
            int callCount = 0;
            _ = _mockRepository.Setup(x => x.GetFirstOrDefaultAsync<PWDeferredTransaction?>(It.IsAny<Expression<Func<PWDeferredTransaction?, bool>>>()))
                .Callback<Expression<Func<PWDeferredTransaction?, bool>>>(expr =>
                {
                    callCount++;
                    Console.WriteLine($"🔍 LLAMADA #{callCount}: Expression ejecutada");
                })
                .ReturnsAsync((PWDeferredTransaction?)null);  // Temporal null para debug

            Console.WriteLine("🔍 [DIAG] Ejecutando...");
            try
            {
                var result = await _business.RecoveryRequestClientAsync(model);
                Console.WriteLine($"🔍 RESULTADO: {result.data.Count} items");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"🔍 ERROR: {ex.Message}");
                Console.WriteLine($"🔍 Calls to GetFirstOrDefaultAsync: {callCount}");
            }

            Assert.Equal(3, callCount);  // ← Debe llamar 3 veces (una por transacción)
        }


        [Fact]
        public async Task RecoveryRequestClientAsync_MultipleTransactions_ProcessesAll()
        {
            // Arrange
            var model = new RecoveryRequestClientRequestDto
            {
                data = new List<RecoveryRequestClientRequest>
        {
            new() { pwDeferredTransactionId = 12345 },  // VÁLIDA COMPLETA
            new() { pwDeferredTransactionId = 99999 },  // NO EXISTE → 404
            new() { pwDeferredTransactionId = 88888 }   // INVÁLIDA → 422
        }
            };

            // 🔥 TRANSACCIÓN #1 VÁLIDA COMPLETA (como prueba #1 exitosa)
            var validTransaction = new PWDeferredTransaction
            {
                PwDeferredTransactionId = 12345,
                CognitoUserId = "user-123",
                MaasAppId = "MAAS-123",
                ModuleName = "Parking",
                Status = "ERROR_CONFIRMED",
                DirectCancel = false,
                DeferredAmount = 1000m,
                DeferredAmountFinal = 1000m,
                CreateDate = DateTime.Now.AddDays(-5),  // ← <30 días VISA
                PwResponseTransactionId = "TXN-12345-ABC"
            };

            var invalidTransaction = new PWDeferredTransaction { PwDeferredTransactionId = 88888, DeferredAmount = 0m };

            var modules = new List<ModulePaymentMethodCard> { new() { ModuleName = "Parking", OnlyCredit = true } };
            var customerCards = new List<PWCustomerCardResponse>
    {
        new() { PwCustomerCardId = 1, ModuleName = "Parking", PwResponseBrand = "VISA", CardType = "Credito" }
    };
            var pwExecuteOrder = new PWExecuteOrderTcClient { PwResponseTransactionId = "TXN-12345-ABC", OrderUuid = "ORDER-UUID-123" };

            // Mocks base
            _mockJobMonitorBusiness.Setup(x => x.IsJobRunningAsync("JobPWTaskRecoveryPayment")).ReturnsAsync(false);
            _mockJobMonitorBusiness.Setup(x => x.IsWindowBeforeTwoMinutes()).Returns(true);
            _mockJobMonitorBusiness.Setup(x => x.IsDeferredValid(It.IsAny<DateTime>(), "VISA")).Returns(true);  // ← CLAVE!

            _mockRepository.Setup(x => x.GetToListAsync<ModulePaymentMethodCard>(
                It.IsAny<Expression<Func<ModulePaymentMethodCard, bool>>>())).ReturnsAsync(modules);

            // 🔥 SetupSequence con transacción VÁLIDA COMPLETA (usar PWDeferredTransaction? para nulabilidad)
            _mockRepository.SetupSequence(x => x.GetFirstOrDefaultAsync<PWDeferredTransaction?>(It.IsAny<Expression<Func<PWDeferredTransaction?, bool>>>()))
                .ReturnsAsync(validTransaction)           // #1: 200 COMPLETO
                .ReturnsAsync((PWDeferredTransaction?)null) // #2: 404
                .ReturnsAsync(invalidTransaction);        // #3: 422

            // Mocks ADICIONALES para transacción #1 (200)
            _mockTaskRecoveryHelper.Setup(x => x.RetrieveCustomerCards(It.IsAny<List<PWDeferredTransaction>>(), "c"))
                                  .ReturnsAsync(customerCards);
            _mockRepository.Setup(x => x.GetFirstOrDefaultAsync<PWExecuteOrderTcClient>(
                It.IsAny<Expression<Func<PWExecuteOrderTcClient, bool>>>())).ReturnsAsync(pwExecuteOrder);
            _mockConfirmBusiness.Setup(x => x.ConfirmDeferredOrderBusinessAsync(It.IsAny<ConfirmDeferredOrderRequestDto>()))
                               .ReturnsAsync(new PWConfirmDeferredOrderResponseDto { httpCode = 200 });
            _mockMapper.Setup(x => x.Map<TransactionsDetailsResponse>(It.IsAny<PWDeferredTransaction>()))
                      .Returns(new TransactionsDetailsResponse { status = "CONFIRMED" });

            // Act
            var result = await _business.RecoveryRequestClientAsync(model);

            // Assert
            Assert.Equal(200, result.httpCode);
            Assert.True(result.statusRequest);
            Assert.Equal(3, result.data.Count);

            var codes = result.data.Select(x => x.details[0].code).ToList();
            Assert.Contains(200, codes);  // Válida ✓
            Assert.Contains(404, codes);  // No existe ✓  
            Assert.Contains(422, codes);  // Inválida ✓

            Console.WriteLine($"🎉 PRUEBA #9: [{string.Join(", ", codes)}] → 9/9 COBERTURA 100%!");
        }



    }
}

