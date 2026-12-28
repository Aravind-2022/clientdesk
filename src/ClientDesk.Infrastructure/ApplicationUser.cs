using Microsoft.AspNetCore.Identity;

namespace ClientDesk.Infrastructure;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;
    public Guid? ClientId { get; set; }            // null for admins
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class RefreshToken
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public required string TokenHash { get; set; }  // SHA-256 of the cookie value; raw token is never stored
    public Guid FamilyId { get; set; }              // all tokens from one login share a family
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? RevokedAtUtc { get; set; }
}