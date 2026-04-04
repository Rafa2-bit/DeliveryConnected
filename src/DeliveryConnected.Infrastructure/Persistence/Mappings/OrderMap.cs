using DeliveryConnected.Domain.Entities;
using DeliveryConnected.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeliveryConnected.Infrastructure.Persistence.Mappings;

// ─────────────────────────────────────────────────────────────────────────────
// FLUENT API vs DATA ANNOTATIONS
//
// Você poderia configurar o mapeamento com atributos direto na entidade:
//   [Required]
//   [MaxLength(100)]
//   public string Name { get; set; }
//
// Mas isso viola o princípio da separação de responsabilidades:
// a entidade de domínio passa a conhecer detalhes do banco de dados.
//
// Fluent API mantém o domínio limpo e toda a configuração do banco
// aqui na camada de Infrastructure — onde deve estar.
// ─────────────────────────────────────────────────────────────────────────────
public class OrderMap : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");

        // Chave primária
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Id)
            .ValueGeneratedNever(); // O ID é gerado no domínio (Guid.NewGuid()), não pelo banco

        // StoreId: obrigatório, é FK para a tabela de usuários (Store)
        builder.Property(o => o.StoreId)
            .IsRequired();

        // Status: persiste como string ("Created", "Ready") ao invés de int (0, 1)
        // Muito mais legível diretamente no banco e em logs
        builder.Property(o => o.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(o => o.CreatedAt)
            .IsRequired();

        // ─────────────────────────────────────────────────────────────────────
        // ÍNDICE em StoreId + Status
        //
        // A query mais comum será: "todos os pedidos prontos dessa loja"
        // WHERE store_id = X AND status = 'Ready'
        //
        // Sem índice: o banco varre a tabela inteira (full table scan).
        // Com índice: o banco vai direto nos registros relevantes.
        // ─────────────────────────────────────────────────────────────────────
        builder.HasIndex(o => new { o.StoreId, o.Status })
            .HasDatabaseName("ix_orders_store_id_status");

        builder.HasIndex(o => o.CreatedAt)
            .HasDatabaseName("ix_orders_created_at");
    }
}