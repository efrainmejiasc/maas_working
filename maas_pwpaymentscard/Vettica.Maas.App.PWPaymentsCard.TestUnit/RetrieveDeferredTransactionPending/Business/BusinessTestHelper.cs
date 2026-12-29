using System;
using System.Collections.Generic;
using System.Linq;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;


namespace Vettica.Maas.App.PWPaymentsCard.TestUnit.RetrieveDeferredTransactionPending.Business
{
    public static class BusinessTestHelper
    {
        private static readonly Random _random = new Random();
        // Método 1: Crear usuario de prueba
        public static UserMaasApp CreateTestUserMaasApp(
        long pkUserId = 1,
        string cognitoUserIdString = "",  // Cambiar nombre para claridad
        bool isEnable = true)
        {
            Guid cognitoUserIdGuid;

            // Si nos pasan un string de GUID, parsearlo. Si no, crear nuevo.
            if (!string.IsNullOrEmpty(cognitoUserIdString) && Guid.TryParse(cognitoUserIdString, out var parsedGuid))
            {
                cognitoUserIdGuid = parsedGuid;
            }
            else
            {
                cognitoUserIdGuid = Guid.NewGuid();
            }

            return new UserMaasApp
            {
                PkUserId = pkUserId,
                CognitoUserId = cognitoUserIdGuid,  // Guid, no string
                IsEnable = isEnable,
                CreateDate = DateTime.Now.AddDays(-30)
            };
        }

        // Método 2: Crear transacción de prueba
        public static PWDeferredTransaction CreateTestTransaction(
            int transactionId = 1,
            string cognitoUserId = "test-user",
            string status = "ERROR_CANCELED",
            bool directCancel = false,
            string maasAppIdParent = null,
            string moduleName = "Parking")
        {
            var datePart = DateTime.Now.ToString("yyyyMMdd");
            var randomPart = _random.Next(10000000, 99999999).ToString();

            return new PWDeferredTransaction
            {
                PwDeferredTransactionId = transactionId,
                CognitoUserId = cognitoUserId,
                MaasAppId = $"{datePart}{randomPart}",
                MaasAppIdParent = maasAppIdParent,
                Status = status,
                DirectCancel = directCancel,
                ModuleName = moduleName,
                DeferredAmount = 100.00m * transactionId,
                DeferredAmountFinal = 95.00m * transactionId,
                CreateDate = DateTime.Now.AddHours(-transactionId)
            };
        }

        // Método 3: Crear lista de transacciones válidas
        public static List<PWDeferredTransaction> CreateValidTransactionsList(
            string cognitoUserId,
            int count = 2)
        {
            var transactions = new List<PWDeferredTransaction>();

            for (int i = 1; i <= count; i++)
            {
                // Primera transacción sin padre, las demás con padre
                var transaction = CreateTestTransaction(
                    transactionId: i,
                    cognitoUserId: cognitoUserId,
                    status: i % 2 == 0 ? "ERROR_CANCELED" : "ERROR_CONFIRMED",
                    maasAppIdParent: i > 1 ? transactions[0].MaasAppId : string.Empty
                );

                transactions.Add(transaction);
            }

            return transactions;
        }

        // Método 4: Crear transacciones inválidas (para testing negativo)
        public static List<PWDeferredTransaction> CreateInvalidTransactionsList(
            string cognitoUserId,
            int count = 2)
        {
            var transactions = new List<PWDeferredTransaction>();

            for (int i = 1; i <= count; i++)
            {
                // Transacciones que NO cumplen los criterios del negocio
                var transaction = CreateTestTransaction(
                    transactionId: i,
                    cognitoUserId: cognitoUserId,
                    status: "SUCCESS", // Status incorrecto
                    directCancel: true, // DirectCancel = true (inválido)
                    maasAppIdParent: null
                );

                transactions.Add(transaction);
            }

            return transactions;
        }

        // Método 5: Crear respuesta DTO de prueba
        public static RetrieveDeferredTransactionPendingResponseDto CreateSuccessResponseDto(
            List<PWDeferredTransaction> transactions = null)
        {
            var data = new List<RetrieveDeferredTransactionPendingResponse>();

            if (transactions != null)
            {
                foreach (var transaction in transactions)
                {
                    data.Add(new RetrieveDeferredTransactionPendingResponse
                    {
                        pwDeferredTransactionId = transaction.PwDeferredTransactionId,
                        maasAppId = transaction.MaasAppId,
                        maasAppIdParent = transaction.MaasAppIdParent,
                        moduleName = transaction.ModuleName,
                        deferredAmount = transaction.DeferredAmount,
                        deferredAmountFinal = transaction.DeferredAmountFinal ?? 0
                    });
                }
            }

            return new RetrieveDeferredTransactionPendingResponseDto
            {
                httpCode = 200,
                statusRequest = true,
                moreInformation = $"Transacciones pendientes: {data.Count}",
                data = data.Count > 0 ? data : null
            };
        }


        public static List<PWDeferredTransaction> CreateValidTransactions(string cognitoUserId, int count)
        {
            var transactions = new List<PWDeferredTransaction>();
            var random = new Random();

            for (int i = 1; i <= count; i++)
            {
                transactions.Add(new PWDeferredTransaction
                {
                    PwDeferredTransactionId = i,
                    MaasAppId = GenerateMaasAppId(),
                    MaasAppIdParent = i > 1 ? transactions[0].MaasAppId : null,
                    ModuleName = GetModuleName(i),
                    DeferredAmount = random.Next(50, 500),
                    DeferredAmountFinal = random.Next(45, 475),
                    CognitoUserId = cognitoUserId,
                    Status = GetValidStatus(i),
                    DirectCancel = false,
                    CreateDate = DateTime.Now.AddHours(-i * 2)
                });
            }

            return transactions.OrderBy(t => t.CreateDate).ToList();
        }

        public static List<PWDeferredTransaction> CreateInvalidTransactions(string cognitoUserId, int count)
        {
            var transactions = new List<PWDeferredTransaction>();
            var random = new Random();

            for (int i = 1; i <= count; i++)
            {
                // Crear transacciones que NO cumplen los criterios
                transactions.Add(new PWDeferredTransaction
                {
                    PwDeferredTransactionId = i + 100, // IDs altos para diferenciar
                    MaasAppId = GenerateMaasAppId(),
                    MaasAppIdParent = null,
                    ModuleName = GetModuleName(i),
                    DeferredAmount = random.Next(50, 500),
                    DeferredAmountFinal = random.Next(45, 475),
                    CognitoUserId = cognitoUserId,
                    Status = i % 2 == 0 ? "SUCCESS" : "PENDING", // Estados no válidos
                    DirectCancel = i % 3 == 0, // Algunas con DirectCancel = true
                    CreateDate = DateTime.Now.AddHours(-i * 2)
                });
            }

            return transactions;
        }

        public static UserMaasApp CreateUserMaasApp(long userId, string cognitoUserId, bool isEnabled = true)
        {
            return new UserMaasApp
            {
                PkUserId = userId,
                CognitoUserId = Guid.Parse(cognitoUserId),
                IsEnable = isEnabled,
                CreateDate = DateTime.Now.AddDays(-30)
            };
        }

        public static string GenerateMaasAppId()
        {
            var datePart = DateTime.Now.ToString("yyyyMMdd");
            var random = new Random();
            var randomPart = string.Concat(Enumerable.Range(0, 8).Select(_ => random.Next(0, 10)));
            return $"{datePart}{randomPart}";
        }

        private static string GetModuleName(int index)
        {
            var modules = new[] { "Parking", "Cabify", "Movit", "TukTuk", "FoodDelivery" };
            return modules[index % modules.Length];
        }

        private static string GetValidStatus(int index)
        {
            var statuses = new[] { "ERROR_CANCELED", "ERROR_CONFIRMED", "ERROR" };
            return statuses[index % statuses.Length];
        }

        public static bool IsValidTransactionFilter(PWDeferredTransaction transaction, string cognitoUserId)
        {
            // Réplica del filtro del negocio para validación en tests
            return transaction.Status.Contains("ERROR") &&
                   !transaction.DirectCancel &&
                   transaction.CognitoUserId == cognitoUserId &&
                   (
                       transaction.Status.Contains("ERROR_CANCELED") ||
                       transaction.Status.Contains("ERROR_CONFIRMED") ||
                       !string.IsNullOrEmpty(transaction.MaasAppIdParent)
                   );
        }
    }
}
