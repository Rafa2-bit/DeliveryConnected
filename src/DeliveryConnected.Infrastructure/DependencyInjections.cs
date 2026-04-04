using DeliveryConnected.Application.UseCases.CreateOrder;
using DeliveryConnected.Domain.Interfaces;
using DeliveryConnected.Infrastructure.Authentication;
using DeliveryConnected.Infrastructure.Persistence;
using DeliveryConnected.Infrastructure.Persistence.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace DeliveryConnected.Infrastructure;

// ─────────────────────────────────────────────────────────────────────────────
// EXTENSION METHODS para organizar o registro de serviços por camada.
//
// Por que extension methods?
// Porque manter tudo no Program.cs ficaria enorme e difícil de manter.
// Dividimos em AddInfrastructure() e AddApplication() — cada um cuida
// dos seus próprios serviços.
// ─────────────────────────────────────────────────────────────────────────────
public static class DependencyInjections
{
    /// <summary>
    /// Registra serviços da camada de Infrastructure:
    /// banco de dados, cache (Redis), autenticação JWT e repositórios.
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ─────────────────────────────────────────────────────────────────────
        // BANCO DE DADOS — PostgreSQL com Entity Framework Core
        // ─────────────────────────────────────────────────────────────────────
        services.AddDbContext<AppDbContext>(opts =>
        {
            opts.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                npgsql =>
                {
                    // Retry automático em caso de falha de conexão transitória.
                    // Muito útil em Docker, onde o banco pode demorar subir.
                    npgsql.EnableRetryOnFailure(maxRetryCount: 5);

                    // Nome do assembly onde estarão as migrations.
                    npgsql.MigrationsAssembly("DeliveryConnected.Infrastructure");
                });

            // Em desenvolvimento, loga as queries SQL geradas pelo EF.
            // Ajuda muito a entender o que está sendo executado no banco.
            if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
                opts.EnableSensitiveDataLogging().LogTo(Console.WriteLine);
        });

        // ─────────────────────────────────────────────────────────────────────
        // REDIS — cache e gerenciamento de sessões
        //
        // StackExchangeRedis integra com IDistributedCache do .NET,
        // então você pode usar a mesma interface para memória ou Redis.
        // ─────────────────────────────────────────────────────────────────────
        services.AddStackExchangeRedisCache(opts =>
        {
            opts.Configuration = configuration.GetConnectionString("Redis");
            opts.InstanceName = "DeliveryConnected:"; // Prefixo para não colidir com outras apps
        });

        // ─────────────────────────────────────────────────────────────────────
        // AUTENTICAÇÃO JWT
        //
        // JWT (JSON Web Token) funciona assim:
        // 1. Usuário faz login → API gera um token assinado com a SecretKey
        // 2. Nas próximas requisições, o cliente envia o token no header
        // 3. A API valida a assinatura sem precisar consultar o banco
        //
        // É stateless — não precisa de sessão no servidor.
        // ─────────────────────────────────────────────────────────────────────
        var jwtKey = configuration["Jwt:SecretKey"]
            ?? throw new InvalidOperationException("JWT SecretKey não configurada. Verifique o appsettings.json.");

        services
            .AddAuthentication(opts =>
            {
                opts.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                opts.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(opts =>
            {
                opts.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                    // Sem tolerância de clock — o token expira no segundo exato
                    ClockSkew = TimeSpan.Zero
                };

                // CRUCIAL para o SignalR: o token JWT vem na query string
                // quando o cliente faz a conexão WebSocket, não no header.
                // Esse handler captura e coloca no contexto de autenticação.
                opts.Events = new JwtBearerEvents
                {
                    OnMessageReceived = ctx =>
                    {
                        var token = ctx.Request.Query["access_token"];
                        var path = ctx.HttpContext.Request.Path;

                        if (!string.IsNullOrEmpty(token) && path.StartsWithSegments("/hubs"))
                            ctx.Token = token;

                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorization();

        // ─────────────────────────────────────────────────────────────────────
        // SERVIÇOS DE INFRAESTRUTURA
        // ─────────────────────────────────────────────────────────────────────

        // JwtService é Scoped: uma instância por requisição HTTP.
        // Não usar Singleton porque pode ter configurações por request no futuro.
        services.AddScoped<JwtService>();

        // ─────────────────────────────────────────────────────────────────────
        // REPOSITÓRIOS
        //
        // Por que Scoped?
        // O DbContext é Scoped (padrão do EF Core), então os repositórios
        // também devem ser Scoped para receber o mesmo DbContext por requisição.
        // Se fossem Singleton, haveria conflito de contextos entre threads.
        // ─────────────────────────────────────────────────────────────────────
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<ICourierRepository, CourierRepository>();
        services.AddScoped<IDeliveryRepository, DeliveryRepository>();
        services.AddScoped<IShiftSwapRepository, ShiftSwapRepository>();

        // UnitOfWork coordena o CommitAsync() — salva tudo de uma vez no banco.
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }

    /// <summary>
    /// Registra serviços da camada de Application:
    /// casos de uso, handlers de eventos, validators.
    /// </summary>
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        // ─────────────────────────────────────────────────────────────────────
        // CASOS DE USO (Use Cases)
        //
        // Cada UseCase é Scoped — vive por uma requisição HTTP.
        // ─────────────────────────────────────────────────────────────────────
        services.AddScoped<CreateOrderUseCase>();

        // TODO: adicionar os próximos casos de uso aqui conforme implementarmos:
        // services.AddScoped<AcceptDeliveryUseCase>();
        // services.AddScoped<UpdateDeliveryStatusUseCase>();
        // services.AddScoped<ToggleCourierAvailabilityUseCase>();
        // services.AddScoped<RegisterCourierUseCase>();
        // services.AddScoped<RegisterStoreUseCase>();

        // ─────────────────────────────────────────────────────────────────────
        // EVENT HANDLERS — reagem a eventos de domínio
        //
        // Por exemplo: quando um pedido fica pronto (OrderReadyEvent),
        // o OrderReadyEventHandler notifica os motoboys via SignalR.
        // ─────────────────────────────────────────────────────────────────────
        services.AddScoped<OrderReadyEventHandler>();

        return services;
    }
}