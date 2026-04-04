namespace DeliveryConnected.Application.Exceptions;

// ─────────────────────────────────────────────────────────────────────────────
// ApplicationException representa erros de validação e fluxo
// que acontecem ANTES de chegar no domínio.
//
// Exemplos:
//   - Dados do request inválidos (email mal formatado, campo vazio)
//   - Entidade não encontrada (pedido inexistente, usuário não cadastrado)
//   - Conflito de estado (já existe conta com esse email)
//
// O ExceptionMiddleware captura e devolve 422 Unprocessable Entity.
// ─────────────────────────────────────────────────────────────────────────────
public class ApplicationException : Exception
{
    public ApplicationException(string message) : base(message) { }

    public ApplicationException(string message, Exception innerException)
        : base(message, innerException) { }
}