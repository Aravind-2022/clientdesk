using System.Linq.Expressions;
using ClientDesk.Application;
using ClientDesk.Domain;
using Microsoft.EntityFrameworkCore;

namespace ClientDesk.Infrastructure;

internal sealed class EfClientService(AppDbContext db) : IClientService
{
    public async Task<IReadOnlyList<ClientDto>> ListAsync(CancellationToken ct) =>
        await db.Clients.AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new ClientDto(c.Id, c.Name))
            .ToListAsync(ct);
}

internal sealed class EfProjectService(AppDbContext db, ICurrentUser user) : IProjectService
{
    private static readonly Expression<Func<Project, ProjectDto>> ToDto = p =>
        new ProjectDto(p.Id, p.Name, p.ClientId, p.Client!.Name, p.Status, p.Budget, p.DueDate);

    private static IOrderedQueryable<Project> Sort(IQueryable<Project> q, string by, bool desc) =>
        by.ToLowerInvariant() switch
        {
            "name" => desc ? q.OrderByDescending(p => p.Name) : q.OrderBy(p => p.Name),
            "client" => desc ? q.OrderByDescending(p => p.Client!.Name) : q.OrderBy(p => p.Client!.Name),
            "budget" => desc ? q.OrderByDescending(p => p.Budget) : q.OrderBy(p => p.Budget),
            _ => desc ? q.OrderByDescending(p => p.DueDate) : q.OrderBy(p => p.DueDate),
        };

    // Escape LIKE wildcards so user input is matched literally.
    private static string EscapeLike(string s) =>
        s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    private async Task<Client> FindClientAsync(Guid id, CancellationToken ct) =>
        await db.Clients.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct)
        ?? throw new BadRequestException("Client does not exist.");

    // Admins see everything; client users only their own company's projects.
    private IQueryable<Project> Visible() =>
    user.IsAdmin ? db.Projects.AsNoTracking()
    : user.ClientId is { } clientId ? db.Projects.AsNoTracking().Where(p => p.ClientId == clientId)
    : db.Projects.AsNoTracking().Where(_ => false);

    public async Task<PagedResult<ProjectDto>> ListAsync(ProjectQuery q, CancellationToken ct)
    {
        IQueryable<Project> query = Visible();

        if (q.Status is { } status)
            query = query.Where(p => p.Status == status);

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var pattern = $"%{EscapeLike(q.Search.Trim())}%";
            query = query.Where(p =>
                EF.Functions.ILike(p.Name, pattern, "\\") ||
                EF.Functions.ILike(p.Client!.Name, pattern, "\\"));
        }

        var total = await query.CountAsync(ct);
        var desc = q.SortDir.Equals("desc", StringComparison.OrdinalIgnoreCase);

        var items = await Sort(query, q.SortBy, desc)
            .ThenBy(p => p.Id)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(ToDto)
            .ToListAsync(ct);

        return new PagedResult<ProjectDto>(items, q.Page, q.PageSize, total);
    }

    public async Task<ProjectDto> GetAsync(Guid id, CancellationToken ct) =>
        //await db.Projects.AsNoTracking().Where(p => p.Id == id).Select(ToDto).FirstOrDefaultAsync(ct)
        await Visible().Where(p => p.Id == id).Select(ToDto).FirstOrDefaultAsync(ct)
        ?? throw new NotFoundException("Project not found.");

    public async Task<ProjectDto> CreateAsync(ProjectRequest r, CancellationToken ct)
    {
        var client = await FindClientAsync(r.ClientId, ct);
        var project = new Project
        {
            Name = r.Name.Trim(),
            ClientId = client.Id,
            Status = r.Status,
            Budget = r.Budget,
            DueDate = r.DueDate,
        };
        db.Projects.Add(project);
        await db.SaveChangesAsync(ct);
        return new ProjectDto(project.Id, project.Name, client.Id, client.Name, project.Status, project.Budget, project.DueDate);
    }

    public async Task<ProjectDto> UpdateAsync(Guid id, ProjectRequest r, CancellationToken ct)
    {
        var project = await db.Projects.FirstOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new NotFoundException("Project not found.");
        var client = await FindClientAsync(r.ClientId, ct);

        project.Name = r.Name.Trim();
        project.ClientId = client.Id;
        project.Status = r.Status;
        project.Budget = r.Budget;
        project.DueDate = r.DueDate;
        await db.SaveChangesAsync(ct);
        return new ProjectDto(project.Id, project.Name, client.Id, client.Name, project.Status, project.Budget, project.DueDate);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var deleted = await db.Projects.Where(p => p.Id == id).ExecuteDeleteAsync(ct);
        if (deleted == 0) throw new NotFoundException("Project not found.");
    }
}