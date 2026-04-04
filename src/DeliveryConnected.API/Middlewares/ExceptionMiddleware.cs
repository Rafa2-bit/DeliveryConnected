using DeliveryConnected.Application.Exceptions;
using DeliveryConnected.Domain.Exceptions;
using System.Net;
using System.Text.Json;

namespace DeliveryConnected.API.Middlewares;

// ─────────────────────────────────────────────────────────────────────────────
// POR QUE MIDDLEWARE E NÃO TRY/CATCH EM CADA CONTROLLER?
//
// Sem esse middleware, cada controller precisaria do seu próprio try/catch,
// e o comportamento de erro seria inconsistente entre endpoints.
// Com ele, você tem um único ponto que:
//   1. Captura qualquer exceção não tratada
//   2. Devolve sempre o mesmo formato JSON de erro
//   3. Nunca vaza stack trace pro cliente em produção
//   4. Loga o erro corretamente
// ─────────────────────────────────────────────────────────────────────────────
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger,
        IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // Passa o controle para o próximo middleware/controller.
            // Se tudo correr bem, nada acontece aqui.
            await _next(context);
        }
        catch (Exception ex)
        {
            // Qualquer exceção não tratada cai aqui.
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        // Determina o status HTTP e a mensagem com base no tipo da exceção.
        var (statusCode, message) = exception switch
        {
            // DomainException: regra de negócio violada (ex: veículo irregular)
            // → 400 Bad Request — foi erro do cliente/dados
            DomainException => (HttpStatusCode.BadRequest, exception.Message),

            // ApplicationException: erro de validação/fluxo na camada de aplicação
            // → 422 Unprocessable Entity — dados válidos sintaticamente, mas inválidos semanticamente
            ApplicationException => (HttpStatusCode.UnprocessableEntity, exception.Message),

            // UnauthorizedAccessException: tentativa de acesso sem permissão
            // → 401 Unauthorized
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Não autorizado."),

            // KeyNotFoundException: entidade não encontrada no banco
            // → 404 Not Found
            KeyNotFoundException => (HttpStatusCode.NotFound, exception.Message),

            // Qualquer outra coisa: erro interno inesperado
            // → 500 Internal Server Error
            // A mensagem real NÃO vai pro cliente — só loga internamente
            _ => (HttpStatusCode.InternalServerError, "Ocorreu um erro interno. Tente novamente mais tarde.")
        };

        // Loga o erro com o nível adequado.
        // Erros de domínio/validação são Warning (esperados).
        // Erros inesperados são Error (precisam de atenção).
        if (statusCode == HttpStatusCode.InternalServerError)
            _logger.LogError(exception, "Erro inesperado: {Message}", exception.Message);
        else
            _logger.LogWarning("Erro tratado [{StatusCode}]: {Message}", (int)statusCode, exception.Message);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        // Monta o payload de resposta de erro.
        // Em desenvolvimento: inclui o stack trace para facilitar debug.
        // Em produção: nunca expõe detalhes internos.
        var response = new ErrorResponse(
            StatusCode: (int)statusCode,
            Message: message,
            Detail: _env.IsDevelopment() ? exception.StackTrace : null
        );

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// FORMATO PADRÃO DE ERRO
//
// Todo erro da API vai ter esse formato JSON:
// {
//   "statusCode": 400,
//   "message": "Veículo irregular",
//   "detail": null          ← só aparece em desenvolvimento
// }
//
// Usando record para manter imutabilidade e serialização limpa.
// ─────────────────────────────────────────────────────────────────────────────
public record ErrorResponse(int StatusCode, string Message, string? Detail);