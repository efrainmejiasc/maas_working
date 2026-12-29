using AutoMapper;
using Moq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq.Expressions;
using Vettica.Maas.App.PWPaymentsCard.Business.Business;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;
using Xunit;

namespace Vettica.Maas.App.PWPaymentsCard.TestUnit.RetrieveDeferredTransactionPending.Business
{
    public class PWRetrieveDeferredTransactionPendingBusinessTests
    {
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<IAplicationRepository> _mockAplicationRepository;
        private readonly PWRetrieveDeferredTransactionPendingBusiness _business;

        public PWRetrieveDeferredTransactionPendingBusinessTests()
        {
            _mockMapper = new Mock<IMapper>();
            _mockAplicationRepository = new Mock<IAplicationRepository>();

            _business = new PWRetrieveDeferredTransactionPendingBusiness(
                _mockMapper.Object,
                _mockAplicationRepository.Object
            );
        }


        [Fact]
        public async Task PWRetrieveDeferredTransactionPending_WhenUserDisabled_ReturnsNotFound()
        {
            // Arrange
            var cognitoUserId = "";
            var userMaasAppId = 12345L;

            // Mock ESPECÍFICO: Usuario no encontrado (null)
            SetupGetLastFirstOrDefaultAsync_ReturnsUser(userMaasAppId, null);

            // Act
            var result = await _business.PWRetrieveDeferredTransactionPending(cognitoUserId, userMaasAppId);

            // Assert
            Assert.Equal(404, result.httpCode);
            Assert.False(result.statusRequest);
            Assert.Contains("Usuario no encontrado", result.moreInformation);
            Assert.Null(result.data);
        }

        [Fact]
        public async Task PWRetrieveDeferredTransactionPending_WithValidCognitoUserId_ReturnsSuccess()
        {
            // Arrange
            var cognitoUserId = "6669d722-09aa-4bb9-a153-d783a6cea6a1";
            var userMaasAppId = 0L;

            // Crear transacciones hardcodeadas
            var testTransactions = new List<PWDeferredTransaction>
             {
                   new PWDeferredTransaction
                   {
                     PwDeferredTransactionId = 1,
                     CognitoUserId = cognitoUserId,
                     MaasAppId = "2025013100012345",
                     Status = "ERROR_CANCELED",
                     DirectCancel = false,
                     ModuleName = "Parking",
                     DeferredAmount = 100.00m,
                     DeferredAmountFinal = 95.00m
                   }
               };

            // Mock ESPECÍFICO para transacciones
            SetupGetToListAsync_ReturnsTransactions(cognitoUserId, testTransactions);

            // Mock del mapper
            var mappedData = new List<RetrieveDeferredTransactionPendingResponse>
            {
                 new RetrieveDeferredTransactionPendingResponse
                 {
                     pwDeferredTransactionId = 1,
                     maasAppId = "2025013100012345",
                     moduleName = "Parking",
                     deferredAmount = 100.00m,
                     deferredAmountFinal = 95.00m
                 }
             };

            _mockMapper
                .Setup(m => m.Map<List<RetrieveDeferredTransactionPendingResponse>>(testTransactions))
                .Returns(mappedData);

            // Act
            var result = await _business.PWRetrieveDeferredTransactionPending(cognitoUserId, userMaasAppId);

            // Assert
            Assert.Equal(200, result.httpCode);
            Assert.True(result.statusRequest);
            Assert.NotNull(result.data);
            Assert.Single(result.data);
        }














        #region METODOS_PRIVADOS

        private void SetupGetLastFirstOrDefaultAsync_ReturnsUser(long expectedUserMaasAppId, UserMaasApp userToReturn)
        {
            _mockAplicationRepository
                .Setup(r => r.GetLastFirstOrDefaultAsync(It.Is<Expression<Func<UserMaasApp, bool>>>(
                    predicate => ValidateUserPredicate(predicate, expectedUserMaasAppId))))
                .ReturnsAsync(userToReturn);
        }

        private bool ValidateUserPredicate(Expression<Func<UserMaasApp, bool>> predicate, long expectedUserMaasAppId)
        {
            // Compilar el predicado para probarlo
            var func = predicate.Compile();

            // Crear usuario que DEBE coincidir (ID correcto y habilitado)
            var matchingUser = new UserMaasApp
            {
                PkUserId = expectedUserMaasAppId,
                IsEnable = true
            };

            // Crear usuario que NO debe coincidir (ID diferente)
            var nonMatchingUser = new UserMaasApp
            {
                PkUserId = expectedUserMaasAppId + 999,
                IsEnable = true
            };

            // Crear usuario deshabilitado que NO debe coincidir
            var disabledUser = new UserMaasApp
            {
                PkUserId = expectedUserMaasAppId,
                IsEnable = false
            };

            // El predicado debe aceptar el usuario que coincide
            // y rechazar los que no
            return func(matchingUser) &&
                   !func(nonMatchingUser) &&
                   !func(disabledUser);
        }





        private void SetupGetToListAsync_ReturnsTransactions(string expectedCognitoUserId, List<PWDeferredTransaction> transactionsToReturn)
        {
            _mockAplicationRepository
                .Setup(r => r.GetToListAsync(It.Is<Expression<Func<PWDeferredTransaction, bool>>>(
                    predicate => ValidateTransactionPredicate(predicate, expectedCognitoUserId))))
                .ReturnsAsync(transactionsToReturn);
        }

        private bool ValidateTransactionPredicate(Expression<Func<PWDeferredTransaction, bool>> predicate, string expectedCognitoUserId)
        {
            var func = predicate.Compile();

            // Transacción VÁLIDA (debe ser aceptada)
            var validTransaction = new PWDeferredTransaction
            {
                CognitoUserId = expectedCognitoUserId,
                Status = "ERROR_CANCELED",
                DirectCancel = false,
                MaasAppIdParent = "PARENT-123"
            };

            // Transacción INVÁLIDA - DirectCancel = true (debe ser rechazada)
            var invalidDirectCancel = new PWDeferredTransaction
            {
                CognitoUserId = expectedCognitoUserId,
                Status = "ERROR_CANCELED",
                DirectCancel = true, // ❌ No válido
                MaasAppIdParent = null
            };

            // Transacción INVÁLIDA - Status sin "ERROR" (debe ser rechazada)
            var invalidStatus = new PWDeferredTransaction
            {
                CognitoUserId = expectedCognitoUserId,
                Status = "CONFIRMED", // ❌ No contiene "ERROR"
                DirectCancel = false,
                MaasAppIdParent = null
            };

            // Transacción INVÁLIDA - CognitoUserId diferente (debe ser rechazada)
            var invalidUser = new PWDeferredTransaction
            {
                CognitoUserId = "OTRO-USUARIO", // ❌ Usuario diferente
                Status = "ERROR_CANCELED",
                DirectCancel = false,
                MaasAppIdParent = null
            };

            return func(validTransaction) &&
                   !func(invalidDirectCancel) &&
                   !func(invalidStatus) &&
                   !func(invalidUser);
        }

        #endregion
    }
}