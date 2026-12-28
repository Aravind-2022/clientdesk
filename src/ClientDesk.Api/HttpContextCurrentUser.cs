using ClientDesk.Application;

namespace ClientDesk.Api;

public sealed class HttpContextCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private System.Security.Claims.ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public Guid? UserId => Guid.TryParse(Principal?.FindFirst("sub")?.Value, out var id) ? id : null;
    public bool IsAdmin => Principal?.IsInRole(Roles.Admin) ?? false;
    public Guid? ClientId => Guid.TryParse(Principal?.FindFirst("client_id")?.Value, out var id) ? id : null;
}