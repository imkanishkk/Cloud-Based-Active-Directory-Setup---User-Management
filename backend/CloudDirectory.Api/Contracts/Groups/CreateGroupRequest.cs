namespace CloudDirectory.Api.Contracts.Groups;

public sealed class CreateGroupRequest
{
    public string Name { get; init; } = string.Empty;
    public List<string> Permissions { get; init; } = new();
}
