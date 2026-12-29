// Vettica.Maas.App.PWPaymentsCard.TestUnit/RetrieveDeferredTransactionPending/Repositories/AplicationRepositoryTests.cs

using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Vettica.Maas.App.PWPaymentsCard.Data;
using Vettica.Maas.App.PWPaymentsCard.Data.ContextDb;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Data.Repositories;
using Xunit;

namespace Vettica.Maas.App.PWPaymentsCard.TestUnit.RetrieveDeferredTransactionPending.Repositories
{
    public class AplicationRepositoryTests : IDisposable
    {
        private readonly ApplicationContext _context;
        private readonly AplicationRepository _repository;

        public AplicationRepositoryTests()
        {
            // Configurar base de datos en memoria
            var options = new DbContextOptionsBuilder<ApplicationContext>()
                .UseInMemoryDatabase(databaseName: $"TestDb_{Guid.NewGuid()}")
                .Options;

            _context = new ApplicationContext(options);
            _repository = new AplicationRepository(_context);
        }

        #region Tests para GetLastFirstOrDefaultAsync


        [Fact]
        public async Task GetLastFirstOrDefaultAsync_ReturnsUser_WhenExists()
        {
            // Arrange - LIMPIAR datos previos
            _context.UserMaasApp.RemoveRange(_context.UserMaasApp);
            await _context.SaveChangesAsync();

            var userId = 1;
            var cognitoUserId = Guid.NewGuid();

            var user = new UserMaasApp
            {
                PkUserId = userId,
                CognitoUserId = cognitoUserId,
                IsEnable = true,
                CreateDate = DateTime.Now
            };

            await _context.UserMaasApp.AddAsync(user);
            await _context.SaveChangesAsync();

            // Act
            Expression<Func<UserMaasApp, bool>> predicate = u =>
                u.PkUserId == userId && u.IsEnable;

            var result = await _repository.GetLastFirstOrDefaultAsync(predicate);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(userId, result.PkUserId);
            Assert.Equal(cognitoUserId, result.CognitoUserId);
            Assert.True(result.IsEnable);
        }

        [Fact]
        public async Task GetLastFirstOrDefaultAsync_ReturnsNull_WhenUserNotFound()
        {
            // Arrange
            var nonExistentId = 999;

            // Act
            Expression<Func<UserMaasApp, bool>> predicate = u =>
                u.PkUserId == nonExistentId && u.IsEnable;

            var result = await _repository.GetLastFirstOrDefaultAsync(predicate);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetLastFirstOrDefaultAsync_ReturnsLastUser_WhenMultipleExist()
        {
            // 1. LIMPIAR la base de datos en memoria
            _context.UserMaasApp.RemoveRange(_context.UserMaasApp);
            await _context.SaveChangesAsync();

            // 2. Crear DATOS de prueba CLAROS
            var userId1 = 100;
            var userId2 = 200;

            // Usuario MÁS ANTIGUO (2 días atrás)
            var oldUser = new UserMaasApp
            {
                PkUserId = userId1,
                CognitoUserId = Guid.NewGuid(), // ID ÚNICO 1
                IsEnable = true,
                CreateDate = DateTime.UtcNow.AddDays(-2)
            };

            // Usuario MÁS RECIENTE (1 día atrás) 
            var recentUser = new UserMaasApp
            {
                PkUserId = userId2,
                CognitoUserId = Guid.NewGuid(), // ID ÚNICO 2
                IsEnable = true,
                CreateDate = DateTime.UtcNow.AddDays(-1) // ¡MÁS RECIENTE!
            };

            // 3. Insertar en ORDEN CONTRARIO al esperado
            await _context.UserMaasApp.AddAsync(oldUser);   // Primero el antiguo
            await _context.UserMaasApp.AddAsync(recentUser); // Luego el reciente
            await _context.SaveChangesAsync();

            // 4. ACT: Ejecutar el método
            Expression<Func<UserMaasApp, bool>> predicate = u => u.IsEnable;

            var result = await _repository.GetLastFirstOrDefaultAsync(predicate);

            // 5. ASSERT: Verificar resultados
            Assert.NotNull(result); // No debe ser null

            // Debe ser el usuario RECIENTE (por CreateDate más nuevo)
            Assert.Equal(recentUser.CognitoUserId, result.CognitoUserId);
            Assert.Equal(recentUser.CreateDate, result.CreateDate);

            // NO debe ser el usuario antiguo
            Assert.NotEqual(oldUser.CognitoUserId, result.CognitoUserId);
        }

        [Fact]
        public async Task GetLastFirstOrDefaultAsync_ReturnsNull_WhenUserIsDisabled()
        {
            // Arrange
            var userId = 200;

            var disabledUser = new UserMaasApp
            {
                PkUserId = userId,
                CognitoUserId = Guid.NewGuid(),
                IsEnable = false, // Deshabilitado
                CreateDate = DateTime.Now
            };

            await _context.UserMaasApp.AddAsync(disabledUser);
            await _context.SaveChangesAsync();

            // Act
            Expression<Func<UserMaasApp, bool>> predicate = u =>
                u.PkUserId == userId && u.IsEnable; // Busca IsEnable = true

            var result = await _repository.GetLastFirstOrDefaultAsync(predicate);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region Tests para GetToListAsync (filtro específico para transacciones)

        [Fact]
        public async Task GetToListAsync_ReturnsTransactions_WithCorrectFilter()
        {
            // 1. LIMPIAR primero
            _context.PWDeferredTransaction.RemoveRange(_context.PWDeferredTransaction);
            await _context.SaveChangesAsync();

            // Arrange
            var cognitoUserId = "test-user-123";
            var maasAppId = "MAAS-APP-001"; // ¡NUEVO: ID requerido!

            var validTransactions = new List<PWDeferredTransaction>
    {
        new PWDeferredTransaction
        {
            PwDeferredTransactionId = 1,
            CognitoUserId = cognitoUserId,
            MaasAppId = maasAppId, // ¡OBLIGATORIO!
            Status = "ERROR_CANCELED",
            DirectCancel = false,
            MaasAppIdParent = "PARENT-001",
            CreateDate = DateTime.Now
        },
        new PWDeferredTransaction
        {
            PwDeferredTransactionId = 2,
            CognitoUserId = cognitoUserId,
            MaasAppId = maasAppId, // ¡OBLIGATORIO!
            Status = "ERROR_CONFIRMED",
            DirectCancel = false,
            MaasAppIdParent = null,
            CreateDate = DateTime.Now
        }
    };

            await _context.PWDeferredTransaction.AddRangeAsync(validTransactions);
            await _context.SaveChangesAsync();

            // Act - FILTRO SIMPLIFICADO
            // Primero probemos sin la parte compleja
            Expression<Func<PWDeferredTransaction, bool>> predicate =
                t => t.CognitoUserId == cognitoUserId &&
                     t.Status.Contains("ERROR") &&
                     !t.DirectCancel &&
                     (t.Status.Contains("ERROR_CANCELED") ||
                      t.Status.Contains("ERROR_CONFIRMED") ||
                      t.MaasAppIdParent != null);

            var result = await _repository.GetToListAsync(predicate);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);

            // Verificar cada transacción
            var ids = result.Select(t => t.PwDeferredTransactionId).ToList();
            Assert.Contains(1, ids);
            Assert.Contains(2, ids);
        }


        [Fact]
        public async Task GetToListAsync_FiltersCorrectly_ByCognitoUserId()
        {
            // 1. LIMPIAR primero
            _context.PWDeferredTransaction.RemoveRange(_context.PWDeferredTransaction);
            await _context.SaveChangesAsync();

            // Arrange
            var user1 = "user-1";
            var user2 = "user-2";
            var maasAppId = "MAAS-APP-001"; // Propiedad obligatoria

            var transactions = new List<PWDeferredTransaction>
    {
        new PWDeferredTransaction
        {
            PwDeferredTransactionId = 1,
            CognitoUserId = user1,
            MaasAppId = maasAppId, // ¡OBLIGATORIO!
            Status = "ERROR_CANCELED",
            DirectCancel = false,
            CreateDate = DateTime.Now
        },
        new PWDeferredTransaction
        {
            PwDeferredTransactionId = 2,
            CognitoUserId = user2,
            MaasAppId = maasAppId, // ¡OBLIGATORIO!
            Status = "ERROR_CANCELED",
            DirectCancel = false,
            CreateDate = DateTime.Now
        },
        new PWDeferredTransaction
        {
            PwDeferredTransactionId = 3,
            CognitoUserId = user1,
            MaasAppId = maasAppId, // ¡OBLIGATORIO!
            Status = "ERROR_CONFIRMED",
            DirectCancel = false,
            CreateDate = DateTime.Now
        }
    };

            await _context.PWDeferredTransaction.AddRangeAsync(transactions);
            await _context.SaveChangesAsync();

            // Act
            Expression<Func<PWDeferredTransaction, bool>> predicate =
                t => t.CognitoUserId == user1;

            var result = await _repository.GetToListAsync(predicate);

            // Assert
            Assert.Equal(2, result.Count);
            Assert.All(result, t => Assert.Equal(user1, t.CognitoUserId));

            // Verificar que tenemos las transacciones correctas
            var ids = result.Select(t => t.PwDeferredTransactionId).ToList();
            Assert.Contains(1, ids); // user1, ERROR_CANCELED
            Assert.Contains(3, ids); // user1, ERROR_CONFIRMED
            Assert.DoesNotContain(2, ids); // user2, NO debería estar
        }


        [Fact]
        public async Task GetToListAsync_ReturnsAll_WhenPredicateIsTrue()
        {
            // 1. LIMPIAR primero (importante para tests aislados)
            _context.PWDeferredTransaction.RemoveRange(_context.PWDeferredTransaction);
            await _context.SaveChangesAsync();

            // Arrange
            var transactions = new List<PWDeferredTransaction>
    {
        new PWDeferredTransaction
        {
            PwDeferredTransactionId = 1,
            CognitoUserId = "user1",
            MaasAppId = "APP-001",
            Status = "PENDING",
            DirectCancel = false,
            CreateDate = DateTime.Now
        },
        new PWDeferredTransaction
        {
            PwDeferredTransactionId = 2,
            CognitoUserId = "user2",
            MaasAppId = "APP-001",
            Status = "PENDING",
            DirectCancel = false,
            CreateDate = DateTime.Now
        }
    };

            await _context.PWDeferredTransaction.AddRangeAsync(transactions);
            await _context.SaveChangesAsync();

            // Act
            Expression<Func<PWDeferredTransaction, bool>> predicate = t => true;
            var result = await _repository.GetToListAsync(predicate);

            // Assert
            Assert.Equal(2, result.Count);

            // Verificación adicional opcional
            var userIds = result.Select(t => t.CognitoUserId).ToList();
            Assert.Contains("user1", userIds);
            Assert.Contains("user2", userIds);
        }


        [Fact]
        public async Task GetToListAsync_ReturnsNone_WhenPredicateIsFalse()
        {
            // 1. LIMPIAR primero
            _context.PWDeferredTransaction.RemoveRange(_context.PWDeferredTransaction);
            await _context.SaveChangesAsync();

            // Arrange
            await _context.PWDeferredTransaction.AddAsync(new PWDeferredTransaction
            {
                PwDeferredTransactionId = 1,
                CognitoUserId = "user1",
                MaasAppId = "TEST-APP",
                Status = "PENDING",
                DirectCancel = false,
                CreateDate = DateTime.Now
            });
            await _context.SaveChangesAsync();

            // Act
            Expression<Func<PWDeferredTransaction, bool>> predicate = t => false;
            var result = await _repository.GetToListAsync(predicate);

            // Assert
            Assert.Empty(result);
        }

        #endregion

        #region Cleanup

        public void Dispose()
        {
            _context?.Dispose();
        }

        #endregion
    }
}