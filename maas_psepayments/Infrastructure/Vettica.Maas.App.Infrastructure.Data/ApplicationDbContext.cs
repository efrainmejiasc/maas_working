using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PsePayments.Core.Entities;

namespace Vettica.Maas.App.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() { }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public virtual DbSet<Purchase> Purchases { get; set; }
        public virtual DbSet<Client> Clients { get; set; }
        public virtual DbSet<IdentificationType> IdentificationTypes { get; set; }
        public virtual DbSet<PaymentStatus> PaymentStatuses { get; set; }
        public virtual DbSet<Payment> Payments { get; set; }
        public virtual DbSet<Queue> Queues { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Purchase>(entity =>
            {
                // Tabla y esquema
                entity.ToTable("Purchase", "public");

                // Clave primaria
                entity.HasKey(e => e.Id)
                      .HasName("purchase_pk");

                // Columnas
                entity.Property(e => e.Id)
                      .HasColumnName("Id");

                entity.Property(e => e.CardNumber)
                      .HasColumnName("CardNumber")
                      .HasMaxLength(16)
                      .IsRequired();

                entity.Property(e => e.UserId)
                      .HasColumnName("UserId");

                entity.Property(e => e.CognitoUserId)
                      .HasColumnName("CognitoUserId");

                entity.Property(e => e.Names)
                      .HasColumnName("Names")
                      .HasMaxLength(50)
                      .IsRequired();

                entity.Property(e => e.LastNames)
                      .HasColumnName("LastNames")
                      .HasMaxLength(50)
                      .IsRequired();

                entity.Property(e => e.IdentificationTypeId)
                      .HasColumnName("IdentificationTypeId");

                entity.Property(e => e.Phone)
                      .HasColumnName("Phone")
                      .HasMaxLength(10)
                      .IsRequired();

                entity.Property(e => e.Email)
                      .HasColumnName("Email")
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(e => e.Address)
                      .HasColumnName("Address")
                      .HasMaxLength(150)
                      .IsRequired();

                entity.Property(e => e.RechargeAmount)
                      .HasColumnName("RechargeAmount")
                      .IsRequired();

                entity.Property(e => e.ExternalOrder)
                      .HasColumnName("ExternalOrder")
                      .HasMaxLength(50)
                      .IsRequired();

                entity.HasIndex(e => e.ExternalOrder)
                      .IsUnique()
                      .HasDatabaseName("purchase_unique");

                entity.Property(e => e.IvaAmount)
                      .HasColumnName("IvaAmount")
                      .IsRequired();

                entity.Property(e => e.CostAmount)
                      .HasColumnName("CostAmount")
                      .IsRequired();

                entity.Property(e => e.CustomerIp)
                      .HasColumnName("CustomerIp")
                      .HasMaxLength(15)
                      .IsRequired();

                entity.Property(e => e.IdentificationNumber)
                      .HasColumnName("IdentificationNumber")
                      .HasMaxLength(20)
                      .IsRequired();

                entity.Property(e => e.RechargeId)
                      .HasColumnName("RechargeId");

                entity.HasIndex(e => e.RechargeId)
                      .IsUnique()
                      .HasDatabaseName("purchase_unique_recharge_id");

                entity.Property(e => e.ClientId)
                      .HasColumnName("ClientId")
                      .IsRequired();

                entity.Property(e => e.CreateDate)
                      .HasColumnName("CreateDate")
                      .HasColumnType("timestamp with time zone")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                //🔗 Relaciones
                entity.HasOne(d => d.Client)
                      .WithMany(p => p.Purchases)
                      .HasForeignKey(d => d.ClientId)
                      .HasConstraintName("purchase_client_fk");

                entity.HasOne(d => d.IdentificationType)
                      .WithMany(p => p.Purchases)
                      .HasForeignKey(d => d.IdentificationTypeId)
                      .OnDelete(DeleteBehavior.SetNull)
                      .HasConstraintName("purchase_identification_type_fk");
            });

            modelBuilder.Entity<Client>(entity =>
            {
                // Tabla y esquema
                entity.ToTable("Clients", "public");

                // PK
                entity.HasKey(e => e.Id)
                      .HasName("clients_pk");

                // Columnas
                entity.Property(e => e.Id)
                      .HasColumnName("Id");

                entity.Property(e => e.Name)
                      .HasColumnName("Name")
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(e => e.IsActive)
                      .HasColumnName("IsActive")
                      .HasDefaultValue(false)
                      .IsRequired();

                entity.Property(e => e.DisplayName)
                      .HasColumnName("DisplayName")
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(e => e.FormId)
                      .HasColumnName("FormId")
                      .IsRequired();

                entity.Property(e => e.CreateDate)
                      .HasColumnName("CreateDate")
                      .HasColumnType("timestamp")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.Host)
                      .HasColumnName("Host")
                      .IsRequired();

                entity.Property(e => e.BucketName)
                      .HasColumnName("BucketName");
            });

            modelBuilder.Entity<IdentificationType>(entity =>
            {
                // Tabla y esquema
                entity.ToTable("Identification_type", "public");

                // PK
                entity.HasKey(e => e.Id)
                      .HasName("identification_type_pk");

                // Columnas
                entity.Property(e => e.Id)
                      .HasColumnName("Id");

                entity.Property(e => e.Name)
                      .HasColumnName("Name")
                      .HasMaxLength(30)
                      .IsRequired();
            });

            modelBuilder.Entity<PaymentStatus>(entity =>
            {
                // Tabla y esquema
                entity.ToTable("Payment_status", "public");

                // PK
                entity.HasKey(e => e.Id)
                      .HasName("payment_status_pk");

                // Columnas
                entity.Property(e => e.Id)
                      .HasColumnName("Id");

                entity.Property(e => e.PwStatusCode)
                      .HasColumnName("PwStatusCode")
                      .IsRequired();

                entity.Property(e => e.CreateDate)
                      .HasColumnName("CreateDate")
                      .HasDefaultValueSql("now()");

                entity.Property(e => e.Name)
                      .HasColumnName("Name")
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(e => e.DisplayName)
                      .HasColumnName("DisplayName")
                      .HasMaxLength(100)
                      .IsRequired();
            });

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.ToTable("Payment", "public");

                // PK
                entity.HasKey(e => e.Id)
                      .HasName("payment_pk");

                // Columnas
                entity.Property(e => e.Id).HasColumnName("Id");

                entity.Property(e => e.PaymentStatusId)
                      .HasColumnName("PaymentStatusId");

                entity.Property(e => e.TotalAmount)
                      .HasColumnName("TotalAmount");

                entity.Property(e => e.BankName)
                      .HasColumnName("BankName")
                      .HasMaxLength(100);

                entity.Property(e => e.BankCode)
                      .HasColumnName("BankCode")
                      .HasMaxLength(10);

                entity.Property(e => e.TerminalId)
                      .HasColumnName("TerminalId");

                entity.Property(e => e.FormId)
                      .HasColumnName("FormId");

                entity.Property(e => e.CreateDate)
                      .HasColumnName("CreateDate")
                      .HasDefaultValueSql("now()");

                entity.Property(e => e.CustomerIp)
                      .HasColumnName("CustomerIp")
                      .HasMaxLength(15)
                      .IsRequired();

                entity.Property(e => e.ClientId)
                      .HasColumnName("ClientId");

                entity.Property(e => e.UserId)
                      .HasColumnName("UserId");

                entity.Property(e => e.CognitoUserId)
                      .HasColumnName("CognitoUserId");

                entity.Property(e => e.PersonType)
                      .HasColumnName("PersonType")
                      .HasMaxLength(10)
                      .IsRequired();

                entity.Property(e => e.IdentificationTypeId)
                      .HasColumnName("IdentificationTypeId");

                entity.Property(e => e.ExternalOrder)
                      .HasColumnName("ExternalOrder")
                      .IsRequired();

                entity.Property(e => e.TransactionId)
                      .HasColumnName("TransactionId");

                entity.Property(e => e.PurchaseId)
                      .HasColumnName("PurchaseId");

                entity.Property(e => e.UpdateDate)
                      .HasColumnName("UpdateDate")
                      .HasDefaultValueSql("now()");

                entity.Property(e => e.ProcessDate)
                      .HasColumnName("ProcessDate");

                entity.Property(e => e.CusCode)
                      .HasColumnName("CusCode");

                // Índices y restricciones únicas
                entity.HasIndex(e => e.ExternalOrder)
                      .IsUnique()
                      .HasDatabaseName("payment_unique");

                entity.HasIndex(e => e.PurchaseId)
                      .IsUnique()
                      .HasDatabaseName("payment_unique_purchase_id");

                entity.HasIndex(e => e.TransactionId)
                      .IsUnique()
                      .HasDatabaseName("payment_unique_transaction_id");

                // Relaciones
                entity.HasOne(d => d.Client)
                      .WithMany(p => p.Payments)
                      .HasForeignKey(d => d.ClientId)
                      .HasConstraintName("purchase_client_fk");

                entity.HasOne(d => d.PaymentStatus)
                      .WithMany(p => p.Payments)
                      .HasForeignKey(d => d.PaymentStatusId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("payment_payment_status_fk");

                entity.HasOne(d => d.IdentificationType)
                      .WithMany(p => p.Payments)
                      .HasForeignKey(d => d.IdentificationTypeId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("payment_identification_type_fk");
            });

            //modelBuilder.Entity<UserMaasApp>(entity =>
            //{
            //    entity.HasKey(e => e.PK_UserId)
            //        .HasName("PK_User");

            //    entity.Property(e => e.CognitoUserId).HasColumnType("uuid");
            //});

            modelBuilder.Entity<Queue>(entity =>
            {
                // Tabla y esquema
                entity.ToTable("queue", "cola");

                // Clave primaria
                entity.HasKey(e => e.Id)
                      .HasName("queue_pk");

                // Columnas
                entity.Property(e => e.Id)
                      .HasColumnName("id");

                entity.Property(e => e.ExternalOrder)
                      .HasColumnName("externalorder")
                      .IsRequired();

                entity.Property(e => e.IdStatus)
                      .HasColumnName("idstatus")
                      .IsRequired();

                entity.Property(e => e.SystemDate)
                      .HasColumnName("systemdate")
                      .HasColumnType("timestamp")
                      .IsRequired();

                entity.Property(e => e.BankProcessDate)
                      .HasColumnName("bankprocessdate")
                      .HasColumnType("timestamp");

                entity.Property(e => e.PayloadJson)
                      .HasColumnName("payloadjson")
                      .HasColumnType("text");
            });


        }


    }
}
