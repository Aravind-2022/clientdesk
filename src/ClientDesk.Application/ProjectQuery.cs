using System.ComponentModel.DataAnnotations;
using ClientDesk.Domain;

namespace ClientDesk.Application;

public sealed class ProjectQuery : IValidatableObject
{
    public static readonly string[] SortFields = ["name", "client", "budget", "dueDate"];

    public string? Search { get; init; }
    public ProjectStatus? Status { get; init; }
    public string SortBy { get; init; } = "dueDate";
    public string SortDir { get; init; } = "asc";
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Search is { Length: > 100 })
            yield return new("Search is too long.", [nameof(Search)]);
        if (Status is { } s && !Enum.IsDefined(s))
            yield return new("Invalid status.", [nameof(Status)]);
        if (!SortFields.Contains(SortBy, StringComparer.OrdinalIgnoreCase))
            yield return new($"SortBy must be one of: {string.Join(", ", SortFields)}.", [nameof(SortBy)]);
        if (!SortDir.Equals("asc", StringComparison.OrdinalIgnoreCase) &&
            !SortDir.Equals("desc", StringComparison.OrdinalIgnoreCase))
            yield return new("SortDir must be asc or desc.", [nameof(SortDir)]);
        if (Page < 1)
            yield return new("Page must be at least 1.", [nameof(Page)]);
        if (PageSize is < 1 or > 50)
            yield return new("PageSize must be 1–50.", [nameof(PageSize)]);
    }
}