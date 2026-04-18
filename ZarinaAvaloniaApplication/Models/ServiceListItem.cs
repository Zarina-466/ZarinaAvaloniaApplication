using Avalonia.Media;

namespace ZarinaAvaloniaApplication.Models;

public sealed class ServiceListItem
{
    public int ServiceId { get; init; }

    public IImage? ImageSource { get; init; }

    public string Title { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public string TypeName { get; init; } = string.Empty;

    public string CollectionNames { get; init; } = string.Empty;

    public string MasterNames { get; init; } = string.Empty;

    public decimal Price { get; init; }

    public int DurationMinutes { get; init; }

    public bool IsHoliday { get; init; }

    public DateTime UpdatedAt { get; init; }
}
