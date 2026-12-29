using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vettica.Maas.App.RoutePlanner.DataRelationalModel.ModelContext;


namespace Vettica.Maas.App.RoutePlanner.DataRelationalModel.ContextDb
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options) { }

        public virtual DbSet<RPClient> RPClient { get; set; }
        public virtual DbSet<RPCustomerFavoritePlace> RPCustomerFavoritePlace { get; set; }
        public virtual DbSet<RPCustomerTrip> RPCustomerTrip { get; set; }

     
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RPClient>(entity =>
            {
                entity.HasKey(e => e.RPClientId).HasName("RPClient_pkey");

                entity.ToTable("RPClient", tb => tb.HasComment("Tabla maestro de identificación de clientes"));

                entity.HasIndex(e => e.ClientId, "RPClient_ClientId_key").IsUnique();

                entity.Property(e => e.RPClientId)
                    .HasComment("Ientificador autogenerado")
                    .HasColumnName("RPClientId");
                entity.Property(e => e.ClientId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Identificador único del cliente");
                entity.Property(e => e.ClientSecret)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Contraseña secreta del cliente");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha de creación del registro");
                entity.Property(e => e.Enabled)
                    .IsRequired()
                    .HasDefaultValueSql("true")
                    .HasComment("Estado de activación del cliente");
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Nombre del cliente");
            });

            modelBuilder.Entity<RPCustomerFavoritePlace>(entity =>
            {
                entity.HasKey(e => e.RPCustomerFavoritePlaceId).HasName("RPCustomerFavoritePlace_pkey");

                entity.ToTable("RPCustomerFavoritePlace", tb => tb.HasComment("Esta tabla almacena información sobre: Lugares favoritos de usuario."));

                entity.Property(e => e.RPCustomerFavoritePlaceId)
                    .HasComment("Identificador autogenerado para cada registro.")
                    .HasColumnName("RPCustomerFavoritePlaceId");
                entity.Property(e => e.CognitoUserId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Identificador del usuario.");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha de creacion del registro.");
                entity.Property(e => e.Latitude).HasComment("Latitud del lugar.");
                entity.Property(e => e.Longitude).HasComment("Longitud del lugar.");
                entity.Property(e => e.PlaceAddress)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasComment("Direccion del favorito.");
                entity.Property(e => e.PlaceName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Nombre del favorito.");
                entity.Property(e => e.RPClientId)
                    .HasComment("Identificador de tercero que consume el servicio.")
                    .HasColumnName("RPClientId");
                entity.Property(e => e.PlaceImagePath)
                    .HasMaxLength(250)
                    .HasComment("Ruta del imagen dentro del S3.");

                entity.HasOne(d => d.RPClient).WithMany(p => p.RPCustomerFavoritePlaces)
                    .HasForeignKey(d => d.RPClientId)
                    .HasConstraintName("fk_rpclient");
            });

            modelBuilder.Entity<RPCustomerTrip>(entity =>
            {
                entity.HasKey(e => e.RPCustomerTripId).HasName("RPCustomerTrip_pkey");

                entity.ToTable("RPCustomerTrip", tb => tb.HasComment("Esta tabla almacena información sobre: Viajes del usuario."));

                entity.Property(e => e.RPCustomerTripId)
                    .HasComment("Identificador autogenerado para cada registro.")
                    .HasColumnName("RPCustomerTripId");
                entity.Property(e => e.CognitoUserId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Identificador del usuario.");
                entity.Property(e => e.CreateDate)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP")
                    .HasComment("Fecha de creacion del registro.");
                entity.Property(e => e.Latitude).HasComment("Latitud del viaje.");
                entity.Property(e => e.Longitude).HasComment("Longitud del lugar.");
                entity.Property(e => e.RPClientId)
                    .HasComment("Identificador de tercero que consume el servicio.")
                    .HasColumnName("RPClientId");
                entity.Property(e => e.TripAddress)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasComment("Direccion del viaje.");
                entity.Property(e => e.TripName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Nombre del favorito.");

                entity.HasOne(d => d.RPClient).WithMany(p => p.RPCustomerTrips)
                    .HasForeignKey(d => d.RPClientId)
                    .HasConstraintName("fk_rpclient");
            });

        }
    }
}
