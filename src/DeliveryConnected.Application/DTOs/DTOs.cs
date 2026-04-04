namespace DeliveryConnected.Application.DTOs;

// ─────────────────────────────────────────────────────────────────────────────
// DTOs DE AUTENTICAÇÃO
//
// DTO (Data Transfer Object) é o contrato entre o cliente e a API.
// Nunca exponha a entidade de domínio diretamente no controller —
// isso vaza detalhes internos e dificulta evoluir o domínio sem
// quebrar a API.
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>Corpo do request de login (POST /api/auth/login).</summary>
public record LoginRequest(string Email, string Password);

/// <summary>
/// Resposta do login bem-sucedido.
/// O frontend armazena o Token e envia em todas as requisições:
///   Authorization: Bearer {Token}
/// </summary>
public record LoginResponse(string Token, string Role, string Name, Guid UserId);

// ─────────────────────────────────────────────────────────────────────────────
// DTOs DE REGISTRO
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>Registro de motoboy (POST /api/auth/register/courier).</summary>
public record RegisterCourierRequest(
    string Name,
    string Email,
    string Password,
    string VehiclePlate,
    DateTime LicenseExpiry
);

/// <summary>Registro de loja (POST /api/auth/register/store).</summary>
public record RegisterStoreRequest(
    string Name,
    string Email,
    string Password,
    string Cnpj
);

// ─────────────────────────────────────────────────────────────────────────────
// DTOs DE PEDIDO
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Corpo do request de criação de pedido (POST /api/orders).
/// StoreId vem do token JWT — não precisa o cliente enviar.
/// Aqui guardamos o endereço de coleta e entrega.
/// </summary>
public record CreateOrderRequest(
    // Endereço de coleta (onde o motoboy pega o pedido)
    string PickupStreet,
    string PickupNumber,
    string PickupComplement,
    string PickupNeighborhood,
    string PickupCity,
    string PickupState,
    string PickupZipCode,

    // Endereço de entrega (destino final)
    string DeliveryStreet,
    string DeliveryNumber,
    string DeliveryComplement,
    string DeliveryNeighborhood,
    string DeliveryCity,
    string DeliveryState,
    string DeliveryZipCode,

    // Valor da entrega que o motoboy vai receber
    decimal DeliveryFee
);

/// <summary>
/// Resposta com os dados do pedido criado.
/// Retornado no POST /api/orders e GET /api/orders/{id}.
/// </summary>
public record OrderDto(
    Guid Id,
    Guid StoreId,
    string Status,
    string PickupAddress,
    string DeliveryAddress,
    decimal DeliveryFee,
    DateTime CreatedAt
);