using DeliveryConnected.Application.DTOs;

namespace DeliveryConnected.Application.Validators;

// ─────────────────────────────────────────────────────────────────────────────
// POR QUE VALIDAR AQUI E NÃO NO CONTROLLER?
//
// Lembra da pirâmide de camadas? O controller só deve:
//   1. Receber o request HTTP
//   2. Chamar o UseCase
//   3. Devolver o response HTTP
//
// Regras como "taxa mínima de R$ 1,00" são responsabilidade da
// camada de Application. O controller não deveria saber disso.
//
// ALTERNATIVA PROFISSIONAL: FluentValidation (NuGet)
// Para um projeto crescendo, vale a pena adotar. Mas para começar,
// validação manual é mais simples e fácil de entender.
// ─────────────────────────────────────────────────────────────────────────────
public static class CreateOrderValidator
{
    /// <summary>
    /// Valida o request e retorna uma lista de erros encontrados.
    /// Lista vazia = request válido.
    /// </summary>
    public static IReadOnlyList<string> Validate(CreateOrderRequest request)
    {
        var errors = new List<string>();

        // ── Endereço de coleta ──────────────────────────────────────────────
        if (string.IsNullOrWhiteSpace(request.PickupStreet))
            errors.Add("Rua de coleta é obrigatória.");

        if (string.IsNullOrWhiteSpace(request.PickupNumber))
            errors.Add("Número de coleta é obrigatório.");

        if (string.IsNullOrWhiteSpace(request.PickupCity))
            errors.Add("Cidade de coleta é obrigatória.");

        if (string.IsNullOrWhiteSpace(request.PickupState) || request.PickupState.Length != 2)
            errors.Add("Estado de coleta deve ter 2 caracteres (ex: SP).");

        ValidateZipCode(request.PickupZipCode, "coleta", errors);

        // ── Endereço de entrega ─────────────────────────────────────────────
        if (string.IsNullOrWhiteSpace(request.DeliveryStreet))
            errors.Add("Rua de entrega é obrigatória.");

        if (string.IsNullOrWhiteSpace(request.DeliveryNumber))
            errors.Add("Número de entrega é obrigatório.");

        if (string.IsNullOrWhiteSpace(request.DeliveryCity))
            errors.Add("Cidade de entrega é obrigatória.");

        if (string.IsNullOrWhiteSpace(request.DeliveryState) || request.DeliveryState.Length != 2)
            errors.Add("Estado de entrega deve ter 2 caracteres (ex: SP).");

        ValidateZipCode(request.DeliveryZipCode, "entrega", errors);

        // ── Taxa de entrega ─────────────────────────────────────────────────
        if (request.DeliveryFee < 1.00m)
            errors.Add("Taxa de entrega deve ser de no mínimo R$ 1,00.");

        if (request.DeliveryFee > 9999.99m)
            errors.Add("Taxa de entrega excede o valor máximo permitido.");

        return errors;
    }

    private static void ValidateZipCode(string zipCode, string context, List<string> errors)
    {
        var clean = zipCode?.Replace("-", "").Replace(" ", "") ?? "";
        if (clean.Length != 8 || !clean.All(char.IsDigit))
            errors.Add($"CEP de {context} inválido. Use o formato 00000-000.");
    }
}