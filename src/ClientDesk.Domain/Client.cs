namespace ClientDesk.Domain;

public class Client
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string Name { get; set; }
}