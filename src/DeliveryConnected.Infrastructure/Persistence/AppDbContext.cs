using DeliveryConnected.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace DeliveryConnected.Infrastructure.Persistence;

// ─────────────────────────────────────────────────────────────────────────────
// AppDbContext É A PORTA DE ENTRADA PARA O BANCO DE DADOS.
//
// Responsabilidades:
//   - Declarar quais entidades têm tabela no banco (DbSet)
//   - Configurar os mapeamentos (via Fluent API nas classes *Map)
//   - Aplicar comportamentos globais (ex: timestamps automáticos)
// ─────────────────────────────────────────────────────────────────────────────
public class AppDbContext : DbContext
{
    // Cada DbSet<T> corresponde a uma tabela no banco.
    // O nome da propriedade vira o nome da tabela (configurável via Fluent API).
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Courier> Couriers => Set<Courier>();
    public DbSet<Store> Stores => Set<Store>();
    public DbSet<Delivery> Deliveries => Set<Delivery>();
    public DbSet<ShiftSwap> ShiftSwaps => Set<ShiftSwap>();

    // NOTA: User é abstrato — não tem tabela própria.
    // Courier e Store herdam de User e usam a estratégia TPH
    // (Table Per Hierarchy): uma tabela só com coluna discriminadora.
    // Configuramos isso no OnModelCreating abaixo.

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ─────────────────────────────────────────────────────────────────────
        // APLICA TODOS OS MAPEAMENTOS DE UMA VEZ
        //
        // Ao invés de chamar modelBuilder.ApplyConfiguration(new OrderMap())
        // para cada entidade, esse método varre o assembly atual e aplica
        // automaticamente qualquer classe que implemente IEntityTypeConfiguration<T>.
        //
        // Isso significa que quando você criar novos Maps, eles são
        // aplicados automaticamente sem precisar registrar aqui.
        // ─────────────────────────────────────────────────────────────────────
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // ─────────────────────────────────────────────────────────────────────
        // HERANÇA TPH (Table Per Hierarchy) para User
        //
        // Courier e Store compartilham a tabela "Users".
        // O EF adiciona uma coluna "Discriminator" para diferenciar.
        //
        // Tabela resultante:
        // | Id | Name | Email | Role | IsActive | Discriminator | VehiclePlate | ...
        // |    |      |       |      |          | "Courier"     | "ABC-1234"   | ...
        // |    |      |       |      |          | "Store"       | null         | ...
        // ─────────────────────────────────────────────────────────────────────
        modelBuilder.Entity<User>()
            .HasDiscriminator<string>("Discriminator")
            .HasValue<Courier>("Courier")
            .HasValue<Store>("Store");

        // ─────────────────────────────────────────────────────────────────────
        // NOMES DE TABELAS EM SNAKE_CASE (padrão PostgreSQL)
        //
        // No PostgreSQL, a convenção é snake_case para tabelas e colunas.
        // Sem isso, o EF gera "Orders", "Couriers", etc. com maiúscula,
        // o que funciona mas quebra a convenção do banco.
        // ─────────────────────────────────────────────────────────────────────
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            // Tabela: "Orders" → "orders"
            entity.SetTableName(ToSnakeCase(entity.GetTableName()!));

            // Colunas: "StoreId" → "store_id", "CreatedAt" → "created_at"
            foreach (var prop in entity.GetProperties())
                prop.SetColumnName(ToSnakeCase(prop.GetColumnName()));

            // Chaves estrangeiras: "OrderId" → "order_id"
            foreach (var key in entity.GetForeignKeys())
                key.SetConstraintName(ToSnakeCase(key.GetConstraintName()!));
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    // CONVERSÃO PARA SNAKE_CASE
    // "CreatedAt" → "created_at"
    // "StoreId"   → "store_id"
    // ─────────────────────────────────────────────────────────────────────────
    private static string ToSnakeCase(string name)
    {
        return string.Concat(
            name.Select((ch, i) =>
                i > 0 && char.IsUpper(ch)
                    ? "_" + char.ToLower(ch)
                    : char.ToLower(ch).ToString()
            )
        );
    }
}