namespace ZarinaAvaloniaApplication.Models;

public sealed class ReviewListItem
{
    public int ReviewId { get; init; }

    public string Target { get; init; } = string.Empty;

    public short Rating { get; init; }

    public string ReviewText { get; init; } = string.Empty;

    public DateTime UpdatedAt { get; init; }
}
