using System.ComponentModel.DataAnnotations;
using ClientDesk.Domain;

namespace ClientDesk.Application;

public sealed class ProjectRequest : IValidatableObject
{
    public string Name { get; init; } = string.Empty;
    public Guid ClientId { get; init; }
    public ProjectStatus Status { get; init; } = ProjectStatus.Planning;
    public decimal Budget { get; init; }
    public DateOnly DueDate { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Name.Trim().Length is < 3 or > 80)
            yield return new("Name must be 3–80 characters.", [nameof(Name)]);
        if (ClientId == Guid.Empty)
            yield return new("Client is required.", [nameof(ClientId)]);
        if (!Enum.IsDefined(Status))
            yield return new("Invalid status.", [nameof(Status)]);
        if (Budget is <= 0 or > 100_000_000)
            yield return new("Budget must be between 1 and 100,000,000.", [nameof(Budget)]);
        // One day of tolerance so users in other time zones aren't rejected for picking "today".
        if (DueDate < DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1))
            yield return new("Due date cannot be in the past.", [nameof(DueDate)]);
        if (decimal.Round(Budget, 2) != Budget)
            yield return new("Budget can have at most 2 decimal places.", [nameof(Budget)]);
    }
}