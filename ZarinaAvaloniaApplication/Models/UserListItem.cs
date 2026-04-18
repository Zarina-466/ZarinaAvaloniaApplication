namespace ZarinaAvaloniaApplication.Models;

public sealed class UserListItem
{
    public int UserId { get; init; }

    public string FullName { get; init; } = string.Empty;

    public string RoleName { get; init; } = string.Empty;

    public decimal Balance { get; init; }

    public bool IsActive { get; init; }

    public DateTime UpdatedAt { get; init; }
}
