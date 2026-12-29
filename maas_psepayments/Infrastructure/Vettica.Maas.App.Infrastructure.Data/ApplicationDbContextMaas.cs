using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.PsePayments.Core.Entities;

namespace Vettica.Maas.App.Infrastructure.Data
{
    public class ApplicationDbContextMaas : DbContext
    {
        public ApplicationDbContextMaas() { }
        public ApplicationDbContextMaas(DbContextOptions<ApplicationDbContextMaas> options) : base(options) { }

        public virtual DbSet<Queue> Queues { get; set; } = null!;

        public virtual DbSet<Payment> Payments { get; set; } = null!;
        public virtual DbSet<Purchase> Purchases { get; set; } = null!;
        public virtual DbSet<UserMaasApp> UserMaasApp { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserMaasApp>(entity =>
            {
                entity.HasKey(e => e.PK_UserId).HasName("PK_User");
                entity.Property(e => e.CognitoUserId).HasColumnType("uuid");
            });

            modelBuilder.Entity<Queue>(entity =>
            {
                entity.ToTable("queue", "cola");
                entity.HasKey(e => e.Id);
            });

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.ToTable("Payment", "public");
                entity.HasKey(e => e.Id);
            });
        }
    }
}
