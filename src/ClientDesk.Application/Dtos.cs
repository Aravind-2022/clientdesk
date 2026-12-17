using ClientDesk.Domain;

namespace ClientDesk.Application;

public sealed record ClientDto(Guid Id, string Name);

public sealed record ProjectDto(
    Guid Id, string Name, Guid ClientId, string ClientName,
    ProjectStatus Status, decimal Budget, DateOnly DueDate);

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);