using DeliveryConnected.Application.DTOs;
using DeliveryConnected.Application.Exceptions;
using DeliveryConnected.Domain.Entities;
using DeliveryConnected.Domain.Interfaces;
using DeliveryConnected.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace DeliveryConnected.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly ICourierRepository _courierRepository;
    private readonly IRepository<Store> _storeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly JwtService _jwtService;

    public AuthController(
        ICourierRepository courierRepository,
        IRepository<Store> storeRepository,
        IUnitOfWork unitOfWork,
        JwtService jwtService)
    {
        _courierRepository = courierRepository;
        _storeRepository = storeRepository;
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
    }

    // ─────────────────────────────────────────────────────────────────────────
    // POST /api/auth/login
    //
    // Endpoint único de login — funciona para Courier e Store.
    // O role fica embutido no token JWT retornado.
    // ─────────────────────────────────────────────────────────────────────────
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        // Tenta achar o usuário em Couriers e depois em Stores
        User? user = await FindUserByEmailAsync(request.Email);

        // ⚠️ IMPORTANTE: mesmo que o usuário não exista, a mensagem de erro
        // é genérica. Nunca diga "email não encontrado" — isso confirma
        // que o email existe no sistema e facilita ataques de enumeração.
        if (user is null || !VerifyPassword(request.Password, user.PasswordHash))
            throw new ApplicationException("Email ou senha incorretos.");

        if (!user.IsActive)
            throw new ApplicationException("Conta desativada. Entre em contato com o suporte.");

        var token = _jwtService.GenerateToken(user);

        return Ok(new LoginResponse(
            Token: token,
            Role: user.Role.ToString(),
            Name: user.Name,
            UserId: user.Id
        ));
    }

    // ─────────────────────────────────────────────────────────────────────────
    // POST /api/auth/register/courier
    // ─────────────────────────────────────────────────────────────────────────
    [HttpPost("register/courier")]
    [AllowAnonymous]
    public async Task<IActionResult> RegisterCourier([FromBody] RegisterCourierRequest request)
    {
        // Verifica se o email já está em uso
        var existing = await _courierRepository.GetByEmailAsync(request.Email);
        if (existing is not null)
            throw new ApplicationException("Já existe uma conta com esse email.");

        var vehicle = new Vehicle(request.VehiclePlate, request.LicenseExpiry);
        var courier = new Courier(
            name: request.Name,
            email: request.Email.ToLower().Trim(),
            vehicle: vehicle,
            passwordHash: HashPassword(request.Password)
        );

        await _courierRepository.AddAsync(courier);
        await _unitOfWork.CommitAsync();

        // Retorna 201 Created com a URL do recurso criado
        // e o token já gerado (para não precisar de um login adicional)
        var token = _jwtService.GenerateToken(courier);
        return CreatedAtAction(nameof(GetMe), null, new LoginResponse(
            Token: token,
            Role: courier.Role.ToString(),
            Name: courier.Name,
            UserId: courier.Id
        ));
    }

    // ─────────────────────────────────────────────────────────────────────────
    // POST /api/auth/register/store
    // ─────────────────────────────────────────────────────────────────────────
    [HttpPost("register/store")]
    [AllowAnonymous]
    public async Task<IActionResult> RegisterStore([FromBody] RegisterStoreRequest request)
    {
        var store = new Store(
            name: request.Name,
            email: request.Email.ToLower().Trim(),
            passwordHash: HashPassword(request.Password),
            cnpj: request.Cnpj
        );

        await _storeRepository.AddAsync(store);
        await _unitOfWork.CommitAsync();

        var token = _jwtService.GenerateToken(store);
        return CreatedAtAction(nameof(GetMe), null, new LoginResponse(
            Token: token,
            Role: store.Role.ToString(),
            Name: store.Name,
            UserId: store.Id
        ));
    }

    // ─────────────────────────────────────────────────────────────────────────
    // GET /api/auth/me
    //
    // Retorna os dados do usuário autenticado (lendo as claims do JWT).
    // Útil para o frontend verificar se o token ainda é válido e
    // atualizar os dados na tela após recarregar a página.
    // ─────────────────────────────────────────────────────────────────────────
    [HttpGet("me")]
    [Authorize]
    public IActionResult GetMe()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var name = User.FindFirst(ClaimTypes.Name)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        var email = User.FindFirst(ClaimTypes.Email)?.Value;

        return Ok(new { userId, name, role, email });
    }

    // ─────────────────────────────────────────────────────────────────────────
    // HELPERS PRIVADOS
    // ─────────────────────────────────────────────────────────────────────────

    private async Task<User?> FindUserByEmailAsync(string email)
    {
        var clean = email.ToLower().Trim();

        // Tenta achar nos Couriers primeiro
        var courier = await _courierRepository.GetByEmailAsync(clean);
        if (courier is not null) return courier;

        // TODO: adicionar GetByEmailAsync no StoreRepository também
        // var store = await _storeRepository.GetByEmailAsync(clean);
        // return store;

        return null;
    }

    // ─────────────────────────────────────────────────────────────────────────
    // HASHING DE SENHA — SHA256 com salt
    //
    // ⚠️ AVISO PARA PRODUÇÃO:
    // SHA256 com salt simples não é recomendado para produção.
    // Use BCrypt (NuGet: BCrypt.Net-Next) ou PBKDF2.
    // Deixamos SHA256 aqui para simplicidade e didática — mas marque
    // como TODO antes de fazer deploy.
    //
    // BCrypt seria assim:
    //   HashPassword  → BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12)
    //   VerifyPassword → BCrypt.Net.BCrypt.Verify(password, hash)
    // ─────────────────────────────────────────────────────────────────────────
    private static string HashPassword(string password)
    {
        // Salt aleatório de 16 bytes para evitar ataques de rainbow table
        var salt = RandomNumberGenerator.GetBytes(16);
        var saltedPassword = Encoding.UTF8.GetBytes(password).Concat(salt).ToArray();
        var hash = SHA256.HashData(saltedPassword);

        // Armazena salt + hash juntos para poder verificar depois
        return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
    }

    private static bool VerifyPassword(string password, string storedHash)
    {
        try
        {
            var parts = storedHash.Split(':');
            if (parts.Length != 2) return false;

            var salt = Convert.FromBase64String(parts[0]);
            var expectedHash = Convert.FromBase64String(parts[1]);

            var saltedPassword = Encoding.UTF8.GetBytes(password).Concat(salt).ToArray();
            var actualHash = SHA256.HashData(saltedPassword);

            // Comparação em tempo constante — evita timing attacks
            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
        catch
        {
            return false;
        }
    }
}