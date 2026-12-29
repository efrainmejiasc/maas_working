using Microsoft.EntityFrameworkCore;
using Vettica.Maas.App.PWPaymentsCard.Data.ModelsContext;


namespace Vettica.Maas.App.PWPaymentsCard.Data.ContextDb
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options) { }

        public virtual DbSet<KmsTransportKey> KmsTransportKeys { get; set; }
        public virtual DbSet<PWExecuteOrderTcClient> PWExecuteOrderTcClient { get; set; }
        public virtual DbSet<PWOrderTcClient> PWOrderTcClient { get; set; }
        public virtual DbSet<PWPerson> PWPerson { get; set; }
        public virtual DbSet<PWReverseTransaction> PWReverseTransaction { get; set; }
        public virtual DbSet<PWTokenizeCustomerCard> PWTokenizeCustomerCard { get; set; }
        public virtual DbSet<PWTransaction> PWTransaction { get; set; }
        public virtual DbSet<PWDisableCard> PWDisableCard { get; set; }
        public virtual DbSet<PWCustomerCard> PWCustomerCard { get; set; }
        public virtual DbSet<PWRequestFailed> PWTransactionFailed { get; set; }
        public virtual DbSet<PWRestrictionAddCard> PWRestrictionAddCard { get; set; }
        public virtual DbSet<PWDeferredTransaction> PWDeferredTransaction { get; set; }

        public virtual DbSet<MTParkingCustomer> MTParkingCustomer { get; set; }
        public virtual DbSet<MTParkingCreateSession> MTParkingCreateSession { get; set; }
        public virtual DbSet<MTParkingEndedSession> MTParkingEndedSession { get; set; }

        public virtual DbSet<ModulePaymentMethodCard> ModulePaymentMethodCard { get; set; }
        public virtual DbSet<ModulePaymentMethodUserCard> ModulePaymentMethodUserCard { get; set; }

        public virtual DbSet<JourneyInformationPayment> JourneyInformationPayment { get; set; }
        public virtual DbSet<MTParkingDeferredPayment> MTParkingDeferredPayment { get; set; }
        public virtual DbSet<UserMaasApp> UserMaasApp { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KmsTransportKey>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("KmsTransportKeys_pkey");

                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.Arn).HasMaxLength(128);
                entity.Property(e => e.Code).HasMaxLength(32);
                entity.Property(e => e.Key).HasMaxLength(1024);
            });

            modelBuilder.Entity<PWExecuteOrderTcClient>(entity =>
            {
                entity.HasKey(e => e.PwExecuteOrderTcClientId).HasName("PWExecuteOrderTcClient_pkey");

                entity.ToTable("PWExecuteOrderTcClient", tb => tb.HasComment("Esta tabla almacena información sobre la ejecución de órdenes de cliente en el sistema."));

                entity.Property(e => e.PwExecuteOrderTcClientId).HasComment("Identificador único para cada registro de ejecución de orden de cliente.");

                entity.Property(e => e.CognitoUserId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de usuario en Cognito asociado con la ejecución de la orden de cliente.");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha y hora de creación del registro en la tabla. Por defecto, se establece en la hora actual al insertar.");
                entity.Property(e => e.Ip)
                    .HasMaxLength(25)
                    .HasComment("Dirección IP asociada con la ejecución de la orden de cliente.");
                entity.Property(e => e.OrderUuid)
                    .HasMaxLength(50)
                    .HasComment("UUID de la orden asociada con la ejecución.");
                entity.Property(e => e.PwResponseCode)
                    .HasMaxLength(50)
                    .HasComment("Codigo de la respuesta PW.");
                entity.Property(e => e.PwResponseErrorCode)
                    .HasMaxLength(50)
                    .HasComment("Codigo de error en la respuesta PW, si existe error al ejecutar la orden.");
                entity.Property(e => e.PwResponseErrorDescription)
                    .HasMaxLength(500)
                    .HasComment("Descripcion de error en la respuesta PW, si existe error al ejecutar la orden.");
                entity.Property(e => e.PwResponseStatus)
                    .HasMaxLength(50)
                    .HasComment("Estado de la respuesta PW asociada con la ejecución de la orden de cliente.");
                entity.Property(e => e.PwResponseTransactionId)
                    .HasMaxLength(25)
                    .HasComment("Identificador de transacción asociado con la respuesta PW,  PWTransaction.PwResponseTransactionId.");
                entity.Property(e => e.PwResponseValidationHash)
                    .HasMaxLength(100)
                    .HasComment("Hash de validación de la respuesta PW asociada con la ejecución de la orden de cliente.");
                entity.Property(e => e.PwCustomerCardId)
                      .HasDefaultValueSql("0")
                      .HasComment("Clave foranea para tabla PWCustomerCard.");
                entity.Property(e => e.CancelDeferred)
                      .HasComment("Indica si el pago preautorizado se cancelo");
                entity.Property(e => e.ConfirmDeferred)
                      .HasComment("Indica si el pago preautorizado se confirmo");

            });

            modelBuilder.Entity<PWOrderTcClient>(entity =>
            {
                entity.HasKey(e => e.PwOrderTcClientId).HasName("PWOrderTcClient_pkey");

                entity.ToTable("PWOrderTcClient", tb => tb.HasComment("Esta tabla almacena información sobre órdenes de clientes en el sistema."));

                entity.Property(e => e.PwOrderTcClientId).HasComment("Identificador único para cada orden de cliente en la tabla.");
                entity.Property(e => e.CognitoUserId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de usuario en Cognito asociado con la orden.");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha y hora de creación del registro en la tabla. Por defecto, se establece en la hora actual al insertar.");
                entity.Property(e => e.Description)
                    .HasMaxLength(500)
                    .HasComment("Descripción de la orden.");
                entity.Property(e => e.Installments)
                    .HasDefaultValueSql("0")
                    .HasComment("Cantidad de cuotas asociadas a la orden.");
                entity.Property(e => e.PwResponseAmount)
                    .HasPrecision(10, 2)
                    .HasDefaultValueSql("0")
                    .HasComment("Monto asociada a la respuesta PW de la orden.");
                entity.Property(e => e.PwResponseClient)
                    .HasMaxLength(50)
                    .HasComment("Cliente asociado a la respuesta PW de la orden.");
                entity.Property(e => e.PwResponseClientUuid)
                    .HasMaxLength(50)
                    .HasComment("UUID del cliente asociado a la respuesta PW de la orden.");
                entity.Property(e => e.PwResponsePaid)
                    .HasDefaultValueSql("false")
                    .HasComment("Indica si la orden ha sido pagada o no en la respuesta PW.");
                entity.Property(e => e.PwResponseStatus)
                    .HasMaxLength(25)
                    .HasComment("Estado de la respuesta PW asociada a la orden.");
                entity.Property(e => e.PwResponseUuid)
                    .HasMaxLength(50)
                    .HasComment("UUID de la respuesta PW asociada a la orden.");
                entity.Property(e => e.PwResponseValidationHash)
                    .HasMaxLength(100)
                    .HasComment("Hash de validación de la respuesta PW asociada a la orden.");
                entity.Property(e => e.Reference)
                    .HasMaxLength(250)
                    .HasComment("Referencia asociada a la orden, PWTransaction.PwResponseTransactionId");
                entity.Property(e => e.Deferred).HasDefaultValue(false).HasComment("Indica si es una orden con pago preautorizado");
                entity.Property(e => e.PwMessageResponse).HasMaxLength(50).IsRequired(false).HasComment("Indica mensaje de respuesta desde PaymentsWay");
                entity.Property(e => e.PwCodeResponse).IsRequired(false).HasComment("Indica codigo de respuesta desde PaymentsWay");
            });

            modelBuilder.Entity<PWPerson>(entity =>
            {
                entity.HasKey(e => e.PwPersonId).HasName("PWPerson_pkey");

                entity.ToTable("PWPerson", tb => tb.HasComment("Esta tabla almacena información sobre personas en el sistema."));

                entity.Property(e => e.PwPersonId).HasComment("Identificador único para cada persona en la tabla.");
                entity.Property(e => e.CognitoUserId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de usuario en Cognito, si está asociado.");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha y hora de creación del registro en la tabla. Por defecto, se establece en la hora actual al insertar.");
                entity.Property(e => e.Email)
                    .HasMaxLength(70)
                    .HasComment("Dirección de correo electrónico de la persona.");
                entity.Property(e => e.Enabled).HasComment("Indica si la persona está habilitada o no en el sistema. Por defecto, se establece en falso.");
                entity.Property(e => e.FirstName)
                    .HasMaxLength(100)
                    .HasComment("El primer nombre de la persona.");
                entity.Property(e => e.IdenfificationType)
                    .HasMaxLength(10)
                    .HasComment("Tipo de identificación de la persona, como DNI, NIE, pasaporte, etc.");
                entity.Property(e => e.IdentificationNumber)
                    .HasMaxLength(50)
                    .HasComment("Número de identificación de la persona.");
                entity.Property(e => e.LastName)
                    .HasMaxLength(100)
                    .HasComment("El apellido de la persona.");
                entity.Property(e => e.Phone)
                    .HasMaxLength(50)
                    .HasComment("Número de teléfono de la persona.");
                entity.Property(e => e.PwResponsePersonId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de la respuesta de PW asociada a la persona");
                entity.Property(e => e.RuleAddCardCasePendingPending)
                   .HasComment("Indica si el usuario ya consumió su cupo extra de 1 tarjeta por deuda true: permite agregar, false: no permite agregar");

            });

            modelBuilder.Entity<PWRequestFailed>(entity =>
            {
                entity.HasKey(e => e.PwRequestFailedId).HasName("PWRequestFailed_pkey");

                entity.ToTable("PWRequestFailed", tb => tb.HasComment("Esta tabla almacena información sobre solicitudes fallidas en el sistema."));

                entity.Property(e => e.PwRequestFailedId).HasComment("Identificador único para cada registro de solicitud fallida.");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha y hora de creación del registro en la tabla. Por defecto, se establece en la hora actual al insertar.");
                entity.Property(e => e.Payload)
                    .HasMaxLength(2000)
                    .HasComment("Carga de la solicitud que falló.");
                entity.Property(e => e.PwHttpCodeResponse)
                    .HasMaxLength(10)
                    .HasComment("Código de respuesta HTTP asociado con la solicitud fallida.");
                entity.Property(e => e.PwHttpResponseData)
                    .HasMaxLength(2000)
                    .HasComment("Datos de respuesta HTTP asociados con la solicitud fallida.");
                entity.Property(e => e.CognitoUserId)
                   .HasMaxLength(50)
                   .HasComment("Identificador de usuario en Cognito asociado a el requesta a PW");
            });

            modelBuilder.Entity<PWReverseTransaction>(entity =>
            {
                entity.HasKey(e => e.PwReverseTransactionId).HasName("PWReverseTransaction_pkey");

                entity.ToTable("PWReverseTransaction", tb => tb.HasComment("Esta tabla almacena información sobre transacciones reversas en el sistema."));

                entity.Property(e => e.PwReverseTransactionId).HasComment("Identificador único para cada transacción reversa en la tabla.");
                entity.Property(e => e.CognitoUserId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de usuario en Cognito asociado con la transacción reversa.");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha y hora de creación del registro en la tabla. Por defecto, se establece en la hora actual al insertar.");
                entity.Property(e => e.PwTransactionId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de la transacción asociada a la reversa.");
                entity.Property(e => e.PwResponseValidationHash)
                   .HasMaxLength(100)
                   .HasComment("Hash de validación de la respuesta PW asociada al reverso.");
                entity.Property(e => e.PwResponseCode)
                      .HasDefaultValue(0)
                      .HasComment("Indica si la transacción fue exitosa o fallida");
                entity.Property(e => e.PwResponseErrorDescription)
                   .HasMaxLength(500)
                   .IsRequired(false)
                   .HasComment("Descripcion de error en la respuesta PW, si existe error al ejecutar la orden.");
            });

            modelBuilder.Entity<PWTokenizeCustomerCard>(entity =>
            {
                entity.HasKey(e => e.PwTokenizeCustomerCardId).HasName("PWTokenizeCustomerCard_pkey");

                entity.ToTable("PWTokenizeCustomerCard", tb => tb.HasComment("Esta tabla almacena información sobre la tokenización de tarjetas de cliente en el sistema."));

                entity.Property(e => e.PwTokenizeCustomerCardId).HasComment("Identificador único para cada registro de tokenización de tarjeta de cliente.");
                entity.Property(e => e.AuthorizeData)
                    .HasDefaultValueSql("false")
                    .HasComment("Indica si los datos de autorización fueron exitosos o no.");
                entity.Property(e => e.CardExpiration)
                    .HasMaxLength(50)
                    .HasComment("Fecha de expiracion de la tarjeta.");
                entity.Property(e => e.CardHolder)
                    .HasMaxLength(200)
                    .HasComment("Nombre del titular de la tarjeta.");
                entity.Property(e => e.CardLastFourNumber)
                    .HasMaxLength(50)
                    .HasComment("Ultimos cuatro numeros de la tarjeta.");
                entity.Property(e => e.CognitoUserId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de usuario en Cognito asociado con la tokenización de tarjeta de cliente.");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha y hora de creación del registro en la tabla. Por defecto, se establece en la hora actual al insertar.");
                entity.Property(e => e.PwResponseBank)
                    .HasMaxLength(50)
                    .HasComment("Banco asociado a la tarjeta en la tokenización en la respuesta de PW.");
                entity.Property(e => e.PwResponseBrand)
                    .HasMaxLength(50)
                    .HasComment("Franquicia asociada a la tarjeta en la tokenización en la respuesta de PW.");
                entity.Property(e => e.PwResponseCountry)
                    .HasMaxLength(50)
                    .HasComment("Codigo del pais asociado a la tarjeta en la tokenización en la respuesta de PW.");
                entity.Property(e => e.PwResponseCustomerId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de cliente en la respuesta PW.");
                entity.Property(e => e.PwResponseToken)
                    .HasMaxLength(250)
                    .HasComment("Token generado en la tokenización en la respuesta de PW.");
                entity.Property(e => e.PwResponseTokenizeId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de tokenización asociado con la respuesta PW.");
                entity.Property(e => e.PwResponseTransactionId).HasMaxLength(50);
                entity.Property(e => e.SaveCardSecure).HasColumnName("SaveCardSecure").HasDefaultValue(false);

            });

            modelBuilder.Entity<PWTransaction>(entity =>
            {
                entity.HasKey(e => e.PwTransactionId).HasName("PWTransaction_pkey");

                entity.ToTable("PWTransaction", tb => tb.HasComment("Esta tabla almacena información sobre transacciones realizadas en el sistema."));

                entity.Property(e => e.PwTransactionId).HasComment("Identificador único para cada transacción en la tabla.");
                entity.Property(e => e.AdditionalData)
                    .HasMaxLength(250)
                    .HasComment("Datos adicionales relacionados con la transacción.");
                entity.Property(e => e.Amount)
                    .HasPrecision(10, 2)
                    .HasDefaultValueSql("0")
                    .HasComment("Monto de la transacción.");
                entity.Property(e => e.CognitoUserId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de usuario en Cognito asociado con la transacción.");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha y hora de creación del registro en la tabla. Por defecto, se establece en la hora actual al insertar.");
                entity.Property(e => e.CurrencyCode)
                    .HasMaxLength(50)
                    .HasComment("Código de la moneda utilizada en la transacción.");
                entity.Property(e => e.Ip)
                    .HasMaxLength(25)
                    .HasComment("Dirección IP asociada con la transacción.");
                entity.Property(e => e.MaasAppId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de la Transaccion MaasApp asociada a la transacción.");
                entity.Property(e => e.Order)
                    .HasMaxLength(50)
                    .HasComment("Identificador UUID de orden asociado a la transacción.");
                entity.Property(e => e.PwResponsePersonId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de la persona asociada a la transacción en la respuesta.");
                entity.Property(e => e.PwResponseStatus)
                    .HasDefaultValueSql("false")
                    .HasComment("Estado de la respuesta PW asociada a la transacción.");
                entity.Property(e => e.PwResponseTransactionId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de la respuesta PW asociada a la transacción.");
                entity.Property(e => e.PwResponseValidationHash)
                    .HasMaxLength(100)
                    .HasComment("Hash de validación de la respuesta PW asociada a la transacción.");
                entity.Property(e => e.ParentPwTransactionId)
                     .HasMaxLength(50)
                     .HasDefaultValueSql("NULL::character varying")
                     .HasComment("Indica si la transacción deriva de una anterior (Transaction ID de la transacción padre).");
                entity.Property(e => e.ModuleName)
                     .HasMaxLength(50)
                     .HasDefaultValueSql("NULL::character varying")
                     .HasComment("Indica nombre del servicio en la aplicacion MaasApp");
            });

            modelBuilder.Entity<PWDisableCard>(entity =>
            {
                entity.HasKey(e => e.PwDisableCarId).HasName("PWDisableCard_pkey");

                entity.ToTable("PWDisableCard", tb => tb.HasComment("Esta tabla almacena tarjetas desactivadas asociadas a tokenizaciones."));

                entity.Property(e => e.PwDisableCarId).HasComment("Identificador único para cada registro de la desactivacion de tarjeta.");
                entity.Property(e => e.CardId)
                    .HasMaxLength(50)
                    .HasComment("Id de la tarjeta desactivada");
                entity.Property(e => e.CognitoUserId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de usuario en Cognito asociado a el requesta a PW.");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha y hora de creación del registro en la tabla. Por defecto, se establece en la hora actual al insertar.");
                entity.Property(e => e.PwResponseMessage)
                    .HasMaxLength(250)
                    .HasComment("Mensaje descriptivo de respuesta en la desactivacion de la tarjeta.");
                entity.Property(e => e.PwResponseStatus)
                    .HasDefaultValueSql("false")
                    .HasComment("Estado de respuesta en la desactivacion de la tarjeta.");
                entity.Property(e => e.PwResponseTransactionId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de la respuesta PW asociada a la transacción.");
            });

            modelBuilder.Entity<PWCustomerCard>(entity =>
            {
                entity.HasKey(e => e.PwCustomerCardId).HasName("PWCustomerCard_pkey");

                entity.ToTable("PWCustomerCard", tb => tb.HasComment("Esta tabla almacena tarjetas usadas por el cliente."));

                entity.Property(e => e.PwCustomerCardId).HasComment("Identificador único para cada registro de tarjeta.");
                entity.Property(e => e.CardExpiration)
                    .HasMaxLength(50)
                    .HasComment("Año y mes de expiracion de la tarjeta");
                entity.Property(e => e.CardLastFourNumber)
                    .HasMaxLength(50)
                    .HasComment("Ultimos cuatro numeros de tarjeta MD5");
                entity.Property(e => e.CognitoUserId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de usuario en Cognito asociado a la solicitud.");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha de creacion del registro.");
                entity.Property(e => e.Enabled)
                    .HasDefaultValueSql("false")
                    .HasComment("Estado de la tarjeta.");
                entity.Property(e => e.RevokeDate).HasComment("Fecha de desactivacion de la tarjeta.");
                entity.Property(e => e.PwResponseBank)
                   .HasMaxLength(50)
                   .HasComment("Banco asociado a la tarjeta en la tokenización en la respuesta de PW.");
                entity.Property(e => e.PwResponseBrand)
                    .HasMaxLength(50)
                    .HasComment("Franquicia asociada a la tarjeta en la tokenización en la respuesta de PW.");
                entity.Property(e => e.PwResponseToken)
                   .HasMaxLength(250)
                   .HasComment("Token generado en la tokenización en la respuesta de PW.");
                entity.Property(e => e.CardType)
                  .HasMaxLength(50)
                  .HasComment("Tipo de la Tarjeta");
                entity.Property(e => e.DefaultCard)
                   .HasDefaultValueSql("false")
                   .HasComment("Tarjeta predeterminada para pagos.");
                entity.Property(e => e.SaveCardSecure).HasColumnName("SaveCardSecure").HasDefaultValue(false);
            });

            modelBuilder.Entity<MTParkingCustomer>(entity =>
            {
                entity.HasKey(e => e.MTParkingCustomerId).HasName("MTParkingCustomer_pkey");

                entity.ToTable("MTParkingCustomer", tb => tb.HasComment("Esta tabla almacena información sobre clientes creados en Mitte."));

                entity.Property(e => e.MTParkingCustomerId)
                    .HasComment("Identificador autogenerado para cada registro.")
                    .HasColumnName("MTParkingCustomerId");
                entity.Property(e => e.AutoAssign).HasComment("Parquiaderos autoasignados");
                entity.Property(e => e.ChannelId)
                    .HasMaxLength(50)
                    .HasComment("Identificador del Canal.");
                entity.Property(e => e.CognitoUserId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de cognito.");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha y hora en que se creó el registro.");
                entity.Property(e => e.Enabled)
                    .IsRequired()
                    .HasDefaultValueSql("true")
                    .HasComment("Cliente activo");
                entity.Property(e => e.ExternalId)
                    .HasMaxLength(50)
                    .HasComment("Identificador MaasApp.");
                entity.Property(e => e.CustomerId)
                   .HasMaxLength(50)
                   .HasComment("Identificador Mitte.");
                entity.Property(e => e.LocalIdentifier)
                    .HasMaxLength(50)
                    .HasComment("Numero identificacion.");
                entity.Property(e => e.Name)
                    .HasMaxLength(100)
                    .HasComment("Nombre dl cliente.");
                entity.Property(e => e.Type)
                    .HasMaxLength(50)
                    .HasComment("Tipo de identificacion");
            });

            modelBuilder.Entity<MTParkingCreateSession>(entity =>
            {
                entity.HasKey(e => e.MTParkingCreateSessionId).HasName("MTParkingCreateSession_pkey");

                entity.ToTable("MTParkingCreateSession", tb => tb.HasComment("Esta tabla almacena información sobre: Notificación enviada cuando un vehículo identificado accede al lugar de estacionamiento."));

                entity.Property(e => e.MTParkingCreateSessionId)
                    .HasComment("Identificador autogenerado para cada sesión de estacionamiento.")
                    .HasColumnName("MTParkingCreateSessionId");
                entity.Property(e => e.ActualStart).HasComment("Marca de tiempo UTC cuando comenzó la actividad.");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha y hora en que se creó el registro.");
                entity.Property(e => e.CredentialType)
                    .HasMaxLength(50)
                    .HasComment("Tipo de credencial utilizada para identificar el vehículo.");
                entity.Property(e => e.LocalIdentifier)
                    .HasMaxLength(50)
                    .HasComment("Valor de la credencial identificada.");
                entity.Property(e => e.PlaceId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de la ubicación de estacionamiento.");
                entity.Property(e => e.SessionId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de la sesión de estacionamiento.");
                entity.Property(e => e.EndedSession)
                 .HasDefaultValueSql("false")
                 .HasComment("Valor de notificacion de final de session.");
                entity.Property(e => e.Amount)
                     .HasPrecision(12, 2)
                     .IsRequired(false)
                     .HasComment("Monto preautorizado.");
                entity.Property(e => e.MaasAppId)
                  .HasMaxLength(50)
                  .IsRequired(false)
                  .HasComment("Identificador del pago interno para auditoria.");
                entity.Property(e => e.Ally)
                 .HasMaxLength(50)
                 .IsRequired(false)
                 .HasComment("Nombre del aliado.");
            });

            modelBuilder.Entity<MTParkingEndedSession>(entity =>
            {
                entity.HasKey(e => e.MTParkingEndedSessionId).HasName("MTParkingEndedSession_pkey");

                entity.ToTable("MTParkingEndedSession", tb => tb.HasComment("Esta tabla almacena información sobre: Notificación enviada cuando el vehículo sale del lugar de estacionamiento."));

                entity.Property(e => e.MTParkingEndedSessionId)
                    .HasComment("Identificador autogenerado para cada registro.")
                    .HasColumnName("MTParkingEndedSessionId");
                entity.Property(e => e.ActualEnd).HasComment("Marca de tiempo UTC cuando terminó la actividad.");
                entity.Property(e => e.ActualStart).HasComment("Marca de tiempo UTC cuando comenzó la actividad.");
                entity.Property(e => e.AmountDue)
                    .HasPrecision(10, 2)
                    .HasDefaultValueSql("0")
                    .HasComment("Monto adeudado por la estancia.");
                entity.Property(e => e.AmountPaid)
                    .HasPrecision(10, 2)
                    .HasDefaultValueSql("0")
                    .HasComment("Monto pagado por la estancia.");
                entity.Property(e => e.AssumedExit).HasComment("Falso si el vehículo es identificado saliendo, Verdadero si se asume por un proceso manual o automático.");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha y hora en que se creó el registro.");
                entity.Property(e => e.CredentialType)
                    .HasMaxLength(50)
                    .HasComment("Tipo de credencial utilizada para identificar el vehículo.");
                entity.Property(e => e.Currency)
                    .HasMaxLength(3)
                    .HasComment("Moneda del monto, usando el estándar ISO-4217.");
                entity.Property(e => e.LocalIdentifier)
                    .HasMaxLength(50)
                    .HasComment("Valor de la credencial identificada.");
                entity.Property(e => e.MaasAppId)
                    .HasMaxLength(50)
                    .HasComment("Identificador del pago interno para auditoria.");
                entity.Property(e => e.PaymentStatus)
                    .HasMaxLength(50)
                    .HasComment("Estado del pago.");
                entity.Property(e => e.PlaceId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de la ubicación de estacionamiento.");
                entity.Property(e => e.QuoteId)
                    .HasMaxLength(50)
                    .HasComment("Identificador único de la cotización.");
                entity.Property(e => e.SessionId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de la sesión de estacionamiento.");
                entity.Property(e => e.TaxIncluded).HasComment("Define inclusion de impuestos.");
                entity.Property(e => e.PaymentDate)
                  .HasDefaultValueSql("CURRENT_TIMESTAMP")
                  .HasComment("Fecha y hora del pago.");
                entity.Property(e => e.Ally)
                 .HasMaxLength(50)
                 .IsRequired(false)
                 .HasComment("Nombre del aliado.");
            });


            modelBuilder.Entity<PWRestrictionAddCard>(entity =>
            {
                entity.HasKey(e => e.PwRestrictionAddCardId).HasName("PWRestrictionAddCard_pkey");

                entity.ToTable("PWRestrictionAddCard", tb => tb.HasComment("Esta tabla almacena restricciones relacionadas con la adición de tarjetas por parte de usuarios."));

                entity.Property(e => e.PwRestrictionAddCardId).HasComment("Identificador único para cada restricción.");
                entity.Property(e => e.CardExpiration)
                    .HasMaxLength(50)
                    .HasComment("Fecha de expiración de la tarjeta.");
                entity.Property(e => e.CardLastFourNumber)
                    .HasMaxLength(50)
                    .HasComment("Últimos cuatro dígitos del número de la tarjeta.");
                entity.Property(e => e.CognitoUserId)
                    .HasMaxLength(50)
                    .HasComment("Identificador del usuario en el sistema Cognito.");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha y hora en que se creó el registro.");
            });

            modelBuilder.Entity<UserMaasApp>(entity =>
            {
                entity.HasKey(e => e.PkUserId).HasName("PK_User");

                entity.ToTable("UserMaasApp");
                entity.HasIndex(e => e.ExpeditionPlaceId, "IX_UserMaasApp_ExpeditionPlaceId");
                entity.HasIndex(e => e.IdentificationTypeId, "IX_UserMaasApp_IdentificationTypeId");
                entity.Property(e => e.PkUserId).HasColumnName("PK_UserId");

                entity.Property(e => e.PhoneNumber).HasMaxLength(64);
                entity.Property(e => e.FirstName).HasMaxLength(50);
                entity.Property(e => e.SecondName).HasMaxLength(50);
                entity.Property(e => e.FirstLastName).HasMaxLength(50);
                entity.Property(e => e.SecondLastName).HasMaxLength(50);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.HasIndex(e => e.FirmwareMobile, "usermaasapp_key_idx").HasMethod("hash");
                entity.Property(e => e.FirmwareMobile).HasColumnType("text").IsRequired(false).HasComment("Número de firmware móvil");
                entity.Property(e => e.AuthenticateDate).HasColumnName("AuthenticateDate");
                entity.Property(e => e.CreateDate).HasColumnName("CreateDate").HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.IsEnable).HasColumnName("IsEnable");
                entity.Property(e => e.IsAuthenticate).HasColumnName("IsAuthenticate");
                entity.Property(e => e.IdentificationTypeId).HasColumnName("IdentificationTypeId");
                entity.Property(e => e.Identification).HasMaxLength(50);
                entity.Property(e => e.DateExpedition).HasColumnName("DateExpedition").HasColumnType("date").IsRequired(false);
                entity.Property(e => e.ExpeditionPlaceId).HasColumnName("ExpeditionPlaceId");
                entity.Property(e => e.OperationId).HasMaxLength(1024);
                entity.Property(e => e.SesionId).HasMaxLength(1024);
                entity.Property(e => e.TypeOtp).HasColumnName("TypeOtp");
                entity.Property(e => e.OtpAuthenticationDate).HasColumnName("OtpAuthenticationDate").HasColumnType("timestamptz").IsRequired(false);
                entity.Property(e => e.PinId).HasMaxLength(50);
                entity.Property(e => e.LinkedWallet).HasColumnName("LinkedWallet");
                entity.Property(e => e.NumberWalletDiferentInformation).HasColumnName("NumberWalletDiferentInformation");
                entity.Property(e => e.TutorialViewed).HasColumnName("TutorialViewed").IsRequired(false).HasDefaultValue(false);
                entity.Property(e => e.Provider).HasMaxLength(20);
                entity.Property(e => e.IdAdvertising).HasMaxLength(120);
                entity.Property(e => e.DateTermsConditions).HasColumnName("DateTermsConditions").HasColumnType("timestamptz").IsRequired(false);
                entity.Property(e => e.TermsConditionsId).HasColumnType("bigint").IsRequired(false);
                entity.Property(e => e.OtpsGenerated).HasColumnName("OTPsGenerated");
                entity.Property(e => e.DateOtpsGenerated).HasColumnName("DateOTPsGenerated");
                entity.Property(e => e.QuerysTullave).HasColumnType("bigint");
                entity.Property(e => e.QuerysCityMapper).HasColumnType("bigint");
                entity.Property(e => e.Recharges).HasColumnType("integer");
                entity.Property(e => e.CognitoUserId).HasColumnType("uuid").HasComment("Id del usuario de cognito (uuid sub del tokenId de cognito)");
                entity.Property(e => e.Address).IsRequired(false).HasMaxLength(300).HasComment("Direccion del usuario.");
                entity.Property(e => e.ValidateIdentity).HasColumnName("ValidateIdentity").IsRequired().HasDefaultValue(false);
                entity.Property(e => e.BirthDate).HasColumnName("BirthDate").HasColumnType("timestamptz").IsRequired(false);
                entity.Property(e => e.HashUser).HasMaxLength(65);
                entity.Property(e => e.ValidateIdentityDate).HasDefaultValue(null).IsRequired(false).HasComment("Fecha de validacion de identidad.");
                entity.Property(e => e.ValidateIdentityEmail).HasMaxLength(100).IsRequired(false).HasComment("Email para validacion de identidad.");
                //entity.Property(e => e.TutorialViewed).HasColumnName("TutorialViewed").IsRequired(false).HasDefaultValue(false);

            });


            modelBuilder.Entity<ModulePaymentMethodCard>(entity =>
            {
                entity.HasKey(e => e.ModulePaymentMethodCardId).HasName("ModulePaymentMethodCard_pkey");

                entity.ToTable("ModulePaymentMethodCard", tb => tb.HasComment("Tabla que almacena los diferentes módulos de pago disponibles en el sistema"));

                entity.HasIndex(e => e.ModuleName, "ModulePaymentMethodCard_ModuleName_key").IsUnique();

                entity.Property(e => e.ModulePaymentMethodCardId).HasComment("Identificador único autoincremental del módulo de pago");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha y hora de creación del registro del módulo de pago");
                entity.Property(e => e.Enabled)
                    .HasDefaultValueSql("true")
                    .HasComment("Indica si el módulo de pago está activo y disponible para su uso (true/false)");
                entity.Property(e => e.OnlyCredit)
                    .HasDefaultValueSql("true")
                    .HasComment("Indica si el módulo acepta solo tarjeta de credito");
                entity.Property(e => e.ModuleName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Nombre único del módulo de negocio");
            });

            modelBuilder.Entity<ModulePaymentMethodUserCard>(entity =>
            {
                entity.HasKey(e => e.ModulePaymentMethodUserCardId).HasName("ModulePaymentMethodUserCard_pkey");

                entity.ToTable("ModulePaymentMethodUserCard", tb => tb.HasComment("Tabla de relación entre usuarios, sus tarjetas y los módulos de pago disponibles"));

                entity.Property(e => e.ModulePaymentMethodUserCardId).HasComment("Identificador único autoincremental de la relación");
                entity.Property(e => e.CognitoUserId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Identificador del usuario en Cognito (AWS)");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha y hora de creación de esta relación");
                entity.Property(e => e.Enabled)
                    .HasDefaultValueSql("true")
                    .HasComment("Indica si esta relación tarjeta-módulo está activa para el usuario");
                entity.Property(e => e.ModulePaymentMethodCardId).HasComment("Referencia al módulo de pago en la tabla ModulePaymentMethodCard");
                entity.Property(e => e.PwCustomerCardId).HasComment("Referencia a la tarjeta del usuario en la tabla PWCustomerCard");

                entity.HasOne(d => d.ModulePaymentMethod).WithMany(p => p.ModulePaymentMethodUserCards)
                    .HasForeignKey(d => d.ModulePaymentMethodCardId)
                    .HasConstraintName("fk_modulepaymentmethodcard");
            });

            modelBuilder.Entity<PWDeferredTransaction>(entity =>
            {
                // Nombre de la tabla y esquema
                entity.ToTable("PWDeferredTransaction");

                // Clave primaria
                entity.HasKey(e => e.PwDeferredTransactionId).HasName("PwDeferredTransactionId_pkey");

                // Configuración de columnas
                entity.Property(e => e.PwDeferredTransactionId)
                    .HasColumnName("PwDeferredTransactionId")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.CognitoUserId)
                   .HasColumnName("CognitoUserId")
                   .IsRequired()
                   .HasMaxLength(50);

                entity.Property(e => e.MaasAppId)
                    .HasColumnName("MaasAppId")
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.MaasAppIdParent)
                    .HasColumnName("MaasAppIdParent")
                    .IsRequired(false)
                    .HasMaxLength(50);

                entity.Property(e => e.DeferredAmount)
                    .HasColumnName("DeferredAmount")
                    .IsRequired()
                    .HasColumnType("decimal(15,2)");

                entity.Property(e => e.DeferredAmountFinal)
                    .HasColumnName("DeferredAmountFinal")
                    .HasColumnType("decimal(15,2)");

                entity.Property(e => e.DeferredAmountDifference)
                    .HasColumnName("DeferredAmountDifference")
                    .HasColumnType("decimal(15,2)");

                entity.Property(e => e.DeferredAmountDebit)
                    .HasColumnName("DeferredAmountDebit")
                    .HasColumnType("decimal(15,2)");

                entity.Property(e => e.Status)
                    .HasColumnName("Status")
                    .HasMaxLength(50);

                entity.Property(e => e.StatusOK)
                    .HasColumnName("StatusOK")
                    .HasDefaultValue(false);

                entity.Property(e => e.Confirm)
                    .HasColumnName("Confirm")
                    .HasDefaultValue(false);

                entity.Property(e => e.Cancel)
                    .HasColumnName("Cancel")
                    .HasDefaultValue(false);

                entity.Property(e => e.CreateDate)
                    .HasColumnName("CreateDate")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.ConfirmationDate)
                    .HasColumnName("ConfirmationDate");

                entity.Property(e => e.PwCustomerCardId)
                    .HasColumnName("PwCustomerCardId")
                    .HasDefaultValue(0);

                entity.Property(e => e.ModuleName)
                    .HasColumnName("ModuleName")
                    .HasMaxLength(50);

                entity.Property(e => e.PwResponseTransactionId)
                    .HasColumnName("PwResponseTransactionId")
                    .HasDefaultValue(null)
                    .HasMaxLength(50);

                entity.Property(e => e.ParentPwTransactionId)
                    .HasColumnName("ParentPwTransactionId")
                    .HasDefaultValue(null)
                    .HasMaxLength(50);

                entity.Property(e => e.DirectCancel)
                      .HasColumnName("DirectCancel")
                      .HasDefaultValue(false)
                      .IsRequired();

                // Índices para mejorar performance
                entity.HasIndex(e => e.MaasAppId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.CreateDate);
                entity.HasIndex(e => e.PwCustomerCardId);
            });

            modelBuilder.Entity<JourneyInformationPayment>(entity =>
            {
                entity.HasKey(e => e.JourneyInformationPaymentId).HasName("JourneyInformationPaymentId_PK");

                entity.ToTable("JourneyInformationPayment");

                entity.Property(e => e.AmountCollected).HasPrecision(10, 2);
                entity.Property(e => e.CardBrand).HasMaxLength(20);
                entity.Property(e => e.CardLastFourNumber).HasMaxLength(4);
                entity.Property(e => e.CardType).HasMaxLength(10);
                entity.Property(e => e.CreateDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.MaasAppId).HasMaxLength(50);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(30);
                entity.Property(e => e.JourneyInformationUserId).IsRequired();
            });


            modelBuilder.Entity<MTParkingDeferredPayment>(entity =>
            {

                entity.HasKey(e => e.MTParkingDeferredPaymentId).HasName("MTParkingDeferredPayment_pkey");

                entity.ToTable("MTParkingDeferredPayment", tb => tb.HasComment("Almacena Pagos diferidos."));

                entity.Property(e => e.MTParkingDeferredPaymentId)
                   .HasColumnName("MTParkingDeferredPaymentId")
                   .ValueGeneratedOnAdd();

                entity.Property(e => e.SessionId)
                       .IsRequired()
                       .HasMaxLength(50)
                       .HasColumnName("SessionId");
                entity.Property(e => e.Amount)
                       .HasColumnType("decimal(10,2)")
                       .HasDefaultValue(0m)
                       .HasColumnName("Amount");
                entity.Property(e => e.AmountDeferred)
                       .HasColumnType("decimal(10,2)")
                       .HasDefaultValue(0m)
                       .HasColumnName("AmountDeferred");
                entity.Property(e => e.MaasAppId)
                       .IsRequired()
                       .HasMaxLength(50)
                       .HasColumnName("MaasAppId");
                entity.Property(e => e.PaymentStatus)
                       .IsRequired()
                       .HasMaxLength(50)
                       .HasColumnName("PaymentStatus");
                entity.Property(e => e.OrderUuid)
                       .IsRequired()
                       .HasMaxLength(50)
                       .HasColumnName("OrderUuid");
                entity.Property(e => e.TransactionId)
                       .IsRequired()
                       .HasMaxLength(50)
                       .HasColumnName("TransactionId");
                entity.Property(e => e.CreateDate)
                       .IsRequired()
                       .HasDefaultValueSql("CURRENT_TIMESTAMP")
                       .HasColumnName("CreateDate");
                entity.Property(e => e.CognitoUserId)
                      .HasMaxLength(50)
                      .HasComment("Identificador Cognito AWS.");
                entity.Property(e => e.PwCustomerCardId)
                        .HasDefaultValueSql("0")
                        .HasComment("Clave foranea para tabla PWCustomerCard.");
                entity.Property(e => e.Ally)
                       .HasMaxLength(50)
                       .IsRequired(false)
                       .HasComment("Nombre del aliado.");

                // Índices para mejorar performance
                entity.HasIndex(e => e.SessionId)
                       .HasDatabaseName("IX_MTParkingDeferredPayment_SessionId");

                entity.HasIndex(e => e.OrderUuid)
                       .HasDatabaseName("IX_MTParkingDeferredPayment_MaasAppId")
                       .IsUnique();

                entity.HasIndex(e => e.TransactionId)
                       .HasDatabaseName("IX_MTParkingDeferredPayment_TransactionId")
                       .IsUnique();

                entity.HasIndex(e => e.CreateDate)
                       .HasDatabaseName("IX_MTParkingDeferredPayment_CreateDate");

                entity.HasIndex(e => e.PaymentStatus)
                       .HasDatabaseName("IX_MTParkingDeferredPayment_PaymentStatus");
            });

        }


        //OnModelCreatingPartial(modelBuilder);
    }

}

