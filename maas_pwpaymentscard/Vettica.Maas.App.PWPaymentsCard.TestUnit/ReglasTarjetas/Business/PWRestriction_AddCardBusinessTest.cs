using Moq;
using System.Linq.Expressions;
using Vettica.Maas.App.PWPaymentsCard.Business.Business;
using Vettica.Maas.App.PWPaymentsCard.Business.IAwsBusiness;
using Vettica.Maas.App.PWPaymentsCard.Constants.ConfigSectionClass;
using Vettica.Maas.App.PWPaymentsCard.Data.IRepositories;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;
using Vettica.Maas.App.PWPaymentsCard.Dtos.Application.AppRequest;
using Xunit;

namespace Vettica.Maas.App.PWPaymentsCard.TestUnit.ReglasTarjetas.Business
{
    public class PWRestriction_AddCardBusinessTest
    {
        private readonly Mock<IAplicationRepository> _aplicationRepositoryMock;
        private readonly Mock<IAppCryptographySecurityBussiness> _appCryptographySecurityBussinessMock;
        private readonly EnvironmentVariables _environmentVariables;
        private readonly PWRestriction_AddCardBusiness _sut;

        public PWRestriction_AddCardBusinessTest()
        {
            _aplicationRepositoryMock = new Mock<IAplicationRepository>();
            _appCryptographySecurityBussinessMock = new Mock<IAppCryptographySecurityBussiness>();

            _environmentVariables = new EnvironmentVariables
            {
                ExecuteTask = true,
                TaskRecoveryIntervalMinDay = -5,
                TaskRecoveryIntervalMaxDay = 1,
                HoursAgo = -6,
                TaskRestrictionIntervalMinutes = 25,
                TaskMarginMinutes = 2,
                TaskRetryCancelIntervalMinDay = -5,
                TaskRetryCancelIntervalMaxDay = 1,
                TaskCroneRetryPayment = "0 0/52 * * * ?",
                TaskCroneOnDemanQuotePaymentNumDays = "0 0/52 * * * ?",
                TimeDayRestrictionAddCard = -24,
                TaskCroneResetPwRestrictionCard = "1 1 0 * * ?",
                TaskCroneDisabledCardExpire = "0 0/33 * * * ?",
                DelayAfterCanceled = 15,
                NumRestrictionAccountCard = 2,
                NumRestrictionAddCardDay = 3,
                NumRestrictionRequestByCardDay = 3,
                NumRestrictionRequestByCognitoUserIdDay = 3,
                NumRestrictionTotalCard = 10,
                NumRestrictionTotalTDC = 3
            };

            _sut = new PWRestriction_AddCardBusiness(
                _environmentVariables,
                _aplicationRepositoryMock.Object,
                _appCryptographySecurityBussinessMock.Object);
        }

        /// <summary>
        /// Valida que una solicitud de restricción para agregar tarjeta sea procesada correctamente
        /// cuando no existen registros previos que superen los límites configurados.
        /// 
        /// Este caso confirma que:
        /// - Se registra el intento de solicitud.
        /// - No se detectan restricciones por usuario ni por tarjeta.
        /// - No se superan los límites de cuentas o tarjetas vinculadas.
        /// - El tipo de tarjeta es válido.
        /// - La respuesta final es exitosa con código 200.
        /// </summary>

        [Fact]
        public async Task RestrictionAddCardAsync_ValidaRestricciones_DebeDevolver_200()
        {
            // Arrange
            var request = new RestrictionAddCardRequestDto
            {
                cognitoUserId = "USER-001",
                card_pan = "4111111111111111",
                card_expiry_year = "2028",
                card_expiry_month = "12",
                card_cvv = "123",
                typePl = "credito",
                card_expiry = "12/2028",
                card_last_four_number = "1111"
            };

            _appCryptographySecurityBussinessMock
                .Setup(x => x.Encrypted(It.IsAny<string>()))
                .Returns((string value) => value);

            _appCryptographySecurityBussinessMock
                .Setup(x => x.Decrypted(It.IsAny<string>()))
                .Returns((string value) => value);

            _aplicationRepositoryMock
                .Setup(r => r.InsertAsync(It.IsAny<PWRestrictionAddCard>()))
                .ReturnsAsync((PWRestrictionAddCard entity) => entity);

            _aplicationRepositoryMock
                .Setup(r => r.GetToListAsync(It.IsAny<Expression<Func<PWRestrictionAddCard, bool>>>()))
                .ReturnsAsync(new List<PWRestrictionAddCard>());

            _aplicationRepositoryMock
                .Setup(r => r.GetToListAsync(It.IsAny<Expression<Func<PWCustomerCard, bool>>>()))
                .ReturnsAsync(new List<PWCustomerCard>());

            // Act
            var response = await _sut.RestrictionAddCardAsync(request);

            // Assert
            Assert.NotNull(response);
            Assert.True(response.statusRequest);
            Assert.Equal(200, response.httpCode);
            Assert.Equal("Validacion de restricciones exitosa", response.moreInformation);

            _aplicationRepositoryMock.Verify(r => r.InsertAsync(It.IsAny<PWRestrictionAddCard>()), Times.Once);
            _aplicationRepositoryMock.Verify(r => r.GetToListAsync(It.IsAny<Expression<Func<PWRestrictionAddCard, bool>>>()), Times.Once);
            _aplicationRepositoryMock.Verify(r => r.GetToListAsync(It.IsAny<Expression<Func<PWCustomerCard, bool>>>()), Times.Once);
        }


        /// <summary>
        /// Valida que la solicitud sea rechazada cuando el usuario supera
        /// el número máximo permitido de solicitudes diarias por cognitoUserId.
        /// </summary>
        [Fact]
        public async Task RestrictionAddCardAsync_SuperaLimitePorCognitoUserId_DebeDevolver_422()
        {
            // Arrange
            var request = new RestrictionAddCardRequestDto
            {
                cognitoUserId = "USER-001",
                card_pan = "4111111111111111",
                card_expiry_year = "2028",
                card_expiry_month = "12",
                card_cvv = "123",
                typePl = "credito",
                card_expiry = "12/2028",
                card_last_four_number = "1111"
            };

            _appCryptographySecurityBussinessMock
                .Setup(x => x.Encrypted(It.IsAny<string>()))
                .Returns((string value) => value);

            _appCryptographySecurityBussinessMock
                .Setup(x => x.Decrypted(It.IsAny<string>()))
                .Returns((string value) => value);

            _aplicationRepositoryMock
                .Setup(r => r.InsertAsync(It.IsAny<PWRestrictionAddCard>()))
                .ReturnsAsync((PWRestrictionAddCard entity) => entity);

            var restrictionList = new List<PWRestrictionAddCard>
    {
        new PWRestrictionAddCard
        {
            CognitoUserId = "USER-001",
            CardExpiration = "12/2028",
            CardLastFourNumber = "1111",
            CreateDate = DateTime.Now
        },
        new PWRestrictionAddCard
        {
            CognitoUserId = "USER-001",
            CardExpiration = "11/2028",
            CardLastFourNumber = "2222",
            CreateDate = DateTime.Now
        },
        new PWRestrictionAddCard
        {
            CognitoUserId = "USER-001",
            CardExpiration = "10/2028",
            CardLastFourNumber = "3333",
            CreateDate = DateTime.Now
        },
        new PWRestrictionAddCard
        {
            CognitoUserId = "USER-001",
            CardExpiration = "09/2028",
            CardLastFourNumber = "4444",
            CreateDate = DateTime.Now
        }
    };

            _aplicationRepositoryMock
                .Setup(r => r.GetToListAsync(It.IsAny<Expression<Func<PWRestrictionAddCard, bool>>>()))
                .ReturnsAsync(restrictionList);

            _aplicationRepositoryMock
                .Setup(r => r.GetToListAsync(It.IsAny<Expression<Func<PWCustomerCard, bool>>>()))
                .ReturnsAsync(new List<PWCustomerCard>());

            // Act
            var response = await _sut.RestrictionAddCardAsync(request);

            // Assert
            Assert.NotNull(response);
            Assert.False(response.statusRequest);
            Assert.Equal(422, response.httpCode);
            Assert.Equal("Inusual numero de solicitudes  para cognitoUserId por dia - Actividad sopechosa", response.moreInformation);

            _aplicationRepositoryMock.Verify(r => r.InsertAsync(It.IsAny<PWRestrictionAddCard>()), Times.Once);
            _aplicationRepositoryMock.Verify(r => r.GetToListAsync(It.IsAny<Expression<Func<PWRestrictionAddCard, bool>>>()), Times.Once);
            _aplicationRepositoryMock.Verify(r => r.GetToListAsync(It.IsAny<Expression<Func<PWCustomerCard, bool>>>()), Times.Never);
        }

        /// <summary>
        /// Valida que la solicitud sea rechazada cuando la tarjeta específica 
        /// supera el número máximo de intentos de registro permitidos en el día.
        /// </summary>
        [Fact]
        public async Task RestrictionAddCardAsync_SuperaLimitePorTarjeta_DebeDevolver_422()
        {
            // Arrange
            var request = new RestrictionAddCardRequestDto
            {
                cognitoUserId = "USER-001",
                typePl = "credito",
                card_expiry = "12/2028",
                card_last_four_number = "1111"
            };

            _appCryptographySecurityBussinessMock.Setup(x => x.Encrypted(It.IsAny<string>())).Returns((string v) => v);
            _appCryptographySecurityBussinessMock.Setup(x => x.Decrypted(It.IsAny<string>())).Returns((string v) => v);

            // Simulamos que el conteo por Cognito es bajo (1), pero la misma tarjeta ha sido intentada 4 veces por otros usuarios
            var restrictionList = new List<PWRestrictionAddCard>
            {
                new PWRestrictionAddCard { CognitoUserId = "USER-OTHER1", CardExpiration = "12/2028", CardLastFourNumber = "1111" },
                new PWRestrictionAddCard { CognitoUserId = "USER-OTHER2", CardExpiration = "12/2028", CardLastFourNumber = "1111" },
                new PWRestrictionAddCard { CognitoUserId = "USER-OTHER3", CardExpiration = "12/2028", CardLastFourNumber = "1111" },
                new PWRestrictionAddCard { CognitoUserId = "USER-OTHER4", CardExpiration = "12/2028", CardLastFourNumber = "1111" }
            };

            _aplicationRepositoryMock
                .Setup(r => r.GetToListAsync(It.IsAny<Expression<Func<PWRestrictionAddCard, bool>>>()))
                .ReturnsAsync(restrictionList);

            // Act
            var response = await _sut.RestrictionAddCardAsync(request);

            // Assert
            Assert.NotNull(response);
            Assert.False(response.statusRequest);
            Assert.Equal(422, response.httpCode);
            Assert.Equal("Inusual numero de solicitudes para tarjeta por dia - Actividad sopechosa", response.moreInformation);
        }


        /// <summary>
        /// Valida que falle si la tarjeta ya está vinculada a demasiadas cuentas (tokens distintos).
        /// </summary>
        [Fact]
        public async Task RestrictionAddCardAsync_SuperaLimiteCuentasVinculadas_DebeDevolver_422()
        {
            // Arrange
            var request = new RestrictionAddCardRequestDto
            {
                cognitoUserId = "USER-001",
                typePl = "credito",
                card_expiry = "12/2028",
                card_last_four_number = "1111"
            };

            _appCryptographySecurityBussinessMock.Setup(x => x.Encrypted(It.IsAny<string>())).Returns((string v) => v);
            _appCryptographySecurityBussinessMock.Setup(x => x.Decrypted(It.IsAny<string>())).Returns((string v) => v);

            _aplicationRepositoryMock
                .Setup(r => r.GetToListAsync(It.IsAny<Expression<Func<PWRestrictionAddCard, bool>>>()))
                .ReturnsAsync(new List<PWRestrictionAddCard>()); // Pasa la primera validación

            // NumRestrictionAccountCard = 2. Retornamos 2 tarjetas con Tokens diferentes para que el Count sea >= 2
            var customerCards = new List<PWCustomerCard>
            {
                new PWCustomerCard { CardExpiration = "12/2028", CardLastFourNumber = "1111", PwResponseToken = "TOKEN-ABC", Enabled = true },
                new PWCustomerCard { CardExpiration = "12/2028", CardLastFourNumber = "1111", PwResponseToken = "TOKEN-XYZ", Enabled = true }
            };

            _aplicationRepositoryMock
                .Setup(r => r.GetToListAsync(It.IsAny<Expression<Func<PWCustomerCard, bool>>>()))
                .ReturnsAsync(customerCards);

            // Act
            var response = await _sut.RestrictionAddCardAsync(request);

            // Assert
            Assert.False(response.statusRequest);
            Assert.Equal(422, response.httpCode);
            Assert.Equal("La tarjeta supera el numero de restriccion para cuentas vinculadas", response.moreInformation);
        }


        /// <summary>
        /// Valida que rechace la solicitud si el campo typePl viene vacío o nulo.
        /// </summary>
        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public async Task RestrictionAddCardAsync_TipoTarjetaVacio_DebeDevolver_422(string typePl)
        {
            // Arrange
            var request = new RestrictionAddCardRequestDto
            {
                cognitoUserId = "USER-001",
                typePl = typePl,
                card_expiry = "12/2028",
                card_last_four_number = "1111"
            };

            _aplicationRepositoryMock.Setup(r => r.GetToListAsync(It.IsAny<Expression<Func<PWRestrictionAddCard, bool>>>())).ReturnsAsync(new List<PWRestrictionAddCard>());
            _aplicationRepositoryMock.Setup(r => r.GetToListAsync(It.IsAny<Expression<Func<PWCustomerCard, bool>>>())).ReturnsAsync(new List<PWCustomerCard>());

            // Act
            var response = await _sut.RestrictionAddCardAsync(request);

            // Assert
            Assert.False(response.statusRequest);
            Assert.Equal(422, response.httpCode);
            Assert.Equal("El tipo de tarjeta no puede ser vacio", response.moreInformation);
        }

        /// <summary>
        /// Valida que rechace si el tipo de tarjeta no es ni 'credito' ni 'debito'.
        /// </summary>
        [Fact]
        public async Task RestrictionAddCardAsync_TipoTarjetaInvalido_DebeDevolver_422()
        {
            // Arrange
            var request = new RestrictionAddCardRequestDto
            {
                cognitoUserId = "USER-001",
                typePl = "No_Informado",
                card_expiry = "12/2028",
                card_last_four_number = "1111"
            };

            _aplicationRepositoryMock.Setup(r => r.GetToListAsync(It.IsAny<Expression<Func<PWRestrictionAddCard, bool>>>())).ReturnsAsync(new List<PWRestrictionAddCard>());
            _aplicationRepositoryMock.Setup(r => r.GetToListAsync(It.IsAny<Expression<Func<PWCustomerCard, bool>>>())).ReturnsAsync(new List<PWCustomerCard>());

            // Act
            var response = await _sut.RestrictionAddCardAsync(request);

            // Assert
            Assert.False(response.statusRequest);
            Assert.Equal(422, response.httpCode);
            Assert.Equal("El tipo de tarjeta es invalido, debe ser credito o debito", response.moreInformation);
        }


        /// <summary>
        /// Valida restricción cuando se supera el límite de tarjetas de Crédito permitidas (NumRestrictionTotalTDC = 3).
        /// </summary>
        [Fact]
        public async Task RestrictionAddCardAsync_SuperaMaximoTarjetasCredito_DebeDevolver_422()
        {
            // Arrange
            var request = new RestrictionAddCardRequestDto
            {
                cognitoUserId = "USER-001",
                typePl = "credito",
                card_expiry = "12/2028",
                card_last_four_number = "1111"
            };

            _aplicationRepositoryMock.Setup(r => r.GetToListAsync(It.IsAny<Expression<Func<PWRestrictionAddCard, bool>>>())).ReturnsAsync(new List<PWRestrictionAddCard>());

            // El usuario ya tiene 3 tarjetas de crédito activas
            var customerCards = new List<PWCustomerCard>
            {
                new PWCustomerCard { CognitoUserId = "USER-001", CardType = "Credito", Enabled = true },
                new PWCustomerCard { CognitoUserId = "USER-001", CardType = "Credito", Enabled = true },
                new PWCustomerCard { CognitoUserId = "USER-001", CardType = "Credito", Enabled = true }
            };

            _aplicationRepositoryMock.Setup(r => r.GetToListAsync(It.IsAny<Expression<Func<PWCustomerCard, bool>>>())).ReturnsAsync(customerCards);

            // Act
            var response = await _sut.RestrictionAddCardAsync(request);

            // Assert
            Assert.False(response.statusRequest);
            Assert.Equal(422, response.httpCode);
            Assert.Equal("El usuario supera la restriccion de numero de tarjetas de credito vinculadas", response.moreInformation);
        }

        /// <summary>
        /// Valida restricción cuando se supera el límite de tarjetas de Débito permitidas.
        /// Como NumRestrictionTotalTDD calculado es (NumRestrictionTotalCard [10] - NumRestrictionTotalTDC [3]) = 7,
        /// el usuario debe tener 7 o más tarjetas de débito para disparar la restricción.
        /// </summary>
        [Fact]
        public async Task RestrictionAddCardAsync_SuperaMaximoTarjetasDebito_DebeDevolver_422()
        {
            // Arrange
            var request = new RestrictionAddCardRequestDto
            {
                cognitoUserId = "USER-001",
                typePl = "debito",
                card_expiry = "12/2028",
                card_last_four_number = "1111"
            };

            _appCryptographySecurityBussinessMock.Setup(x => x.Encrypted(It.IsAny<string>())).Returns((string v) => v);
            _appCryptographySecurityBussinessMock.Setup(x => x.Decrypted(It.IsAny<string>())).Returns((string v) => v);

            _aplicationRepositoryMock
                .Setup(r => r.GetToListAsync(It.IsAny<Expression<Func<PWRestrictionAddCard, bool>>>()))
                .ReturnsAsync(new List<PWRestrictionAddCard>());

            // Creamos 7 tarjetas de débito para el usuario USER-001
            // Usamos fechas del día anterior para que no interfiera con la validación de "tarjetas agregadas por día"
            var customerCards = new List<PWCustomerCard>();
            for (int i = 1; i <= 7; i++)
            {
                customerCards.Add(new PWCustomerCard
                {
                    CognitoUserId = "USER-001",
                    CardType = "Debito",
                    Enabled = true,
                    CardExpiration = $"0{i}/2028",
                    CardLastFourNumber = $"000{i}",
                    PwResponseToken = $"TOKEN-DEBIT-{i}",
                    CreateDate = DateTime.Now.AddDays(-1)
                });
            }

            _aplicationRepositoryMock.Setup(r => r.GetToListAsync(It.IsAny<Expression<Func<PWCustomerCard, bool>>>())).ReturnsAsync(customerCards);

            // Act
            var response = await _sut.RestrictionAddCardAsync(request);

            // Assert
            Assert.NotNull(response);
            Assert.False(response.statusRequest);
            Assert.Equal(422, response.httpCode);
            Assert.Equal("El usuario supera la restriccion de numero de tarjetas de debito vinculadas", response.moreInformation);
        }

        /// <summary>
        /// Valida la restricción diaria por usuario de tarjetas agregadas exitosamente en el día actual (NumRestrictionAddCardDay = 3).
        /// </summary>
        [Fact]
        public async Task RestrictionAddCardAsync_SuperaLimiteTarjetasAgregadasPorDia_DebeDevolver_422()
        {
            // Arrange
            var request = new RestrictionAddCardRequestDto
            {
                cognitoUserId = "USER-001",
                typePl = "credito",
                card_expiry = "12/2028",
                card_last_four_number = "1111"
            };

            _appCryptographySecurityBussinessMock.Setup(x => x.Encrypted(It.IsAny<string>())).Returns((string v) => v);
            _appCryptographySecurityBussinessMock.Setup(x => x.Decrypted(It.IsAny<string>())).Returns((string v) => v);

            _aplicationRepositoryMock.Setup(r => r.GetToListAsync(It.IsAny<Expression<Func<PWRestrictionAddCard, bool>>>())).ReturnsAsync(new List<PWRestrictionAddCard>());

            // Seteamos propiedades clave para que no fallen los filtros previos de la tarjeta (Distinct tokens, decryption, etc.)
            // Aseguramos que solo haya 1 de Crédito para que NO salte la restricción de NumRestrictionTotalTDC (límite 3), 
            // pero que en total sumen 3 registros creados el día de HOY.
            var customerCards = new List<PWCustomerCard>
            {
                new PWCustomerCard { CognitoUserId = "USER-001", CardType = "Credito", CreateDate = DateTime.Now, Enabled = true, CardExpiration = "12/2028", CardLastFourNumber = "1111", PwResponseToken = "TOKEN-1" },
                new PWCustomerCard { CognitoUserId = "USER-001", CardType = "Debito", CreateDate = DateTime.Now, Enabled = true, CardExpiration = "11/2028", CardLastFourNumber = "2222", PwResponseToken = "TOKEN-2" },
                new PWCustomerCard { CognitoUserId = "USER-001", CardType = "Debito", CreateDate = DateTime.Now, Enabled = true, CardExpiration = "10/2028", CardLastFourNumber = "3333", PwResponseToken = "TOKEN-3" }
            };

            _aplicationRepositoryMock.Setup(r => r.GetToListAsync(It.IsAny<Expression<Func<PWCustomerCard, bool>>>())).ReturnsAsync(customerCards);

            // Act
            var response = await _sut.RestrictionAddCardAsync(request);

            // Assert
            Assert.NotNull(response);
            Assert.False(response.statusRequest);
            Assert.Equal(422, response.httpCode);
            Assert.Equal("El usuario supera la restriccion para agregar tarjetas por dia", response.moreInformation);
        }

    }
}