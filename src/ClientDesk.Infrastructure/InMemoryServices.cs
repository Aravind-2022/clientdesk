using ClientDesk.Application;
using ClientDesk.Domain;

namespace ClientDesk.Infrastructure;

internal sealed class InMemoryClientService(InMemoryStore store) : IClientService
{
    public Task<IReadOnlyList<ClientDto>> ListAsync(CancellationToken ct)
    {
        lock (store.Gate)
        {
            IReadOnlyList<ClientDto> result = store.Clients
                .OrderBy(c => c.Name)
                .Select(c => new ClientDto(c.Id, c.Name))
                .ToList();
            return Task.FromResult(result);
        }
    }
}

internal sealed class InMemoryProjectService(InMemoryStore store) : IProjectService
{
    private static ProjectDto ToDto(Project p) =>
        new(p.Id, p.Name, p.ClientId, p.Client!.Name, p.Status, p.Budget, p.DueDate);

    public Task<PagedResult<ProjectDto>> ListAsync(ProjectQuery q, CancellationToken ct)
    {
        lock (store.Gate)
        {
            IEnumerable<Project> items = store.Projects;

            if (q.Status is { } status)
                items = items.Where(p => p.Status == status);

            if (!string.IsNullOrWhiteSpace(q.Search))
            {
                var term = q.Search.Trim();
                items = items.Where(p =>
                    p.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    p.Client!.Name.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            Func<Project, object> key = q.SortBy.ToLowerInvariant() switch
            {
                "name" => p => p.Name,
                "client" => p => p.Client!.Name,
                "budget" => p => p.Budget,
                _ => p => p.DueDate,
            };
            var desc = q.SortDir.Equals("desc", StringComparison.OrdinalIgnoreCase);
            var sorted = (desc ? items.OrderByDescending(key) : items.OrderBy(key))
                .ThenBy(p => p.Id)
                .ToList();

            var page = sorted
                .Skip((q.Page - 1) * q.PageSize)
                .Take(q.PageSize)
                .Select(ToDto)
                .ToList();

            return Task.FromResult(new PagedResult<ProjectDto>(page, q.Page, q.PageSize, sorted.Count));
        }
    }

    public Task<ProjectDto> GetAsync(Guid id, CancellationToken ct)
    {
        lock (store.Gate)
        {
            var project = store.Projects.FirstOrDefault(p => p.Id == id)
                ?? throw new NotFoundException("Project not found.");
            return Task.FromResult(ToDto(project));
        }
    }

    public Task<ProjectDto> CreateAsync(ProjectRequest r, CancellationToken ct)
    {
        lock (store.Gate)
        {
            var client = store.Clients.FirstOrDefault(c => c.Id == r.ClientId)
                ?? throw new BadRequestException("Client does not exist.");
            var project = new Project
            {
                Name = r.Name.Trim(),
                ClientId = client.Id,
                Client = client,
                Status = r.Status,
                Budget = r.Budget,
                DueDate = r.DueDate,
            };
            store.Projects.Add(project);
            return Task.FromResult(ToDto(project));
        }
    }

    public Task<ProjectDto> UpdateAsync(Guid id, ProjectRequest r, CancellationToken ct)
    {
        lock (store.Gate)
        {
            var project = store.Projects.FirstOrDefault(p => p.Id == id)
                ?? throw new NotFoundException("Project not found.");
            var client = store.Clients.FirstOrDefault(c => c.Id == r.ClientId)
                ?? throw new BadRequestException("Client does not exist.");

            project.Name = r.Name.Trim();
            project.ClientId = client.Id;
            project.Client = client;
            project.Status = r.Status;
            project.Budget = r.Budget;
            project.DueDate = r.DueDate;
            return Task.FromResult(ToDto(project));
        }
    }

    public Task DeleteAsync(Guid id, CancellationToken ct)
    {
        lock (store.Gate)
        {
            var project = store.Projects.FirstOrDefault(p => p.Id == id)
                ?? throw new NotFoundException("Project not found.");
            store.Projects.Remove(project);
            return Task.CompletedTask;
        }
    }
}