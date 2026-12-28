using System.ComponentModel.DataAnnotations;

namespace ClientDesk.Application;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Client = "Client";
}

public sealed class JwtOptions
{
    [Required, MinLength(32)] public string SigningKey { get; set; } = string.Empty;
    [Required] public string Issuer { get; set; } = "clientdesk-api";
    [Required] public string Audience { get; set; } = "clientdesk-web";
    [Range(1, 60)] public int AccessTokenMinutes { get; set; } = 15;
    [Range(1, 30)] public int RefreshTokenDays { get; set; } = 7;
}

public sealed record AuthUserDto(Guid Id, string Email, string FullName, string Role, Guid? ClientId);
public sealed record AuthResult(string AccessToken, DateTime ExpiresAtUtc, AuthUserDto User);
public sealed record AuthSession(AuthResult Auth, string RefreshToken, DateTime RefreshExpiresAtUtc);
public sealed record AccessToken(string Value, DateTime ExpiresAtUtc);

public sealed class RegisterRequest
{
    [Required, StringLength(120, MinimumLength = 2)] public string FullName { get; init; } = string.Empty;
    [Required, StringLength(120, MinimumLength = 2)] public string CompanyName { get; init; } = string.Empty;
    [Required, EmailAddress, StringLength(254)] public string Email { get; init; } = string.Empty;
    [Required, StringLength(128)] public string Password { get; init; } = string.Empty;
}

public sealed class LoginRequest
{
    [Required, EmailAddress, StringLength(254)] public string Email { get; init; } = string.Empty;
    [Required, StringLength(128)] public string Password { get; init; } = string.Empty;
}

public interface IAuthService
{
    Task<AuthSession> RegisterAsync(RegisterRequest request, CancellationToken ct);
    Task<AuthSession> LoginAsync(LoginRequest request, CancellationToken ct);
    Task<AuthSession> RefreshAsync(string refreshToken, CancellationToken ct);
    Task LogoutAsync(string? refreshToken, CancellationToken ct);
    Task<AuthUserDto> GetMeAsync(Guid userId, CancellationToken ct);
}

public interface ITokenService
{
    AccessToken CreateAccessToken(Guid userId, string email, string role, Guid? clientId);
}

public interface ICurrentUser
{
    Guid? UserId { get; }
    bool IsAdmin { get; }
    Guid? ClientId { get; }
}