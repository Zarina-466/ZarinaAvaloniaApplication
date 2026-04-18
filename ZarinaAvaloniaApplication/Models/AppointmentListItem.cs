namespace ZarinaAvaloniaApplication.Models;

public sealed class AppointmentListItem
{
    public int AppointmentId { get; init; }

    public string ClientName { get; init; } = string.Empty;

    public string MasterName { get; init; } = string.Empty;

    public string ServiceTitle { get; init; } = string.Empty;

    public DateTime AppointmentAt { get; init; }

    public int QueueNumber { get; init; }

    public string Status { get; init; } = string.Empty;

    public DateTime UpdatedAt { get; init; }
}
