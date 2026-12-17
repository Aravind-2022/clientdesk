using ClientDesk.Application;
using Microsoft.AspNetCore.Mvc;

namespace ClientDesk.Api.Controllers;

[ApiController]
[Route("api/v1/clients")]
public sealed class ClientsController(IClientService clients) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ClientDto>>> List(CancellationToken ct)
        => Ok(await clients.ListAsync(ct));
}