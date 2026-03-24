using CloudDirectory.Api.Models;

namespace CloudDirectory.Api.Services;

public sealed class DirectoryStore
{
    public List<DirectoryUser> Users { get; } = new();
    public List<DirectoryGroup> Groups { get; } = new();
    public List<DirectoryRole> Roles { get; } = new();
    public List<AuditEvent> AuditEvents { get; } = new();
}
