using System;
using System.Collections.Generic;
using System.Linq;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppResponse;

namespace Vettica.Maas.App.PWPaymentsCard.TestUnit.RetrieveDeferredTransactionPending.Controllers
{
    public static class TestDataHelper
    {

        public static RetrieveDeferredTransactionPendingResponseDto CreateSuccessResponse(int transactionCount = 2)
        {
            var data = new List<RetrieveDeferredTransactionPendingResponse>();
            var datePart = DateTime.Now.ToString("yyyyMMdd");

            // Usar un Random local con seed basada en Guid para evitar duplicados
            var random = new Random(Guid.NewGuid().GetHashCode());
            var parentMaasAppId = $"{datePart}{GenerateRandomDigits(random, 8)}";

            for (int i = 1; i <= transactionCount; i++)
            {
                var currentMaasAppId = i == 1 ? parentMaasAppId : $"{datePart}{GenerateRandomDigits(random, 8)}";

                data.Add(new RetrieveDeferredTransactionPendingResponse
                {
                    pwDeferredTransactionId = i,
                    maasAppId = currentMaasAppId,
                    maasAppIdParent = i > 1 ? parentMaasAppId : null,
                    moduleName = GetModuleName(i),
                    deferredAmount = 100.00m * i,
                    deferredAmountFinal = 95.00m * i
                });
            }

            return new RetrieveDeferredTransactionPendingResponseDto
            {
                httpCode = 200,
                statusRequest = true,
                httpMessage = "OK",
                moreInformation = $"Transacciones pendientes: {transactionCount}",
                data = data
            };
        }

        public static RetrieveDeferredTransactionPendingResponseDto CreateErrorResponse(int httpCode, string message)
        {
            return new RetrieveDeferredTransactionPendingResponseDto
            {
                httpCode = httpCode,
                statusRequest = false,
                httpMessage = GetHttpMessage(httpCode),
                moreInformation = message,
                data = null
            };
        }

        public static string GenerateTestMaasAppId()
        {
            var datePart = DateTime.Now.ToString("yyyyMMdd");
            var random = new Random(Guid.NewGuid().GetHashCode());
            var randomPart = GenerateRandomDigits(random, 8);
            return $"{datePart}{randomPart}";
        }

        public static List<RetrieveDeferredTransactionPendingResponse> CreateTransactionList(int count)
        {
            var transactions = new List<RetrieveDeferredTransactionPendingResponse>();
            var datePart = DateTime.Now.ToString("yyyyMMdd");
            var random = new Random(Guid.NewGuid().GetHashCode());
            var parentId = $"{datePart}{GenerateRandomDigits(random, 8)}";

            for (int i = 1; i <= count; i++)
            {
                transactions.Add(new RetrieveDeferredTransactionPendingResponse
                {
                    pwDeferredTransactionId = i,
                    maasAppId = i == 1 ? parentId : $"{datePart}{GenerateRandomDigits(random, 8)}",
                    maasAppIdParent = i > 1 ? parentId : null,
                    moduleName = GetModuleName(i),
                    deferredAmount = GetRandomAmount(random, 50, 500),
                    deferredAmountFinal = GetRandomAmount(random, 45, 475)
                });
            }

            return transactions;
        }

        private static string GenerateRandomDigits(Random random, int length)
        {
            var digits = new char[length];

            for (int i = 0; i < length; i++)
            {
                digits[i] = (char)('0' + random.Next(0, 10));
            }

            return new string(digits);
        }

        private static string GetModuleName(int index)
        {
            var modules = new[] { "Parking", "Cabify", "Movit", "TukTuk", "FoodDelivery", "GasStation" };
            return modules[index % modules.Length];
        }

        private static decimal GetRandomAmount(Random random, decimal min, decimal max)
        {
            return Math.Round(min + (decimal)random.NextDouble() * (max - min), 2);
        }

        private static string GetHttpMessage(int httpCode)
        {
            return httpCode switch
            {
                200 => "OK",
                400 => "Bad Request",
                404 => "Not Found",
                500 => "Internal Server Error",
                _ => "Unknown"
            };
        }

        // Método para validar el formato del maasAppId
        public static bool IsValidMaasAppIdFormat(string maasAppId)
        {
            if (string.IsNullOrEmpty(maasAppId) || maasAppId.Length != 16)
                return false;

            // Los primeros 8 dígitos deben ser una fecha válida
            var datePart = maasAppId.Substring(0, 8);
            if (!DateTime.TryParseExact(datePart, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out _))
                return false;

            // Los últimos 8 dígitos deben ser números
            var randomPart = maasAppId.Substring(8);
            return randomPart.All(char.IsDigit);
        }

        // Nuevos métodos para ayudar en las pruebas del controlador
        public static RetrieveDeferredTransactionPendingResponseDto CreateBadRequestResponse(string message = "Se requiere cognitoUserId o userMaasAppId")
        {
            return CreateErrorResponse(400, message);
        }

        public static RetrieveDeferredTransactionPendingResponseDto CreateNotFoundResponse(string message = "Usuario no encontrado")
        {
            return CreateErrorResponse(404, message);
        }

        public static RetrieveDeferredTransactionPendingResponseDto CreateNotFoundTransactionsResponse()
        {
            return CreateErrorResponse(404, "No se encontraron transacciones diferidas pendientes");
        }

        public static RetrieveDeferredTransactionPendingResponseDto CreateInternalServerErrorResponse(string message = "Error interno del servidor")
        {
            return CreateErrorResponse(500, message);
        }
    }
}