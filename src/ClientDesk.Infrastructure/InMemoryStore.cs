using ClientDesk.Domain;

namespace ClientDesk.Infrastructure;

internal sealed class InMemoryStore
{
    public object Gate { get; } = new();
    public List<Client> Clients { get; }
    public List<Project> Projects { get; }

    public InMemoryStore()
    {
        string[] clientNames = ["Acme Corp", "Globex", "Initech", "Umbrella", "Stark Labs", "Wayne Tech"];
        string[] names = ["Website redesign", "Mobile app", "CRM integration", "Data migration",
                          "Analytics dashboard", "Security audit", "API gateway", "Billing portal"];
        var statuses = Enum.GetValues<ProjectStatus>();

        Clients = clientNames.Select(n => new Client { Name = n }).ToList();
        Projects = Enumerable.Range(0, 26).Select(i =>
        {
            var client = Clients[i % Clients.Count];
            return new Project
            {
                Name = $"{names[i % names.Length]} v{i / names.Length + 1}",
                ClientId = client.Id,
                Client = client,
                Status = statuses[(i * 3) % statuses.Length],
                Budget = 50_000 + (i * 7 % 20) * 15_000,
                DueDate = new DateOnly(2027, 1 + i % 12, 5 + i * 3 % 20),
            };
        }).ToList();
    }
}