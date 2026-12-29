using Microsoft.EntityFrameworkCore;
using System.Data;
using Vettica.Maas.App.BankCo.Data.ModelsContext;

namespace Vettica.Maas.App.BankCo.Data.ContextDb
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options) { }

        public virtual DbSet<BankcoPaySessionToken> BankcoPaySessionToken { get; set; }

        public virtual DbSet<BankcoUserWallet> BankcoUserWallet { get; set; }

        public virtual DbSet<UserMaasApp> UserMaasApp { get; set; }

        public virtual DbSet<BankcoWalletPayment> BankcoWalletPayments { get; set; }

        public virtual DbSet<OtpConfirmation> OtpConfirmations { get; set; }

        public virtual DbSet<BankcoCashIn> BankcoCashIn { get; set; }

        public virtual DbSet<EventCounter> EventCounter { get; set; }


        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) => optionsBuilder.UseNpgsql("Server=localhost;Port=5432;Database=dbVetticaMaas;User Id=postgres;Password=REDACTED;");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OtpConfirmation>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasMaxLength(64);
                entity.Property(e => e.CreateDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.ExpirationDate).HasDefaultValueSql("CURRENT_TIMESTAMP + interval '5 minutes'");
                entity.Property(e => e.FirmwareMobile).HasMaxLength(128);
                entity.Property(e => e.Enable).HasDefaultValue(true);
            });

            modelBuilder.Entity<BankcoPaySessionToken>(entity =>
            {
                entity.HasKey(e => e.CodeId).HasName("BankcoPaySessionToken_pkey");

                entity.ToTable("BankcoPaySessionToken", tb => tb.HasComment("Tabla maestro para tokens BALM segun ambito"));

                entity.Property(e => e.CodeId)
                    .HasMaxLength(64)
                    .HasComment("Codgo primario MaasPay");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha de creacion del registro");
                entity.Property(e => e.Product)
                    .HasMaxLength(128)
                    .HasComment("Producto Api Bancolombia");
                entity.Property(e => e.Scope)
                    .HasMaxLength(256)
                    .HasComment("Ambito Api Bancolombia");
                entity.Property(e => e.Token)
                    .HasMaxLength(2048)
                    .HasComment("Token segun ambito");
            });

            modelBuilder.Entity<BankcoUserWallet>(entity =>
            {
                entity.HasKey(e => e.IdUserWallet).HasName("BankcoUserWallet_pkey");

                entity.ToTable("BankcoUserWallet", tb => tb.HasComment("Tabla de usuarios de BALM"));

                entity.HasIndex(e => e.FirmwareMobile, "bankcouser_key_idx").HasMethod("hash");

                entity.Property(e => e.BirthDate).HasComment("Fecha Nacimiento");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha de creacion del registro");
                entity.Property(e => e.DocumentNumber)
                    .HasMaxLength(25)
                    .HasComment("Numero de documento");
                entity.Property(e => e.DocumentType)
                    .HasMaxLength(20)
                    .HasComment("Tipo de documento");
                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasComment("Dirección de correo electronico");
                entity.Property(e => e.EmailNoPrivate)
                    .HasMaxLength(100)
                    .HasComment("Dirección de correo electronico no privada (no Apple)");
                entity.Property(e => e.EnrollmentKey)
                    .HasMaxLength(1024)
                    .HasComment("Llave de enrolamiento");
                entity.Property(e => e.FirmwareMobile)
                    .IsRequired()
                    .HasMaxLength(128)
                    .HasComment("Número de firmware móvil");
                entity.Property(e => e.Key)
                    .HasMaxLength(20)
                    .HasComment("Clave de enrolamiento");
                entity.Property(e => e.Name)
                    .HasMaxLength(100)
                    .HasComment("Primer nombre");
                entity.Property(e => e.PhoneNumber)
                    .HasMaxLength(25)
                    .HasComment("Numero de telefono");
                entity.Property(e => e.PinPassword)
                    .HasMaxLength(1024)
                    .HasComment("Clave Cifrada");
                entity.Property(e => e.ProductTermsVersion)
                    .HasComment("Version de terminos y condiciones");
                entity.Property(e => e.RelationShipId)
                    .HasMaxLength(100)
                    .HasComment("Id de relacion BALM-MaasPay");
                entity.Property(e => e.SurName)
                    .HasMaxLength(100)
                    .HasComment("Primer apellido");
                entity.Property(e => e.Syncronization)
                       .HasComment("Operacion de sincronizacion exitosa");
                entity.Property(e => e.CognitoUserId).HasColumnType("uuid");
                entity.Property(e => e.UserEnabled)
                       .HasComment("Usuario activo o no activo");
                entity.Property(e => e.NumberMasked)
                      .HasMaxLength(100)
                      .HasComment("Numero de telefono enmascarado que retorna Bancolombia");

                entity.Property(e => e.FailedLoginCounter).HasDefaultValue(0).HasComment("Contador de inicios de sesion fallidos");

                entity.Property(e => e.UserLockEndDate).HasComment("Fecha fin de bloqueo de usuario");

                entity.Property(e => e.IssuedDate).HasColumnType("date").HasComment("Fecha de expedición del documento");

                entity.Property(e => e.TyCAcceptanceDate)
                  .HasDefaultValueSql("CURRENT_TIMESTAMP")
                  .HasComment("Fecha de aceptacion TYC");

            });

            modelBuilder.Entity<UserMaasApp>(entity =>
            {
                entity.HasKey(e => e.PkUserId).HasName("PK_User");

                entity.ToTable("UserMaasApp");

                entity.HasIndex(e => e.ExpeditionPlaceId, "IX_UserMaasApp_ExpeditionPlaceId");

                entity.HasIndex(e => e.IdentificationTypeId, "IX_UserMaasApp_IdentificationTypeId");

                entity.Property(e => e.PkUserId).HasColumnName("PK_UserId");
                entity.Property(e => e.DateOtpsGenerated).HasColumnName("DateOTPsGenerated");
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.FirstLastName).HasMaxLength(50);
                entity.Property(e => e.FirstName).HasMaxLength(50);
                entity.Property(e => e.IdAdvertising).HasMaxLength(120);
                entity.Property(e => e.Identification).HasMaxLength(50);
                entity.Property(e => e.OperationId).HasMaxLength(1024);
                entity.Property(e => e.OtpsGenerated).HasColumnName("OTPsGenerated");
                entity.Property(e => e.PhoneNumber).HasMaxLength(64);
                entity.Property(e => e.Provider).HasMaxLength(20);
                entity.Property(e => e.SecondLastName).HasMaxLength(50);
                entity.Property(e => e.SecondName).HasMaxLength(50);
                entity.Property(e => e.SesionId).HasMaxLength(1024);
                entity.Property(e => e.DateExpedition).HasColumnType("date");
                entity.Property(e => e.CognitoUserId).HasColumnType("uuid");
                
            });

            modelBuilder.Entity<BankcoWalletPayment>(entity =>
            {
                entity.HasKey(e => e.IdWalletPayment).HasName("BankcoWalletPayment_pkey");

                entity.ToTable("BankcoWalletPayment", tb => tb.HasComment("Tabla de transacciones de pago"));

                entity.Property(e => e.IdWalletPayment).HasComment("Id Autogenerado");
                entity.Property(e => e.AccountNumberDestination)
                    .HasMaxLength(255)
                    .HasComment("Numero de Cuenta destino");
                entity.Property(e => e.AccountTypeDestination)
                    .HasMaxLength(255)
                    .HasComment("Tipo de cuenta destino");
                entity.Property(e => e.Amount).HasComment("Monto de la transaccion");
                entity.Property(e => e.CancelDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha de cancelacion de la transaccion");
                entity.Property(e => e.CodeHttpResponse)
                    .HasMaxLength(10)
                    .HasComment("Codigo de respuestata HTTP");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha de la transaccion");
                entity.Property(e => e.DescriptionTransaction)
                    .HasMaxLength(255)
                    .HasComment("Descripcion de la transaccion");
                entity.Property(e => e.FirmwareMobile)
                    .IsRequired()
                    .HasMaxLength(128)
                    .HasComment("Número de firmware móvil");
                entity.Property(e => e.MessageId)
                    .HasMaxLength(255)
                    .HasComment("Identificador de rastreo de la transaccion construido por Bancolombia");
                entity.Property(e => e.MessageIdVoided)
                    .HasMaxLength(255)
                    .HasComment("Identificador de rastreo de la transaccion cancelada construido por Bancolombia");
                entity.Property(e => e.RelationShipId)
                    .HasMaxLength(255)
                    .HasComment("Identificador de la billetera");
                entity.Property(e => e.ResponseMessage)
                    .HasMaxLength(8000)
                    .HasComment("Mensaje de respuesta de la solicitud");
                entity.Property(e => e.TrackingId)
                    .IsRequired()
                    .HasMaxLength(255)
                    .HasComment("Identificador de rastreo de la transaccion construido por MaasPay");
                entity.Property(e => e.TrackingIdBankco)
                    .HasMaxLength(255)
                    .HasComment("Identificador de rastreo de la transaccion construido por MaasPay para Bancolombia");
                entity.Property(e => e.TrackingIdVoided)
                    .HasMaxLength(255)
                    .HasComment("Identificador de rastreo de la transaccion cancelada construido por MaasPay");
                entity.Property(e => e.VoidedTransaction).HasComment("Estado de la transaccion");
            });


            modelBuilder.Entity<BankcoCashIn>(entity =>
            {
                entity.HasKey(e => e.IdCashIn).HasName("BankcoCashIn_pkey");

                entity.ToTable("BankcoCashIn", tb => tb.HasComment("Tabla de transacciones de CashIn"));

                entity.Property(e => e.IdCashIn).HasComment("Id Autogenerado");
                entity.Property(e => e.Amount).HasComment("Monto de la transaccion");
                entity.Property(e => e.ConfirmId)
                    .IsRequired()
                    .HasMaxLength(2048)
                    .HasComment("Codigo de confirmacion de la transaccion");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha de la transaccion");
                entity.Property(e => e.DateTimeRecord)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha de la transaccion retornado por bancolombia");
                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasComment("Correo electronico del usuario");
                entity.Property(e => e.FirmwareMobile)
                    .HasMaxLength(128)
                    .HasComment("Número de firmware móvil");
                entity.Property(e => e.FullName)
                    .HasMaxLength(248)
                    .HasComment("Nombre completo del usuario");
                entity.Property(e => e.IdentifierRecordPrepared)
                    .HasMaxLength(100)
                    .HasComment("Identificador de rastreo de la transaccion");
                entity.Property(e => e.PaymentDescription)
                    .HasMaxLength(100)
                    .HasComment("Descripcion de la transaccion");
                entity.Property(e => e.PaymentInstitutionCode)
                    .HasMaxLength(10)
                    .HasComment("Codigo de la institucion bancaria");
                entity.Property(e => e.PaymentType)
                    .HasMaxLength(24)
                    .HasComment("Tipo de pago");
                entity.Property(e => e.PaymentUser)
                    .HasMaxLength(10)
                    .HasComment("Tipo de usuario");
                entity.Property(e => e.PhoneNumber)
                    .HasMaxLength(25)
                    .HasComment("Telefono del usuario");
                entity.Property(e => e.RelationShipId)
                    .HasMaxLength(100)
                    .HasComment("Identificador de la billetera");
                entity.Property(e => e.StatusDescription)
                    .HasMaxLength(50)
                    .HasComment("Descripcion del estado de la transaccion");
                entity.Property(e => e.StatusTransaction).HasComment("Estado de la transaccion");
            });

            modelBuilder.Entity<EventCounter>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CognitoUserId)
                    .HasComment("Identificador del usuario de cognito"); ;
                entity.Property(e => e.EventName)
                    .HasMaxLength(32)
                    .HasComment("Nombre del evento");
                entity.Property(e => e.Counter)
                    .HasComment("Contador del evento");
                entity.Property(e => e.LastUpdateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Ultima fecha de actualización");

                entity.HasIndex(e => new { e.CognitoUserId, e.EventName }).IsUnique();
            });

            //OnModelCreatingPartial(modelBuilder);
        }


        //void OnModelCreatingPartial(ModelBuilder modelBuilder);

    }
}
