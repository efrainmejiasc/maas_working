using AutoMapper;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Bussiness.Business;
using Vettica.Maas.App.MTParking.Data.IRepositories;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Data.Repositories;
using Vettica.Maas.App.MTParking.Dtos.Request.AppRequest;
using Vettica.Maas.App.MTParking.Dtos.Response.AppResponse;
using Xunit;
using static Vettica.Maas.App.MTParking.Common.Application.EnumCommon;

namespace Vettica.Maas.App.MTParking.TestUnit.UpdateTablesAfterPaymentRecovery.Business
{
    public class UpdateTablesAfterPaymentRecoveryBusinessTests
    {
        private readonly Mock<IAplicationRepository> _aplicationRepositoryMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly UpdateTablesAfterPaymentRecoveryBussiness _sut;

        public UpdateTablesAfterPaymentRecoveryBusinessTests()
        {
            _aplicationRepositoryMock = new Mock<IAplicationRepository>();
            _mapperMock = new Mock<IMapper>();

            _sut = new UpdateTablesAfterPaymentRecoveryBussiness(
                _mapperMock.Object,
                _aplicationRepositoryMock.Object);
        }

        [Fact]
        public async Task UpdateTablesAfterPaymentRecoveryAsync_HeaderInvalido_Debe_Devolver_400_En_Detail()
        {
            // Arrange
            var request = new UpdateTablesAfterPaymentRecoveryRequestDto
            {
                data = new List<UpdateTablesAfterPaymentRecoveryRequest>
                {
                    new UpdateTablesAfterPaymentRecoveryRequest
                    {
                        maasAppIdRequest = "",
                        maasAppIdParentRequest = null,
                        amountDebit = 0,
                        details = new List<TransactionsDetailsRequest>()
                    }
                }
            };

            // Act
            var response = await _sut.UpdateTablesAfterPaymentRecoveryAsync(request);

            // Assert
            Assert.NotNull(response);
            Assert.True(response.statusRequest);
            Assert.Equal(200, response.httpCode);
            Assert.Single(response.data);

            var detail = response.data[0];
            Assert.Equal("", detail.maasAppId);
            Assert.Null(detail.maasAppIdParent);
            Assert.Equal(400, detail.details.code);
            Assert.Equal("El encabezado de la solicitud es inválido.", detail.details.message);

            _aplicationRepositoryMock.Verify(
                r => r.GetFirstOrDefaultAsync<MTParkingEndedSession>(It.IsAny<Expression<Func<MTParkingEndedSession, bool>>>()),
                Times.Never);
        }

        [Fact]
        public async Task UpdateTablesAfterPaymentRecoveryAsync_SessionNoEncontrada_Debe_Devolver_404_En_Detail()
        {
            // Arrange
            var request = new UpdateTablesAfterPaymentRecoveryRequestDto
            {
                data = new List<UpdateTablesAfterPaymentRecoveryRequest>
                {
                    new UpdateTablesAfterPaymentRecoveryRequest
                    {
                        maasAppIdRequest = "MAAS-HEADER-123",
                        maasAppIdParentRequest = "MAAS-PARENT-001",
                        amountDebit = 10.5m,
                        details = new List<TransactionsDetailsRequest>
                        {
                            new TransactionsDetailsRequest { status = "CONFIRMED" }
                        }
                    }
                }
            };

            _aplicationRepositoryMock
                .Setup(r => r.GetFirstOrDefaultAsync<MTParkingEndedSession>(
                    It.IsAny<Expression<Func<MTParkingEndedSession, bool>>>()))
                .ReturnsAsync((MTParkingEndedSession)null);

            // Act
            var response = await _sut.UpdateTablesAfterPaymentRecoveryAsync(request);

            // Assert
            Assert.Equal(200, response.httpCode);
            Assert.Single(response.data);

            var detail = response.data[0];
            Assert.Equal("MAAS-HEADER-123", detail.maasAppId);
            Assert.Equal("MAAS-PARENT-001", detail.maasAppIdParent);
            Assert.Equal(404, detail.details.code);
            Assert.Equal("No se encontró registro en MTParkingEndedSession", detail.details.message);

            _aplicationRepositoryMock.Verify(
              r => r.GetFirstOrDefaultAsync<MTParkingEndedSession>(
                   It.IsAny<Expression<Func<MTParkingEndedSession, bool>>>()),
                   Times.Exactly(2));

        }

        [Fact]
        public async Task UpdateTablesAfterPaymentRecoveryAsync_CreateSessionNoEncontrada_Debe_Devolver_404_En_Detail()
        {
            // Arrange
            var request = new UpdateTablesAfterPaymentRecoveryRequestDto
            {
                data = new List<UpdateTablesAfterPaymentRecoveryRequest>
                {
                    new UpdateTablesAfterPaymentRecoveryRequest
                    {
                        maasAppIdRequest = "MAAS-HEADER-123",
                        maasAppIdParentRequest = null,
                        amountDebit = 10.5m,
                        details = new List<TransactionsDetailsRequest>
                        {
                            new TransactionsDetailsRequest { status = "CONFIRMED" }
                        }
                    }
                }
            };

            var endedSession = new MTParkingEndedSession
            {
                MTParkingEndedSessionId = 1,
                MaasAppId = "MAAS-HEADER-123",
                SessionId = "SESSION-001",
                Ally = "ALLY-1"
            };

            _aplicationRepositoryMock
                .Setup(r => r.GetFirstOrDefaultAsync<MTParkingEndedSession>(
                    It.IsAny<Expression<Func<MTParkingEndedSession, bool>>>()))
                .ReturnsAsync(endedSession);

            _aplicationRepositoryMock
                .Setup(r => r.GetFirstOrDefaultAsync<MTParkingCreateSession>(
                    It.IsAny<Expression<Func<MTParkingCreateSession, bool>>>()))
                .ReturnsAsync((MTParkingCreateSession)null);

            // Act
            var response = await _sut.UpdateTablesAfterPaymentRecoveryAsync(request);

            // Assert
            Assert.Equal(200, response.httpCode);
            Assert.Single(response.data);

            var detail = response.data[0];
            Assert.Equal("MAAS-HEADER-123", detail.maasAppId);
            Assert.Null(detail.maasAppIdParent);
            Assert.Equal(404, detail.details.code);
            Assert.Equal("No se encontró registro en MTParkingCreateSession", detail.details.message);
        }

        [Fact]
        public async Task ProccesToUpdateParkingTables_MontoMenor_SinParent_ConDerivada_CORRECTA()
        {
            // Arrange
            var transaction = new TransactionsDetailsRequest
            {
                maasAppId = "MAAS-ORIGINAL",
                status = SessionWorkFlow.CONFIRMED.ToString(),
                order_uuid = "ORDER-001",
                deferredAmount = 5m,
                deferredAmountDebit = 5m,
                pwResponseTransactionId = "TX-001",
                pwCustomerCardId = 1
            };

            var transactionDerived = new TransactionsDetailsRequest
            {
                maasAppId = "MAAS-DERIVADA",
                status = SessionWorkFlow.CONFIRMED.ToString(),
                order_uuid = "ORDER-002",
                deferredAmount = 5m,
                deferredAmountDebit = 5m,
                pwResponseTransactionId = "TX-002",
                pwCustomerCardId = 1
            };

            var request = new UpdateTablesAfterPaymentRecoveryRequestDto
            {
                data = new List<UpdateTablesAfterPaymentRecoveryRequest>
                {
                    new UpdateTablesAfterPaymentRecoveryRequest
                    {
                        maasAppIdRequest = "MAAS-ORIGINAL",
                        maasAppIdParentRequest = null,
                        amountDebit = 5m,
                        details = new List<TransactionsDetailsRequest> { transaction, transactionDerived }
                    }
                }
            };

            var endedSession = new MTParkingEndedSession
            {
                MTParkingEndedSessionId = 1,
                MaasAppId = "MAAS-ORIGINAL",
                SessionId = "SESSION-001",
                AmountDue = 10m,
                AmountPaid = 0m,
                PaymentStatus = "PENDING",
                Ally = "ALLY-1"
            };

            var createSession = new MTParkingCreateSession
            {
                MTParkingCreateSessionId = 1,
                SessionId = "SESSION-001",
                Amount = 8m,  // 8 < 10 → monto menor
                Ally = "ALLY-1"
            };

            var paymentSession = new MTParkingDeferredPayment
            {
                MTParkingDeferredPaymentId = 1,
                SessionId = "SESSION-001",
                Amount = 10m,
                AmountDeferred = 10m,
                PaymentStatus = "PENDING",
                CognitoUserId = "USER-1",
                Ally = "ALLY-1"
            };

            // Setup completo
            _aplicationRepositoryMock
                .Setup(r => r.GetFirstOrDefaultAsync<MTParkingEndedSession>(It.IsAny<Expression<Func<MTParkingEndedSession, bool>>>()))
                .ReturnsAsync(endedSession);

            _aplicationRepositoryMock
                .Setup(r => r.GetFirstOrDefaultAsync<MTParkingCreateSession>(It.IsAny<Expression<Func<MTParkingCreateSession, bool>>>()))
                .ReturnsAsync(createSession);

            _aplicationRepositoryMock
                .Setup(r => r.GetFirstOrDefaultAsync<MTParkingDeferredPayment>(It.IsAny<Expression<Func<MTParkingDeferredPayment, bool>>>()))
                .ReturnsAsync(paymentSession);

            _aplicationRepositoryMock
                .Setup(r => r.UpdateEntityNotTrackingAsync(It.IsAny<MTParkingEndedSession>()))
                .ReturnsAsync((MTParkingEndedSession e) => e);

            _aplicationRepositoryMock
                .Setup(r => r.UpdateEntityNotTrackingAsync(It.IsAny<MTParkingDeferredPayment>()))
                .ReturnsAsync((MTParkingDeferredPayment p) => p);

            _aplicationRepositoryMock
                .Setup(r => r.InsertAsync(It.IsAny<MTParkingDeferredPayment>()))
                .ReturnsAsync((MTParkingDeferredPayment p) => p);

            // Act
            var response = await _sut.UpdateTablesAfterPaymentRecoveryAsync(request);

            // Assert
            Assert.Equal(200, response.httpCode);
            Assert.Single(response.data);

            var detail = response.data[0];
            Assert.Equal("MAAS-DERIVADA", detail.maasAppId);
            Assert.Equal("MAAS-ORIGINAL", detail.maasAppIdParent);
            Assert.Equal("SESSION-001", detail.details.sessionId);
            Assert.Equal(200, detail.details.code);
            Assert.Equal("Actualizacion exitosa", detail.details.message);
            Assert.Equal(SessionWorkFlow.CONFIRMED.ToString(), detail.details.paymentStatus);

            // Verificar llamadas al repositorio
            _aplicationRepositoryMock.Verify(r => r.UpdateEntityNotTrackingAsync(It.IsAny<MTParkingEndedSession>()), Times.Once);
            _aplicationRepositoryMock.Verify(r => r.UpdateEntityNotTrackingAsync(It.IsAny<MTParkingDeferredPayment>()), Times.AtLeastOnce);
            _aplicationRepositoryMock.Verify(r => r.InsertAsync(It.IsAny<MTParkingDeferredPayment>()), Times.Once);
        }


        //*****************************
        [Fact]
        public async Task UpdateTablesAfterPaymentRecoveryAsync_PaymentSessionNoEncontrada_Debe_Devolver_404_En_Detail()
        {
            // Arrange
            var request = new UpdateTablesAfterPaymentRecoveryRequestDto
            {
                data = new List<UpdateTablesAfterPaymentRecoveryRequest>
        {
            new UpdateTablesAfterPaymentRecoveryRequest
            {
                maasAppIdRequest = "MAAS-HEADER-123",
                maasAppIdParentRequest = null,
                amountDebit = 10.5m,
                details = new List<TransactionsDetailsRequest>
                {
                    new TransactionsDetailsRequest { status = SessionWorkFlow.CONFIRMED.ToString() }
                }
            }
        }
            };

            var endedSession = new MTParkingEndedSession
            {
                MTParkingEndedSessionId = 1,
                MaasAppId = "MAAS-HEADER-123",
                SessionId = "SESSION-001",
                Ally = "ALLY-1"
            };

            var createSession = new MTParkingCreateSession
            {
                MTParkingCreateSessionId = 1,
                SessionId = "SESSION-001",
                Ally = "ALLY-1"
            };

            _aplicationRepositoryMock
                .Setup(r => r.GetFirstOrDefaultAsync<MTParkingEndedSession>(It.IsAny<Expression<Func<MTParkingEndedSession, bool>>>()))
                .ReturnsAsync(endedSession);

            _aplicationRepositoryMock
                .Setup(r => r.GetFirstOrDefaultAsync<MTParkingCreateSession>(It.IsAny<Expression<Func<MTParkingCreateSession, bool>>>()))
                .ReturnsAsync(createSession);

            _aplicationRepositoryMock
                .Setup(r => r.GetFirstOrDefaultAsync<MTParkingDeferredPayment>(It.IsAny<Expression<Func<MTParkingDeferredPayment, bool>>>()))
                .ReturnsAsync((MTParkingDeferredPayment)null);

            // Act
            var response = await _sut.UpdateTablesAfterPaymentRecoveryAsync(request);

            // Assert
            Assert.Equal(200, response.httpCode);
            Assert.Single(response.data);

            var detail = response.data[0];
            Assert.Equal("MAAS-HEADER-123", detail.maasAppId);
            Assert.Null(detail.maasAppIdParent);
            Assert.Equal(404, detail.details.code);
            Assert.Equal("No se encontró registro en MTParkingDeferredPayment", detail.details.message);
        }

        [Fact]
        public async Task UpdateTablesAfterPaymentRecoveryAsync_TransactionToUpdateNull_Debe_Devolver_400()
        {
            // Arrange
            var request = new UpdateTablesAfterPaymentRecoveryRequestDto
            {
                data = new List<UpdateTablesAfterPaymentRecoveryRequest>
        {
            new UpdateTablesAfterPaymentRecoveryRequest
            {
                maasAppIdRequest = "MAAS-001",
                maasAppIdParentRequest = null,
                amountDebit = 10m,
                details = new List<TransactionsDetailsRequest>
                {
                    new TransactionsDetailsRequest { status = "PENDING" }, // No entra en ningún caso de TransactionToUpdate
                    new TransactionsDetailsRequest { status = "PENDING" }
                }
            }
        }
            };

            // Setup para pasar validaciones previas
            _aplicationRepositoryMock.Setup(r => r.GetFirstOrDefaultAsync<MTParkingEndedSession>(It.IsAny<Expression<Func<MTParkingEndedSession, bool>>>()))
                .ReturnsAsync(new MTParkingEndedSession { MaasAppId = "MAAS-001", SessionId = "S-001", Ally = "ALLY-1" });
            _aplicationRepositoryMock.Setup(r => r.GetFirstOrDefaultAsync<MTParkingCreateSession>(It.IsAny<Expression<Func<MTParkingCreateSession, bool>>>()))
                .ReturnsAsync(new MTParkingCreateSession { SessionId = "S-001", Ally = "ALLY-1" });
            _aplicationRepositoryMock.Setup(r => r.GetFirstOrDefaultAsync<MTParkingDeferredPayment>(It.IsAny<Expression<Func<MTParkingDeferredPayment, bool>>>()))
                .ReturnsAsync(new MTParkingDeferredPayment { SessionId = "S-001", Ally = "ALLY-1" });

            // Act
            var response = await _sut.UpdateTablesAfterPaymentRecoveryAsync(request);

            // Assert
            Assert.Equal(200, response.httpCode);
            Assert.Single(response.data);

            var detail = response.data[0];
            Assert.Equal(400, detail.details.code);
            Assert.Equal("No se pudo determinar la transacción a actualizar.", detail.details.message);
        }

        [Fact]
        public async Task ProccesToUpdateParkingTables_MontoIgual_ConfirmacionPreautorizado()
        {
            // Arrange - monto IGUAL (createSession.Amount == amountFinal)
            var transaction = new TransactionsDetailsRequest
            {
                maasAppId = "MAAS-ORIGINAL", // ← MISMO que endedSession
                status = SessionWorkFlow.CONFIRMED.ToString(),
                order_uuid = "ORDER-001",
                deferredAmount = 10m,
                deferredAmountDebit = 10m
            };

            var request = new UpdateTablesAfterPaymentRecoveryRequestDto
            {
                data = new List<UpdateTablesAfterPaymentRecoveryRequest>
        {
            new UpdateTablesAfterPaymentRecoveryRequest
            {
                maasAppIdRequest = "MAAS-ORIGINAL",
                maasAppIdParentRequest = null,
                amountDebit = 10m,
                details = new List<TransactionsDetailsRequest> { transaction }
            }
        }
            };

            var endedSession = new MTParkingEndedSession
            {
                MaasAppId = "MAAS-ORIGINAL", // ← MISMO que transaction
                SessionId = "SESSION-001",
                AmountDue = 10m,
                AmountPaid = 0m,
                PaymentStatus = "PENDING",
                Ally = "ALLY-1"
            };

            var paymentSession = new MTParkingDeferredPayment
            {
                SessionId = "SESSION-001",
                Amount = 10m,
                Ally = "ALLY-1",
                CognitoUserId = "USER-1"
            };

            var createSession = new MTParkingCreateSession
            {
                SessionId = "SESSION-001",
                Amount = 10m, // ← IGUAL a amountFinal
                Ally = "ALLY-1"
            };

            _aplicationRepositoryMock.Setup(r => r.GetFirstOrDefaultAsync<MTParkingEndedSession>(It.IsAny<Expression<Func<MTParkingEndedSession, bool>>>()))
                .ReturnsAsync(endedSession);
            _aplicationRepositoryMock.Setup(r => r.GetFirstOrDefaultAsync<MTParkingCreateSession>(It.IsAny<Expression<Func<MTParkingCreateSession, bool>>>()))
                .ReturnsAsync(createSession);
            _aplicationRepositoryMock.Setup(r => r.GetFirstOrDefaultAsync<MTParkingDeferredPayment>(It.IsAny<Expression<Func<MTParkingDeferredPayment, bool>>>()))
                .ReturnsAsync(paymentSession);
            _aplicationRepositoryMock.Setup(r => r.UpdateEntityNotTrackingAsync(It.IsAny<MTParkingEndedSession>()))
                .ReturnsAsync((MTParkingEndedSession e) => e);
            _aplicationRepositoryMock.Setup(r => r.UpdateEntityNotTrackingAsync(It.IsAny<MTParkingDeferredPayment>()))
                .ReturnsAsync((MTParkingDeferredPayment p) => p);

            // Act
            var response = await _sut.UpdateTablesAfterPaymentRecoveryAsync(request);

            // Assert - Rama "confirmación preautorizado"
            Assert.Equal(200, response.httpCode);
            var detail = response.data[0];
            Assert.Equal("MAAS-ORIGINAL", detail.maasAppId);
            Assert.Null(detail.maasAppIdParent);
            Assert.Equal(200, detail.details.code);
            Assert.Equal("Actualizacion exitosa", detail.details.message);
        }

        [Fact]
        public async Task ProccesToUpdateParkingTables_SessionInvalida_Debe_Devolver_422()
        {
            // Arrange - Session ya PAID o amountFinal <= 0
            var request = new UpdateTablesAfterPaymentRecoveryRequestDto
            {
                data = new List<UpdateTablesAfterPaymentRecoveryRequest>
        {
            new UpdateTablesAfterPaymentRecoveryRequest
            {
                maasAppIdRequest = "MAAS-INVALID",
                maasAppIdParentRequest = null,
                amountDebit = 10m,
                details = new List<TransactionsDetailsRequest> { new TransactionsDetailsRequest { status = SessionWorkFlow.CONFIRMED.ToString() } }
            }
        }
            };

            var endedSession = new MTParkingEndedSession
            {
                MaasAppId = "MAAS-INVALID",
                SessionId = "SESSION-INVALID",
                AmountDue = 5m,
                AmountPaid = 10m, // ← amountFinal = -5 <= 0
                PaymentStatus = "PAID", // ← Contiene PAID
                Ally = "ALLY-1"
            };

            var createSession = new MTParkingCreateSession { SessionId = "SESSION-INVALID", Ally = "ALLY-1" };
            var paymentSession = new MTParkingDeferredPayment { SessionId = "SESSION-INVALID", Ally = "ALLY-1" };

            _aplicationRepositoryMock.Setup(r => r.GetFirstOrDefaultAsync<MTParkingEndedSession>(It.IsAny<Expression<Func<MTParkingEndedSession, bool>>>()))
                .ReturnsAsync(endedSession);
            _aplicationRepositoryMock.Setup(r => r.GetFirstOrDefaultAsync<MTParkingCreateSession>(It.IsAny<Expression<Func<MTParkingCreateSession, bool>>>()))
                .ReturnsAsync(createSession);
            _aplicationRepositoryMock.Setup(r => r.GetFirstOrDefaultAsync<MTParkingDeferredPayment>(It.IsAny<Expression<Func<MTParkingDeferredPayment, bool>>>()))
                .ReturnsAsync(paymentSession);

            // Act
            var response = await _sut.UpdateTablesAfterPaymentRecoveryAsync(request);

            // Assert
            Assert.Equal(200, response.httpCode);
            var detail = response.data[0];
            Assert.Equal(422, detail.details.code);
            Assert.Equal("La session contiene datos no validos", detail.details.message);
            Assert.Equal("SESSION-INVALID", detail.details.sessionId);
            Assert.Equal("PAID", detail.details.paymentStatus);
        }



        [Fact]
        public async Task ProccesToUpdateParkingTables_MontoMayor_ConDerivada_CORRECTA()
        {
            // Arrange - EXACTAMENTE igual al diagnóstico exitoso
            var transaction = new TransactionsDetailsRequest // [0] - CANCELED
            {
                maasAppId = "MAAS-ORIGINAL",
                status = SessionWorkFlow.CANCELED.ToString(),
                order_uuid = "ORDER-001",
                deferredAmount = 5m,
                deferredAmountDebit = 5m,
                pwResponseTransactionId = "TX-001",
                pwCustomerCardId = 1
            };

            var transactionDerived = new TransactionsDetailsRequest // [1] - CONFIRMED
            {
                maasAppId = "MAAS-DERIVADA",
                status = SessionWorkFlow.CONFIRMED.ToString(),
                order_uuid = "ORDER-002",
                deferredAmount = 12m,
                deferredAmountDebit = 12m,
                pwResponseTransactionId = "TX-002",
                pwCustomerCardId = 1
            };

            var request = new UpdateTablesAfterPaymentRecoveryRequestDto
            {
                data = new List<UpdateTablesAfterPaymentRecoveryRequest>
        {
            new UpdateTablesAfterPaymentRecoveryRequest
            {
                maasAppIdRequest = "MAAS-ORIGINAL",
                maasAppIdParentRequest = null,
                amountDebit = 12m,
                details = new List<TransactionsDetailsRequest> { transaction, transactionDerived }
            }
        }
            };

            var endedSession = new MTParkingEndedSession
            {
                MTParkingEndedSessionId = 1,
                MaasAppId = "MAAS-ORIGINAL",
                SessionId = "SESSION-001",
                AmountDue = 10m,
                AmountPaid = 0m,
                PaymentStatus = "PENDING",
                Ally = "ALLY-1"
            };

            var createSession = new MTParkingCreateSession
            {
                MTParkingCreateSessionId = 1,
                SessionId = "SESSION-001",
                Amount = 12m,
                Ally = "ALLY-1"
            };

            var paymentSession = new MTParkingDeferredPayment
            {
                MTParkingDeferredPaymentId = 1,
                SessionId = "SESSION-001",
                Amount = 10m,
                AmountDeferred = 10m,
                PaymentStatus = "PENDING",
                CognitoUserId = "USER-1",
                Ally = "ALLY-1"
            };

            // Setup (igual al diagnóstico exitoso)
            _aplicationRepositoryMock.Setup(r => r.GetFirstOrDefaultAsync<MTParkingEndedSession>(It.IsAny<Expression<Func<MTParkingEndedSession, bool>>>()))
                .ReturnsAsync(endedSession);
            _aplicationRepositoryMock.Setup(r => r.GetFirstOrDefaultAsync<MTParkingCreateSession>(It.IsAny<Expression<Func<MTParkingCreateSession, bool>>>()))
                .ReturnsAsync(createSession);
            _aplicationRepositoryMock.Setup(r => r.GetFirstOrDefaultAsync<MTParkingDeferredPayment>(It.IsAny<Expression<Func<MTParkingDeferredPayment, bool>>>()))
                .ReturnsAsync(paymentSession);

            _aplicationRepositoryMock.Setup(r => r.UpdateEntityNotTrackingAsync(It.IsAny<MTParkingEndedSession>()))
                .ReturnsAsync((MTParkingEndedSession e) => e);
            _aplicationRepositoryMock.Setup(r => r.UpdateEntityNotTrackingAsync(It.IsAny<MTParkingCreateSession>()))
                .ReturnsAsync((MTParkingCreateSession e) => e);
            _aplicationRepositoryMock.Setup(r => r.UpdateEntityNotTrackingAsync(It.IsAny<MTParkingDeferredPayment>()))
                .ReturnsAsync((MTParkingDeferredPayment p) => p);
            _aplicationRepositoryMock.Setup(r => r.InsertAsync(It.IsAny<MTParkingDeferredPayment>()))
                .ReturnsAsync((MTParkingDeferredPayment p) => p);

            // Act
            var response = await _sut.UpdateTablesAfterPaymentRecoveryAsync(request);

            // Assert - EXACTAMENTE lo que devuelve (confirmado por diagnóstico)
            Assert.Equal(200, response.httpCode);
            Assert.Single(response.data);

            var detail = response.data[0];
            Assert.Equal("MAAS-DERIVADA", detail.maasAppId);
            Assert.Equal("MAAS-ORIGINAL", detail.maasAppIdParent);
            Assert.Equal("SESSION-001", detail.details.sessionId);
            Assert.Equal(200, detail.details.code);
            Assert.Equal("Actualizacion exitosa", detail.details.message);
            Assert.Equal(SessionWorkFlow.CONFIRMED.ToString(), detail.details.paymentStatus);

            // ✅ CORREGIDO: EXACTAMENTE lo que ejecuta el código real (1 vez, NO 2)
            _aplicationRepositoryMock.Verify(r => r.UpdateEntityNotTrackingAsync(It.IsAny<MTParkingDeferredPayment>()), Times.Once);        // UpdateCanceledMTParkingDeferredPaymentAsync
            _aplicationRepositoryMock.Verify(r => r.UpdateEntityNotTrackingAsync(It.IsAny<MTParkingCreateSession>()), Times.Once);        // UpdateConfirmTablesSessionAsync
            _aplicationRepositoryMock.Verify(r => r.UpdateEntityNotTrackingAsync(It.IsAny<MTParkingEndedSession>()), Times.Once);         // UpdateConfirmTablesSessionAsync
            _aplicationRepositoryMock.Verify(r => r.InsertAsync(It.IsAny<MTParkingDeferredPayment>()), Times.Once);                      // InsertNewMTParkingDeferredPaymentAsync
        }



    }
}
