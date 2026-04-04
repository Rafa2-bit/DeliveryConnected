namespace DeliveryConnected.Domain.Exceptions;

// ─────────────────────────────────────────────────────────────────────────────
// DomainException representa uma violação de regra de negócio.
//
// A distinção é importante:
//   DomainException  → o usuário/cliente fez algo errado (400 Bad Request)
//   Exception comum  → o sistema falhou de forma inesperada (500 Internal Error)
//
// Exemplos de DomainException:
//   - Courier.GoOnline() com veículo com licença vencida
//   - ShiftSwap solicitado para data no passado
//   - Tentar aceitar uma entrega já aceita por outro motoboy
//
// O ExceptionMiddleware captura DomainException e devolve 400 automaticamente,
// sem precisar de try/catch nos controllers.
// ─────────────────────────────────────────────────────────────────────────────
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }

    public DomainException(string message, Exception innerException)
        : base(message, innerException) { }
}