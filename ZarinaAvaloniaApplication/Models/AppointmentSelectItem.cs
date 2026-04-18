namespace ZarinaAvaloniaApplication.Models;

public sealed class AppointmentSelectItem
{
    public int AppointmentId { get; init; }

    public int ServiceId { get; init; }

    public int MasterId { get; init; }

    public string Caption { get; init; } = string.Empty;

    public override string ToString() => Caption;
}
