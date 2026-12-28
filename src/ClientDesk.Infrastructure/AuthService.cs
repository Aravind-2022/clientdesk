using System.Security.Cryptography;
using System.Text;
using ClientDesk.Application;
using ClientDesk.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ClientDesk.Infrastructure;

internal sealed class AuthService(
    AppDbContext db,
    UserManager<ApplicationUser> users,
    ITokenService tokens,
    IOptions<JwtOptions> jwtOptions) : IAuthService
{
    private const string InvalidCredentials = "Invalid email or password, or the account is temporarily locked.";
    private const string SessionExpired = "Session expired. Please sign in again.";
    private readonly JwtOptions jwt = jwtOptions.Value;

    private static string Hash(string raw) =>
        Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));

    private static string Describe(IdentityResult r) =>
        string.Join(" ", r.Errors.Select(e => e.Description));

    public async Task<AuthSession> RegisterAsync(RegisterRequest r, CancellationToken ct)
    {
        var email = r.Email.Trim().ToLowerInvariant();
        var company = r.CompanyName.Trim();
        if (await db.Clients.AnyAsync(c => c.Name == company, ct))
            throw new BadRequestException("A company with this name already exists.");

        // Company and user are created in one transaction: both succeed or neither does.
        var strategy = db.Database.CreateExecutionStrategy();
        var user = await strategy.ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var tx = await db.Database.BeginTransactionAsync(ct);

            var client = new Client { Name = company };
            db.Clients.Add(client);
            await db.SaveChangesAsync(ct);

            var newUser = new ApplicationUser
            {
                Id = Guid.NewGuid(), UserName = email, Email = email,
                FullName = r.FullName.Trim(), ClientId = client.Id,
            };
            var created = await users.CreateAsync(newUser, r.Password);
            if (!created.Succeeded) throw new BadRequestException(Describe(created));
            var inRole = await users.AddToRoleAsync(newUser, Roles.Client);
            if (!inRole.Succeeded) throw new BadRequestException(Describe(inRole));

            await tx.CommitAsync(ct);
            return newUser;
        });

        return await IssueSessionAsync(user, null, ct);
    }

    public async Task<AuthSession> LoginAsync(LoginRequest r, CancellationToken ct)
    {
        var user = await users.FindByEmailAsync(r.Email.Trim().ToLowerInvariant());
        if (user is null)
        {
            // Burn comparable time so response timing doesn't reveal whether the email exists.
            users.PasswordHasher.HashPassword(new ApplicationUser(), r.Password);
            throw new UnauthorizedException(InvalidCredentials);
        }
        if (await users.IsLockedOutAsync(user))
            throw new UnauthorizedException(InvalidCredentials);
        if (!await users.CheckPasswordAsync(user, r.Password))
        {
            await users.AccessFailedAsync(user);   // locks the account after the configured failures
            throw new UnauthorizedException(InvalidCredentials);
        }

        await users.ResetAccessFailedCountAsync(user);
        return await IssueSessionAsync(user, null, ct);
    }

    public async Task<AuthSession> RefreshAsync(string refreshToken, CancellationToken ct)
    {
        var hash = Hash(refreshToken);
        var token = await db.RefreshTokens.AsNoTracking().FirstOrDefaultAsync(t => t.TokenHash == hash, ct)
            ?? throw new UnauthorizedException(SessionExpired);

        // Atomically claim the token. Only one concurrent caller can win.
        var now = DateTime.UtcNow;
        var claimed = await db.RefreshTokens
            .Where(t => t.Id == token.Id && t.RevokedAtUtc == null && t.ExpiresAtUtc > now)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAtUtc, now), ct);

        if (claimed == 0)
        {
            // Already used (replay) or raced: treat as theft and kill the whole family.
            if (token.RevokedAtUtc is not null || token.ExpiresAtUtc > now)
                await RevokeFamilyAsync(token.FamilyId, ct);
            throw new UnauthorizedException(SessionExpired);
        }

        var user = await users.FindByIdAsync(token.UserId.ToString());
        if (user is null || await users.IsLockedOutAsync(user))
        {
            await RevokeFamilyAsync(token.FamilyId, ct);
            throw new UnauthorizedException(SessionExpired);
        }
        return await IssueSessionAsync(user, token.FamilyId, ct);
    }

    public async Task LogoutAsync(string? refreshToken, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(refreshToken)) return;
        var hash = Hash(refreshToken);
        var familyId = await db.RefreshTokens.Where(t => t.TokenHash == hash)
            .Select(t => (Guid?)t.FamilyId).FirstOrDefaultAsync(ct);
        if (familyId is { } id) await RevokeFamilyAsync(id, ct);
    }

    public async Task<AuthUserDto> GetMeAsync(Guid userId, CancellationToken ct)
    {
        var user = await users.FindByIdAsync(userId.ToString())
            ?? throw new UnauthorizedException("User not found.");
        var role = (await users.GetRolesAsync(user)).FirstOrDefault() ?? string.Empty;
        return new AuthUserDto(user.Id, user.Email!, user.FullName, role, user.ClientId);
    }

    private Task<int> RevokeFamilyAsync(Guid familyId, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        return db.RefreshTokens.Where(t => t.FamilyId == familyId && t.RevokedAtUtc == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAtUtc, now), ct);
    }

    private async Task<AuthSession> IssueSessionAsync(ApplicationUser user, Guid? familyId, CancellationToken ct)
    {
        var role = (await users.GetRolesAsync(user)).FirstOrDefault()
            ?? throw new UnauthorizedException(InvalidCredentials);
        var access = tokens.CreateAccessToken(user.Id, user.Email!, role, user.ClientId);

        var raw = Convert.ToHexString(RandomNumberGenerator.GetBytes(64));
        var now = DateTime.UtcNow;
        var expires = now.AddDays(jwt.RefreshTokenDays);
        db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id, TokenHash = Hash(raw), FamilyId = familyId ?? Guid.NewGuid(),
            CreatedAtUtc = now, ExpiresAtUtc = expires,
        });
        await db.SaveChangesAsync(ct);

        var dto = new AuthUserDto(user.Id, user.Email!, user.FullName, role, user.ClientId);
        return new AuthSession(new AuthResult(access.Value, access.ExpiresAtUtc, dto), raw, expires);
    }
}