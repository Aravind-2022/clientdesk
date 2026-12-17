namespace ClientDesk.Domain;

public class Project
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
    public Guid ClientId { get; set; }
    public Client? Client { get; set; }
    public ProjectStatus Status { get; set; }
    public decimal Budget { get; set; }
    public DateOnly DueDate { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}