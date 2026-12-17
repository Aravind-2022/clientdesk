namespace ClientDesk.Application;

public interface IProjectService
{
    Task<PagedResult<ProjectDto>> ListAsync(ProjectQuery query, CancellationToken ct);
    Task<ProjectDto> GetAsync(Guid id, CancellationToken ct);
    Task<ProjectDto> CreateAsync(ProjectRequest request, CancellationToken ct);
    Task<ProjectDto> UpdateAsync(Guid id, ProjectRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}

public interface IClientService
{
    Task<IReadOnlyList<ClientDto>> ListAsync(CancellationToken ct);
}