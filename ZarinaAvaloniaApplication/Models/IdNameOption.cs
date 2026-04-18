namespace ZarinaAvaloniaApplication.Models;

public sealed class IdNameOption
{
    public int Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public override string ToString() => Name;
}
