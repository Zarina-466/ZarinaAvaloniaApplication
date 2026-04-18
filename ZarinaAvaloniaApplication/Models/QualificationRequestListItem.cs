namespace ZarinaAvaloniaApplication.Models;

public sealed class QualificationRequestListItem
{
    public int RequestId { get; init; }

    public string MasterName { get; init; } = string.Empty;

    public string FromQualification { get; init; } = string.Empty;

    public string ToQualification { get; init; } = string.Empty;

    public string Status { get; init; } = string.Empty;

    public string Comment { get; init; } = string.Empty;

    public DateTime UpdatedAt { get; init; }
}
