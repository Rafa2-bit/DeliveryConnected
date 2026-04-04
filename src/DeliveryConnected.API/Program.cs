using DeliveryConnected.API.Middlewares;
using DeliveryConnected.Infrastructure;
using DeliveryConnected.Infrastructure.Realtime;

var builder = WebApplication.CreateBuilder(args);

// ─────────────────────────────────────────────────────────────────────────────
// SERVIÇOS DA APLICAÇÃO
// Toda a configuração de DI está centralizada em DependencyInjections.cs
// para manter o Program.cs limpo e legível.
// ─────────────────────────────────────────────────────────────────────────────
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

// ─────────────────────────────────────────────────────────────────────────────
// CONTROLLERS + JSON
// Usamos camelCase no JSON porque o frontend (React/TS) espera esse padrão.
// ─────────────────────────────────────────────────────────────────────────────
builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        // "status" ao invés de "Status" no JSON
        opts.JsonSerializerOptions.PropertyNamingPolicy =
            System.Text.Json.JsonNamingPolicy.CamelCase;

        // Serializa enums como string ("Created") ao invés de número (0)
        // muito mais legível pra debugar e pro frontend consumir
        opts.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

// ─────────────────────────────────────────────────────────────────────────────
// SIGNALR — comunicação em tempo real
// Importante: AddSignalR() deve vir antes de AddCors()
// ─────────────────────────────────────────────────────────────────────────────
builder.Services.AddSignalR(opts =>
{
    // Em produção, desabilitar. Facilita debug em desenvolvimento.
    opts.EnableDetailedErrors = builder.Environment.IsDevelopment();
});

// ─────────────────────────────────────────────────────────────────────────────
// CORS — quem pode chamar nossa API
// Em dev: qualquer origem (localhost do React rodando na porta 5173 do Vite)
// Em prod: restringir pra o domínio real da aplicação
// ─────────────────────────────────────────────────────────────────────────────
builder.Services.AddCors(opts =>
{
    opts.AddPolicy("DevPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173", "http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials(); // OBRIGATÓRIO para SignalR funcionar com CORS
    });
});

// ─────────────────────────────────────────────────────────────────────────────
// SWAGGER — documentação automática da API
// Só habilitado em desenvolvimento
// ─────────────────────────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "DeliveryConnected API", Version = "v1" });

    // Permite enviar o JWT pelo Swagger UI para testar endpoints protegidos
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization. Exemplo: Bearer {seu_token}",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ─────────────────────────────────────────────────────────────────────────────
// CONSTRUÇÃO DO PIPELINE HTTP
// ─────────────────────────────────────────────────────────────────────────────
var app = builder.Build();

// ExceptionMiddleware DEVE ser o primeiro — captura erros de todo o pipeline
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "DeliveryConnected v1"));
}

// HTTPS redirect — redireciona http → https automaticamente
app.UseHttpsRedirection();

// CORS antes de Authentication/Authorization
app.UseCors("DevPolicy");

// Ordem IMPORTANTÍSSIMA: primeiro Authentication, depois Authorization
// Se inverter, o [Authorize] nunca vai ter o usuário disponível
app.UseAuthentication();
app.UseAuthorization();

// Mapeia os controllers REST (ex: /api/orders)
app.MapControllers();

// Mapeia o Hub do SignalR em uma rota específica
// O frontend vai se conectar em: ws://localhost:PORT/hubs/delivery
app.MapHub<DeliveryHub>("/hubs/delivery");

app.Run();