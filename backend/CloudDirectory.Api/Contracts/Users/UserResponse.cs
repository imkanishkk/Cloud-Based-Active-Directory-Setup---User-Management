namespace CloudDirectory.Api.Contracts.Users;

public sealed class UserResponse
{
    public string Id { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public bool RequireMfa { get; init; }
    public string Status { get; init; } = string.Empty;
    public List<string> Roles { get; init; } = new();
    public List<string> GroupIds { get; init; } = new();
    public DateTime CreatedUtc { get; init; }
}
