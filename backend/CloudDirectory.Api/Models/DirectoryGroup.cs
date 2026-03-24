namespace CloudDirectory.Api.Models;

public sealed class DirectoryGroup
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = string.Empty;
    public List<string> MemberIds { get; init; } = new();
    public List<string> Permissions { get; init; } = new();
}
