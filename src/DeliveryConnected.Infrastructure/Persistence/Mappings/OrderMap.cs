using DeliveryConnected.Domain.Entities;
using DeliveryConnected.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeliveryConnected.Infrastructure.Persistence.Mappings;

public class OrderMap : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).ValueGeneratedNever();
        builder.Property(o => o.StoreId).IsRequired();

        builder.Property(o => o.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(o => o.CreatedAt).IsRequired();

        // ─────────────────────────────────────────────────────────────────────
        // OWNED TYPES — mapeamento de Value Objects
        //
        // OwnsOne diz ao EF Core: "esse objeto não tem tabela própria,
        // suas propriedades viram colunas dentro da tabela 'orders'".
        //
        // Resultado na tabela orders:
        //   pickup_street | pickup_number | pickup_city | ...
        //   delivery_street | delivery_number | delivery_city | ...
        //   delivery_fee_amount
        // ─────────────────────────────────────────────────────────────────────
        builder.OwnsOne(o => o.PickupAddress, pickup =>
        {
            pickup.Property(a => a.Street).HasColumnName("pickup_street").HasMaxLength(200).IsRequired();
            pickup.Property(a => a.Number).HasColumnName("pickup_number").HasMaxLength(20).IsRequired();
            pickup.Property(a => a.Complement).HasColumnName("pickup_complement").HasMaxLength(100);
            pickup.Property(a => a.Neighborhood).HasColumnName("pickup_neighborhood").HasMaxLength(100).IsRequired();
            pickup.Property(a => a.City).HasColumnName("pickup_city").HasMaxLength(100).IsRequired();
            pickup.Property(a => a.State).HasColumnName("pickup_state").HasMaxLength(2).IsRequired();
            pickup.Property(a => a.ZipCode).HasColumnName("pickup_zip_code").HasMaxLength(8).IsRequired();
        });

        builder.OwnsOne(o => o.DeliveryAddress, delivery =>
        {
            delivery.Property(a => a.Street).HasColumnName("delivery_street").HasMaxLength(200).IsRequired();
            delivery.Property(a => a.Number).HasColumnName("delivery_number").HasMaxLength(20).IsRequired();
            delivery.Property(a => a.Complement).HasColumnName("delivery_complement").HasMaxLength(100);
            delivery.Property(a => a.Neighborhood).HasColumnName("delivery_neighborhood").HasMaxLength(100).IsRequired();
            delivery.Property(a => a.City).HasColumnName("delivery_city").HasMaxLength(100).IsRequired();
            delivery.Property(a => a.State).HasColumnName("delivery_state").HasMaxLength(2).IsRequired();
            delivery.Property(a => a.ZipCode).HasColumnName("delivery_zip_code").HasMaxLength(8).IsRequired();
        });

        builder.OwnsOne(o => o.DeliveryFee, fee =>
        {
            fee.Property(m => m.Amount)
                .HasColumnName("delivery_fee_amount")
                .HasColumnType("numeric(10,2)")  // precisão monetária no PostgreSQL
                .IsRequired();
        });

        // Índices para queries mais comuns
        builder.HasIndex(o => new { o.StoreId, o.Status })
            .HasDatabaseName("ix_orders_store_id_status");

        builder.HasIndex(o => o.CreatedAt)
            .HasDatabaseName("ix_orders_created_at");
    }
}