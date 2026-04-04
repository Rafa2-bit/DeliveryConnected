using DeliveryConnected.Domain.Entities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DeliveryConnected.Infrastructure.Authentication;

// ─────────────────────────────────────────────────────────────────────────────
// O QUE É UM JWT?
//
// Um JWT é composto de 3 partes separadas por ponto:
//   Header.Payload.Signature
//
// O Payload contém "claims" — informações sobre o usuário, como:
//   sub  = subject (o ID do usuário)
//   name = nome do usuário
//   role = perfil (Courier, Store, Admin)
//   jti  = token ID único (permite revogar tokens individuais no futuro)
//
// A Signature garante que ninguém alterou o payload.
// Para validar: recalcula a assinatura com a SecretKey e compara.
// Se o payload foi adulterado, a assinatura não bate → token rejeitado.
// ─────────────────────────────────────────────────────────────────────────────
public class JwtService
{
    private readonly IConfiguration _configuration;

    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    /// <summary>
    /// Gera um token JWT para o usuário informado.
    /// Chamado no login bem-sucedido.
    /// </summary>
    public string GenerateToken(User user)
    {
        var secretKey = _configuration["Jwt:SecretKey"]
            ?? throw new InvalidOperationException("JWT SecretKey não configurada.");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // ─────────────────────────────────────────────────────────────────────
        // CLAIMS — informações embutidas no token
        //
        // Esses dados ficam disponíveis em qualquer controller via:
        //   User.FindFirst(ClaimTypes.NameIdentifier)?.Value  → ID
        //   User.FindFirst(ClaimTypes.Role)?.Value            → Role
        //
        // CUIDADO: não coloque dados sensíveis (senha, CPF) no JWT —
        // o payload é encodado em Base64 mas NÃO é criptografado.
        // Qualquer um com o token pode decodificar e ler o payload.
        // ─────────────────────────────────────────────────────────────────────
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Role, user.Role.ToString()),

            // JTI (JWT ID): identificador único do token.
            // Útil no futuro para implementar blacklist de tokens revogados.
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),

            // IAT (Issued At): quando o token foi emitido.
            new Claim(JwtRegisteredClaimNames.Iat,
                DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                ClaimValueTypes.Integer64)
        };

        var expiresInHours = _configuration.GetValue<int>("Jwt:ExpiresInHours", defaultValue: 24);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddHours(expiresInHours),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <summary>
    /// Extrai o ID do usuário do token JWT sem validar a assinatura.
    /// Útil quando o token já foi validado pelo middleware de autenticação
    /// e você só precisa do ID rapidamente.
    /// </summary>
    public Guid? ExtractUserId(ClaimsPrincipal principal)
    {
        var sub = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
               ?? principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        return Guid.TryParse(sub, out var id) ? id : null;
    }
}