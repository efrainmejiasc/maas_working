using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using Vettica.Maas.App.MTParking.Data.ModelsContext;


namespace Vettica.Maas.App.MTParking.Data.ContextDb
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options) { }

        public virtual DbSet<MTParkingCreateSession> MTParkingCreateSession { get; set; }
        public virtual DbSet<MTParkingEndedSession> MTParkingEndedSession { get; set; }
        public virtual DbSet<MTNotificationSessionRequest> MTNotificationSessionRequest { get; set; }
        public virtual DbSet<MTParkingCustomer> MTParkingCustomer { get; set; }
        public virtual DbSet<MTPaymentOnDemandQuote> MTPaymentOnDemandQuote { get; set; }
        public virtual DbSet<MTParkingSessionInvoiceNotification> MTParkingSessionInvoiceNotification { get; set; }
        public virtual DbSet<MTParkingDeferredPayment> MTParkingDeferredPayment{ get; set; }

        public virtual DbSet<PWCustomerCard> PWCustomerCard { get; set; }
        public virtual DbSet<PWExecuteOrderTcClient> PWExecuteOrderTcClient { get; set; }
        public virtual DbSet<PWOrderTcClient> PWOrderTcClient { get; set; }
        public virtual DbSet<PWTransaction> PWTransaction { get; set; }
        public virtual DbSet<MTAccountingPaymentInvoice> MTAccountingPaymentInvoice { get; set; }
        public virtual DbSet<UserMaasApp> UserMaasApp { get; set; }
        public virtual DbSet<ModulePaymentMethodCard> ModulePaymentMethodCard { get; set; }
        public virtual DbSet<BlockUsers> BlockUsers{ get; set; }

        public virtual DbSet<MTParkingPrice> MTParkingPrice { get; set; }


        protected override void OnModelCreating(ModelBuilder modelentity)
        {
            modelentity.Entity<MTParkingCreateSession>(entity =>
            {
                entity.HasKey(e => e.MTParkingCreateSessionId).HasName("MTParkingCreateSession_pkey");

                entity.ToTable("MTParkingCreateSession", tb => tb.HasComment("Esta tabla almacena información sobre: Notificación enviada cuando un vehículo identificado accede al lugar de estacionamiento."));

                entity.HasIndex(e => new { e.SessionId, e.Ally }, "IX_MTParkingCreateSession_SessionId_Ally_Unique").IsUnique();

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
                entity.Property(e => e.PlaceName)
                   .HasMaxLength(100)
                   .HasComment("NombreEstacionamiento.");
                entity.Property(e => e.SessionId)
                    .HasMaxLength(50)
                    .HasComment("Identificador de la sesión de estacionamiento.");
                entity.Property(e => e.EndedSession)
                 .HasDefaultValueSql("false")
                 .HasComment("Valor de notificacion de final de session.");
                entity.Property(e => e.Ally)
                   .HasMaxLength(50)
                   .IsRequired (false)
                   .HasComment("Nombre del aliado.");
                entity.Property(e => e.Amount)
                    .HasPrecision(12, 2)
                    .IsRequired(false)
                    .HasComment("Monto preautorizado.");
                entity.Property(e => e.MaasAppId)
                .HasMaxLength(50)
                .IsRequired(false)
                .HasComment("Identificador del pago interno para auditoria.");
            });

            modelentity.Entity<MTParkingEndedSession>(entity =>
            {
                entity.HasKey(e => e.MTParkingEndedSessionId).HasName("MTParkingEndedSession_pkey");

                entity.ToTable("MTParkingEndedSession", tb => tb.HasComment("Esta tabla almacena información sobre: Notificación enviada cuando el vehículo sale del lugar de estacionamiento."));

                entity.HasIndex(e => new { e.SessionId, e.Ally }, "IX_MTParkingEndedSession_SessionId_Ally_Unique").IsUnique().HasFilter("((\"SessionId\" IS NOT NULL) AND (\"Ally\" IS NOT NULL))");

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
                entity.Property(e => e.PaymentStatus)
                    .HasMaxLength(50)
                    .HasComment("Estado del pago.");
                entity.Property(e => e.MaasAppId)
                  .HasMaxLength(50)
                  .HasComment("Identificador del pago interno para auditoria.");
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
                entity.Property(e => e.ObserverId)
                   .HasMaxLength(50).IsRequired(false)
                   .HasComment("Canal de entrada del usuario");
                entity.Property(e => e.Ally)
                   .HasMaxLength(50)
                   .IsRequired(false)
                   .HasComment("Nombre del aliado.");


                entity.HasOne(d => d.MTParkingCreateSession).WithOne(p => p.MTParkingEndedSession)
                      .HasPrincipalKey<MTParkingCreateSession>(p => new { p.SessionId, p.Ally })
                      .HasForeignKey<MTParkingEndedSession>(d => new { d.SessionId, d.Ally })
                      .HasConstraintName("fk_session_ally");
            });

            modelentity.Entity<MTNotificationSessionRequest>(entity =>
            {
                entity.HasKey(e => e.MTNotificationSessionRequestId).HasName("MTNotificationSessionRequest_pkey");

                entity.ToTable("MTNotificationSessionRequest", tb => tb.HasComment("Esta tabla almacena información todas las notificaciones provenientes de MITTE"));

                entity.Property(e => e.MTNotificationSessionRequestId)
                    .HasComment("Identificador autogenerado para cada registro.")
                    .HasColumnName("MTNotificationSessionRequestId");
                entity.Property(e => e.CreateDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
                //entity.Property(e => e.Payload)
                //    .HasMaxLength(10000)
                //    .HasComment("Contenido de la solicitud");
                entity.Property(e => e.Payload)
                    .HasColumnType("text")
                    .HasComment("Contenido de la solicitud");
                entity.Property(e => e.Url)
                    .HasMaxLength(100)
                    .HasComment("Endpoit que recibe la solicitud");
                entity.Property(e => e.Ally)
                  .HasMaxLength(50)
                  .IsRequired(false)
                  .HasComment("Identificador del patner.");
            });


            modelentity.Entity<MTParkingCustomer>(entity =>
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
                entity.Property(e => e.IdentificationNumber)
                     .HasMaxLength(50)
                     .HasComment("Numero de identificacion.");
                entity.Property(e => e.IdentificationType)
                    .HasMaxLength(10)
                    .HasComment("Tipo de identificacion.");
                entity.Property(e => e.CountryCode)
                    .HasMaxLength(10)
                    .HasComment("Codigo de pais.");
                entity.Property(e => e.Email)
                    .HasMaxLength(100)
                    .HasComment("Correo electronico.");
                entity.Property(e => e.SurName)
                    .HasMaxLength(100)
                    .HasComment("Apellido del cliente.");
                entity.Property(e => e.PhoneNumber)
                    .HasMaxLength(50)
                    .HasComment("Telefono del usuario.");
                entity.Property(e => e.CustomerName)
                   .HasMaxLength(50).
                    IsRequired(false)
                   .HasComment("Nombre personalizado del registro.");
            });


            modelentity.Entity<MTPaymentOnDemandQuote>(entity =>
            {
                entity.HasKey(e => e.MTPaymentOnDemandQuoteId).HasName("MTPaymentOnDemandQuote_pkey");

                entity.ToTable("MTPaymentOnDemandQuote", tb => tb.HasComment("Esta tabla almacena información sobre pagos bajo demanda en Mitte."));

                entity.Property(e => e.MTPaymentOnDemandQuoteId)
                    .HasComment("Identificador autogenerado para cada registro de pago bajo demanda.")
                    .HasColumnName("MTPaymentOnDemandId");
                entity.Property(e => e.CognitoUserId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Identificador único del usuario en Cognito.");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha y hora de creación del registro en la base de datos.");
                entity.Property(e => e.CredentialType)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Tipo de credencial utilizada (ej. licencia de conducir, pasaporte).");
                entity.Property(e => e.Currency)
                    .IsRequired()
                    .HasMaxLength(5)
                    .HasComment("Moneda utilizada en la transacción (ej. USD, EUR).");
                entity.Property(e => e.CustomerId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Identificador devuelto por Mitte al crear el cliente.");
                entity.Property(e => e.HttpResponseCode).HasComment("Código de respuesta HTTP recibido al procesar la transacción.");
                entity.Property(e => e.IssuanceTime)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Fecha y hora de emisión de la cotización en formato ISO 8601.");
                entity.Property(e => e.LocalIdentifier)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Identificador local de la credencial.");
                entity.Property(e => e.PaymentAmount1).HasComment("Monto del primer método de pago.");
                entity.Property(e => e.PaymentAmount2).HasComment("Monto del segundo método de pago.");
                entity.Property(e => e.PaymentType1)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Tipo del primer método de pago (ej. tarjeta de crédito, descuento).");
                entity.Property(e => e.PaymentType2)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Tipo del segundo método de pago (ej. tarjeta de crédito, descuento).");
                entity.Property(e => e.PlaceId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Identificador del lugar relacionado con la transacción.");
                entity.Property(e => e.QuoteId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Identificador único de la cotización.");
                entity.Property(e => e.ResponseDescription)
                    .HasMaxLength(2000)
                    .HasComment("Descripción de la respuesta recibida al procesar la transacción.");
                entity.Property(e => e.SessionId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Identificador único de la sesión de pago.");
                entity.Property(e => e.TaxIncluded).HasComment("Indica si los impuestos están incluidos en el monto total.");
                entity.Property(e => e.MaasAppId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Identificador único de la transacción de pago.");
                entity.Property(e => e.Ally)
                    .IsRequired(false)
                    .HasMaxLength(50)
                    .HasComment("Nombre aliado.");

                entity.HasOne(d => d.MTParkingEndedSession).WithMany(p => p.MTPaymentOnDemandQuotes)
                                    .HasPrincipalKey(p => new { p.SessionId, p.Ally })
                                     .HasForeignKey(d => new { d.SessionId, d.Ally })
           .HasConstraintName("fk_quote_ended_session");
            });


            modelentity.Entity<PWExecuteOrderTcClient>(entity =>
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
            });

            modelentity.Entity<PWOrderTcClient>(entity =>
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
            });


            modelentity.Entity<PWTransaction>(entity =>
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
            });

            modelentity.Entity<PWCustomerCard>(entity =>
            {
                entity.HasKey(e => e.PwCustomerCardId).HasName("PWCustomerCard_pkey");

                entity.ToTable("PWCustomerCard", tb => tb.HasComment("Esta tabla almacena tarjetas usadas por el cliente."));

                entity.Property(e => e.PwCustomerCardId).HasComment("Identificador único para cada registro de tarjeta.");
                entity.Property(e => e.CardCvv)
                    .HasMaxLength(50)
                    .HasComment("Codigo cvv de la tarjeta");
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

            });

            modelentity.Entity<MTParkingSessionInvoiceNotification>(entity =>
            {
                entity.HasKey(e => e.MTParkingSessionInvoiceNotificationId).HasName("MTParkingSessionInvoiceNotification_pkey");

                entity.ToTable("MTParkingSessionInvoiceNotification", tb => tb.HasComment("Almacena notificaciones de facturas asociadas a sesiones de parqueo."));

                entity.Property(e => e.MTParkingSessionInvoiceNotificationId)
                      .HasDefaultValueSql("nextval('\"MTParkingSessionInvoiceNotifi_MTParkingSessionInvoiceNotifi_seq\"'::regclass)")
                      .HasComment("Identificador único para cada notificación de factura.")
                      .HasColumnName("MTParkingSessionInvoiceNotificationId");
                entity.Property(e => e.AssignedRightId)
                      .IsRequired()
                      .HasMaxLength(150)
                      .HasComment("Identificador del derecho asignado relacionado con la sesión de parqueo.");
                entity.Property(e => e.CreateDate)
                      .HasDefaultValueSql("CURRENT_TIMESTAMP")
                      .HasComment("Fecha de creación del registro, asignada automáticamente.");
                entity.Property(e => e.InvoiceCode)
                      .IsRequired()
                      .HasMaxLength(500)
                      .HasComment("Código hash único de la factura.");
                entity.Property(e => e.InvoiceId)
                      .HasMaxLength(50)
                      .HasComment("Identificador único de la factura en el sistema emisor.");
                entity.Property(e => e.InvoiceNumber)
                      .HasMaxLength(50)
                      .HasComment("Número de la factura emitida.");
                entity.Property(e => e.InvoiceSystem)
                      .IsRequired()
                      .HasMaxLength(50)
                      .HasComment("Sistema de facturación (por ejemplo, DIAN, SAP).");
                entity.Property(e => e.InvoiceUrl)
                      .HasMaxLength(500)
                      .HasComment("URL para acceder a la factura digital.");
                entity.Property(e => e.PaymentId)
                      .IsRequired()
                      .HasMaxLength(50)
                      .HasComment("Identificador del pago asociado a la notificación.");
                entity.Property(e => e.QrCode)
                    .HasColumnType("text")
                    .HasComment("Código QR en formato base64 o cadena con la información de la factura.");
                entity.Property(e => e.SessionId)
                     .HasMaxLength(50).IsRequired(false)
                     .HasComment("Identificador de la sesión de estacionamiento.");
                entity.Property(e => e.Ally)
                      .HasMaxLength(50)
                      .IsRequired(false)
                     .HasComment("Nombre del aliado.");
            });

            modelentity.Entity<MTParkingDeferredPayment>(entity =>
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


            modelentity.Entity<MTAccountingPaymentInvoice>(entity =>
            {
                entity.HasKey(e => e.MTAccountingPaymentInvoiceId).HasName("MTAccountingPaymentInvoice_pkey");

                entity.ToTable("MTAccountingPaymentInvoice", tb => tb.HasComment("Tabla principal que almacena los registros de facturas de pagos contables para el sistema MAAS. Registra transacciones financieras con sus detalles completos."));

                entity.HasIndex(e => e.Reference, "MTAccountingPaymentInvoice_Reference_key").IsUnique();

                entity.HasIndex(e => e.PaymentDate, "idx_mtaccountingpaymentinvoice_paymentdate");
                entity.HasIndex(e => e.Reference, "idx_mtaccountingpaymentinvoice_reference");
                entity.HasIndex(e => e.UserId, "idx_mtaccountingpaymentinvoice_userid");
                entity.HasIndex(e => e.CognitoUserId, "idx_mtaccountingpaymentinvoice_cognitouserid");

                entity.Property(e => e.MTAccountingPaymentInvoiceId)
                    .HasComment("Identificador único autogenerado de la factura de pago. Llave primaria de la tabla.")
                    .HasColumnName("MTAccountingPaymentInvoiceId");
                entity.Property(e => e.Amount)
                    .HasPrecision(15, 2)
                    .HasComment("Monto total de la transacción. Incluye impuestos y comisiones.");
                entity.Property(e => e.CognitoUserId)
                    .HasMaxLength(50)
                    .HasComment("Identificador único del usuario en AWS Cognito (autenticación). Puede ser nulo para usuarios no autenticados via Cognito.");
                entity.Property(e => e.Commission)
                    .HasPrecision(15, 2)
                    .HasComment("Comisión aplicada por la plataforma o gateway de pago.");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha y hora de creación del registro. Se establece automáticamente al insertar.");
                entity.Property(e => e.Discount)
                    .HasPrecision(15, 2)
                    .HasComment("Monto de descuento aplicado a la transacción. Puede ser por promociones o cupones.");
                entity.Property(e => e.ExpirationDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha y hora de expiración del pago. Si no se completa antes de esta fecha, la transacción se cancela.");
                entity.Property(e => e.HttpCodeResponse).HasComment("Código de estado HTTP de la respuesta del gateway de pagos. Ej: 200=OK, 400=Error, etc.");
                entity.Property(e => e.HttpMessageResponse).HasComment("Mensaje de respuesta HTTP recibido del gateway de pagos. Contiene detalles de la transacción.");
                entity.Property(e => e.PaymentConcept).HasComment("Concepto o tipo de pago. Valores comunes: 1=Parqueadero, 2=Membresía, 3=Recarga, etc. Referencia a catálogo de conceptos.");
                entity.Property(e => e.PaymentDate).HasComment("Fecha y hora del pago en formato string. Usualmente en formato ISO 8601.");
                entity.Property(e => e.PaymentMethod).HasComment("Método de pago utilizado. Valores: 1=Tarjeta crédito, 2=Tarjeta débito, 3=Transferencia, 4=Efectivo, etc.");
                entity.Property(e => e.Reference)
                    .HasMaxLength(255)
                    .HasComment("Referencia única del pago. Generalmente proporcionada por el gateway de pagos. Único en el sistema.");
                entity.Property(e => e.SessionId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Identificador único de la sesión de pago. Usado para rastrear transacciones en múltiples pasos.");
                entity.Property(e => e.SubTotal)
                    .HasPrecision(15, 2)
                    .HasComment("Subtotal antes de impuestos y descuentos. Base calculada para aplicaciones fiscales.");
                entity.Property(e => e.Totalbase)
                    .HasPrecision(15, 2)
                    .HasComment("Base imponible para cálculo de IVA. Monto sobre el cual se aplican impuestos.");
                entity.Property(e => e.UserId).HasComment("Identificador del usuario en el sistema. Relacionado con la tabla de usuarios.");
                entity.Property(e => e.PayloadRequest)
                      .HasColumnType("text")
                      .HasComment("Json de la solicitud.");
            });

            modelentity.Entity<UserMaasApp>(entity =>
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

            });


            modelentity.Entity<ModulePaymentMethodCard>(entity =>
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

            modelentity.Entity<BlockUsers>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("BlockUsers_pkey");

                entity.ToTable("BlockUsers", tb => tb.HasComment("Tabla de bloqueos de usuarios"));

                entity.Property(e => e.Id)
                    .HasComment("ID único del bloqueo")
                    .UseIdentityAlwaysColumn(); // Para PostgreSQL identity

                entity.Property(e => e.UserId)
                    .HasComment("ID del usuario bloqueado");

                entity.Property(e => e.AllBlocked)
                    .HasDefaultValue(false)
                    .HasComment("Bloqueo total de usuario");

                entity.Property(e => e.ParkingBlocked)
                    .HasDefaultValue(false)
                    .HasComment("Bloqueo específico de parking");

                entity.Property(e => e.CabifyBlocked)
                    .HasDefaultValue(false)
                    .HasComment("Bloqueo específico de Cabify");

                entity.Property(e => e.DateCreate)
                    .HasDefaultValueSql("NOW()")
                    .HasComment("Fecha de creación");

                entity.Property(e => e.DateUpdate)
                    .HasComment("Fecha de actualización");
            });

            modelentity.Entity<MTParkingPrice>(entity =>
            {
                entity.HasKey(e => e.MTParkingPriceId).HasName("MTParkingPrice_pkey");

                entity.ToTable("MTParkingPrice", tb => tb.HasComment("Tabla que almacena los precios promedio de parqueaderos por ciudad y aliado."));

                entity.HasIndex(e => e.PlaceId, "MTParkingPrice_PlaceId_key").IsUnique();

                entity.Property(e => e.MTParkingPriceId)
                    .HasComment("Identificador único del registro de precio de parqueadero.")
                    .HasColumnName("MTParkingPriceId");
                entity.Property(e => e.Ally)
                    .HasMaxLength(50)
                    .HasComment("Nombre del aliado que provee la información del precio (ej. INCOMELEC).");
                entity.Property(e => e.City)
                    .HasMaxLength(100)
                    .HasComment("Ciudad donde se encuentra el parqueadero.");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha y hora de creación del registro. Se asigna automáticamente al momento de la inserción.");
                entity.Property(e => e.Enabled)
                    .HasDefaultValueSql("true")
                    .HasComment("Activo o inactivo dentro del sistaema.");
                entity.Property(e => e.PlaceId)
                    .HasMaxLength(50)
                    .HasComment("Identificador del parqueadero. Puede ser NULL cuando no aplica o no se tiene referencia externa.");
                entity.Property(e => e.PlaceName)
                    .HasMaxLength(100)
                    .HasComment("Nombre del parqueadero o establecimiento.");
                entity.Property(e => e.Price)
                    .HasPrecision(12, 2)
                    .IsRequired()
                    .HasComment("Costo promedio del parqueadero con IVA incluido.");
            });


            //OnModelCreatingPartial(modelentity);
        }

    }
}
