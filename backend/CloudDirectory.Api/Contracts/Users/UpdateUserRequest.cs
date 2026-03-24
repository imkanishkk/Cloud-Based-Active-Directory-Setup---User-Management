namespace CloudDirectory.Api.Contracts.Users;

public sealed class UpdateUserRequest
{
    public string DisplayName { get; init; } = string.Empty;
    public bool RequireMfa { get; init; }
    public List<string> Roles { get; init; } = new();
}
