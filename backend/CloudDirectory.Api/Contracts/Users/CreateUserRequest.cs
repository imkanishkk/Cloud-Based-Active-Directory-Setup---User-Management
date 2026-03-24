namespace CloudDirectory.Api.Contracts.Users;

public sealed class CreateUserRequest
{
    public string DisplayName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public bool RequireMfa { get; init; } = true;
    public List<string> Roles { get; init; } = new();
}
