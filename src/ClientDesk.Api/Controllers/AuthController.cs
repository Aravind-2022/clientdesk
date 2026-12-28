using ClientDesk.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientDesk.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(IAuthService auth, ICurrentUser currentUser) : ControllerBase
{
    private const string RefreshCookie = "cd_refresh";
    private const string CookiePath = "/api/v1/auth";

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResult>> Register(RegisterRequest request, CancellationToken ct)
    {
        var session = await auth.RegisterAsync(request, ct);
        SetRefreshCookie(session);
        return StatusCode(StatusCodes.Status201Created, session.Auth);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResult>> Login(LoginRequest request, CancellationToken ct)
    {
        var session = await auth.LoginAsync(request, ct);
        SetRefreshCookie(session);
        return Ok(session.Auth);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResult>> Refresh(CancellationToken ct)
    {
        RequireCsrfHeader();
        if (!Request.Cookies.TryGetValue(RefreshCookie, out var token) || string.IsNullOrWhiteSpace(token))
            throw new UnauthorizedException("Not signed in.");
        try
        {
            var session = await auth.RefreshAsync(token, ct);
            SetRefreshCookie(session);
            return Ok(session.Auth);
        }
        catch (UnauthorizedException ex)
        {
            ClearRefreshCookie(); // returned (not thrown) so the exception handler can't strip the header
            return Problem(title: "Authentication failed", detail: ex.Message, statusCode: StatusCodes.Status401Unauthorized);
        }
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        RequireCsrfHeader();
        Request.Cookies.TryGetValue(RefreshCookie, out var token);
        await auth.LogoutAsync(token, ct);
        ClearRefreshCookie();
        return NoContent();
    }

    [HttpGet("me")]
    public async Task<ActionResult<AuthUserDto>> Me(CancellationToken ct)
    {
        var id = currentUser.UserId ?? throw new UnauthorizedException("Not signed in.");
        return Ok(await auth.GetMeAsync(id, ct));
    }

    // Cross-site pages can't add custom headers without a CORS preflight, which we never allow.
    private void RequireCsrfHeader()
    {
        if (Request.Headers["X-Requested-With"] != "XMLHttpRequest")
            throw new ForbiddenException("Missing required header.");
    }

    private void SetRefreshCookie(AuthSession s) =>
        Response.Cookies.Append(RefreshCookie, s.RefreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = CookiePath,
            Expires = new DateTimeOffset(DateTime.SpecifyKind(s.RefreshExpiresAtUtc, DateTimeKind.Utc)),
        });

    private void ClearRefreshCookie() =>
        Response.Cookies.Delete(RefreshCookie, new CookieOptions
        {
            HttpOnly = true, Secure = true, SameSite = SameSiteMode.Strict, Path = CookiePath,
        });
}