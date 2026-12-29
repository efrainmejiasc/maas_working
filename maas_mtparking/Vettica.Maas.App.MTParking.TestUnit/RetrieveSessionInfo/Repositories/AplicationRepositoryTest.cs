using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Vettica.Maas.App.MTParking.Data.ContextDb;
using Vettica.Maas.App.MTParking.Data.ModelsContext;
using Vettica.Maas.App.MTParking.Data.Repositories;
using Xunit;

namespace Vettica.MaasApp.MTParking.TestUnit.RetrieveSessionInfo.Repositories
{
    public class AplicationRepositoryTests : IDisposable
    {
        private readonly ApplicationContext _context;
        private readonly AplicationRepository _repository;

        public AplicationRepositoryTests()
        {
            // Configurar base de datos en memoria para cada test
            var options = new DbContextOptionsBuilder<ApplicationContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Nombre único por test
                .Options;

            _context = new ApplicationContext(options);
            _repository = new AplicationRepository(_context);
        }

        public void Dispose()
        {
            _context?.Dispose();
        }

        // ==============================================
        // PRUEBAS PARA GetFirstOrDefaultAsync
        // ==============================================

        [Fact]
        public async Task GetFirstOrDefaultAsync_ReturnsEndedSession_WhenExists()
        {
            // Arrange
            var session = new MTParkingEndedSession
            {
                SessionId = "SESSION-001",
                MaasAppId = "APP-001",
                AmountDue = 1000,
                AmountPaid = 500,
                Ally = "TEST-ALLY", // ¡IMPORTANTE! Esta propiedad es required
                CreateDate = DateTime.Now
            };

            await _context.Set<MTParkingEndedSession>().AddAsync(session);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetFirstOrDefaultAsync<MTParkingEndedSession>(
                e => e.MaasAppId == "APP-001");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("SESSION-001", result.SessionId);
            Assert.Equal("APP-001", result.MaasAppId);
            Assert.Equal("TEST-ALLY", result.Ally);
        }


        [Fact]
        public async Task GetFirstOrDefaultAsync_ReturnsCreateSession_WhenExists()
        {
            // Arrange
            // Especificar DateTimeKind explícitamente
            var expectedActualStart = DateTime.SpecifyKind(
                DateTime.Now.AddHours(-2),
                DateTimeKind.Utc);

            var session = new MTParkingCreateSession
            {
                SessionId = "SESSION-001",
                Ally = "TEST-ALLY",
                PlaceId = "TEST-PLACE-ID",
                PlaceName = "Test Place",
                LocalIdentifier = "LOCAL-001",
                ActualStart = expectedActualStart,
                CreateDate = DateTime.Now
            };

            await _context.Set<MTParkingCreateSession>().AddAsync(session);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetFirstOrDefaultAsync<MTParkingCreateSession>(
                e => e.SessionId == "SESSION-001");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("SESSION-001", result.SessionId);

            // Debug: Imprimir las fechas para ver qué está pasando
            Console.WriteLine($"Expected ActualStart: {expectedActualStart:O}");
            Console.WriteLine($"Actual ActualStart: {result.ActualStart:O}");
            Console.WriteLine($"Kind - Expected: {expectedActualStart.Kind}, Actual: {(result.ActualStart.HasValue ? result.ActualStart.Value.Kind.ToString() : "null")}");

            // Comparar usando ToUniversalTime() para normalizar
            Assert.Equal(
                expectedActualStart.ToUniversalTime(),
                result.ActualStart.HasValue ? result.ActualStart.Value.ToUniversalTime() : (DateTime?)null
            );
        }

        [Fact]
        public async Task GetFirstOrDefaultAsync_UsesCorrectPredicate()
        {
            // Arrange
            var sessions = new List<MTParkingEndedSession>
    {
        new MTParkingEndedSession
        {
            SessionId = "SESSION-001",
            MaasAppId = "APP-001",
            Ally = "TEST-ALLY-1",  // ¡REQUERIDO!
            PlaceId = "PLACE-001",
            LocalIdentifier = "LOCAL-001",
            PaymentStatus = "PAID",
            AmountDue = 1000,
            AmountPaid = 500,
            ActualStart = DateTime.Now.AddHours(-2)
        },
        new MTParkingEndedSession
        {
            SessionId = "SESSION-002",
            MaasAppId = "APP-002",
            Ally = "TEST-ALLY-2",  // ¡REQUERIDO!
            PlaceId = "PLACE-002",

            LocalIdentifier = "LOCAL-002",
            PaymentStatus = "PAID",
            AmountDue = 1500,
            AmountPaid = 300,
            ActualStart = DateTime.Now.AddHours(-1)
        }
    };

            await _context.Set<MTParkingEndedSession>().AddRangeAsync(sessions);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetFirstOrDefaultAsync<MTParkingEndedSession>(
                e => e.MaasAppId == "APP-002");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("SESSION-002", result.SessionId);
            Assert.Equal("APP-002", result.MaasAppId);
        }

        // ==============================================
        // PRUEBAS PARA GetToListAsync
        // ==============================================

        [Fact]
        public async Task GetToListAsync_ReturnsAllMatchingItems()
        {
            // Arrange
            var sessions = new List<MTParkingEndedSession>
    {
        new MTParkingEndedSession
        {
            SessionId = "SESSION-001",
            MaasAppId = "APP-001",
            Ally = "ALLY-001",  // ¡REQUERIDO!
            PlaceId = "PLACE-001",
            LocalIdentifier = "LOCAL-001",
            PaymentStatus = "PAID",
            AmountDue = 1000,
            AmountPaid = 500,
            ActualStart = DateTime.Now.AddHours(-2),
            CreateDate = DateTime.Now
        },
        new MTParkingEndedSession
        {
            SessionId = "SESSION-002",
            MaasAppId = "APP-001",
            Ally = "ALLY-001",  // ¡REQUERIDO!
            PlaceId = "PLACE-002",
            LocalIdentifier = "LOCAL-002",
            PaymentStatus = "PAID",
            AmountDue = 1500,
            AmountPaid = 300,
            ActualStart = DateTime.Now.AddHours(-1),
            CreateDate = DateTime.Now
        },
        new MTParkingEndedSession
        {
            SessionId = "SESSION-003",
            MaasAppId = "APP-002",
            Ally = "ALLY-002",  // ¡REQUERIDO!
            PlaceId = "PLACE-003",
            LocalIdentifier = "LOCAL-003",
            PaymentStatus = "PAID",
            AmountDue = 2000,
            AmountPaid = 1000,
            ActualStart = DateTime.Now.AddHours(-3),
            CreateDate = DateTime.Now
        }
    };

            await _context.Set<MTParkingEndedSession>().AddRangeAsync(sessions);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetToListAsync<MTParkingEndedSession>(
                e => e.MaasAppId == "APP-001");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.All(result, s => Assert.Equal("APP-001", s.MaasAppId));
            Assert.Contains(result, s => s.SessionId == "SESSION-001");
            Assert.Contains(result, s => s.SessionId == "SESSION-002");
            Assert.All(result, s => Assert.Equal("ALLY-001", s.Ally)); // También verificar Ally
        }

        [Fact]
        public async Task GetToListAsync_ReturnsEmptyList_WhenNoMatches()
        {
            // Arrange
            var session = new MTParkingEndedSession
            {
                SessionId = "SESSION-001",
                MaasAppId = "APP-001",
                Ally = "ALLY-001",  // ¡REQUERIDO!
                PlaceId = "PLACE-001",
                LocalIdentifier = "LOCAL-001",
                PaymentStatus = "PAID",
                AmountDue = 1000,
                AmountPaid = 500,
                ActualStart = DateTime.Now.AddHours(-2),
                CreateDate = DateTime.Now
            };

            await _context.Set<MTParkingEndedSession>().AddAsync(session);
            await _context.SaveChangesAsync();

            // Act
            var result = await _repository.GetToListAsync<MTParkingEndedSession>(
                e => e.MaasAppId == "NOT-FOUND");

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        // ==============================================
        // PRUEBAS PARA GetFirstOrDefaultAsync (caso null)
        // ==============================================

        [Fact]
        public async Task GetFirstOrDefaultAsync_ReturnsNull_WhenNotFound()
        {
            // Arrange - No agregamos ninguna entidad a la base de datos

            // Act - Buscar algo que no existe
            var result = await _repository.GetFirstOrDefaultAsync<MTParkingEndedSession>(
                e => e.MaasAppId == "NOT-FOUND");

            // Assert
            Assert.Null(result);
        }

        // ==============================================
        // PRUEBA ADICIONAL ÚTIL: Múltiples sesiones mismas condiciones
        // ==============================================

        [Fact]
        public async Task GetFirstOrDefaultAsync_ReturnsFirst_WhenMultipleMatch()
        {
            // Arrange
            var sessions = new List<MTParkingEndedSession>
            {
                new MTParkingEndedSession
                {
                    SessionId = "SESSION-001",
                    MaasAppId = "APP-001",
                    Ally = "ALLY-001",
                    PlaceId = "PLACE-001",
                    LocalIdentifier = "LOCAL-001",
                    PaymentStatus = "PAID",
                    AmountDue = 1000,
                    AmountPaid = 500,
                    ActualStart = DateTime.Now.AddHours(-3),
                    CreateDate = DateTime.Now.AddHours(-3)
                },
                new MTParkingEndedSession
                {
                    SessionId = "SESSION-002",
                    MaasAppId = "APP-001",  // Mismo APP-001
                    Ally = "ALLY-001",
                    PlaceId = "PLACE-002",
                    LocalIdentifier = "LOCAL-002",
                    PaymentStatus = "PAID",
                    AmountDue = 1500,
                    AmountPaid = 300,
                    ActualStart = DateTime.Now.AddHours(-1),
                    CreateDate = DateTime.Now.AddHours(-1) // Más reciente
                }
            };

            await _context.Set<MTParkingEndedSession>().AddRangeAsync(sessions);
            await _context.SaveChangesAsync();

            // Act - GetFirstOrDefaultAsync debería retornar la PRIMERA que encuentre
            // (no necesariamente la más reciente)
            var result = await _repository.GetFirstOrDefaultAsync<MTParkingEndedSession>(
                e => e.MaasAppId == "APP-001");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("APP-001", result.MaasAppId);
            // Podría ser SESSION-001 o SESSION-002 (FirstOrDefault no garantiza orden)
            // Solo verificamos que encontró alguna
            Assert.Contains(result.SessionId, new[] { "SESSION-001", "SESSION-002" });
        }


    }
}