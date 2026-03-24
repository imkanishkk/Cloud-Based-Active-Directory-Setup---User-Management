namespace CloudDirectory.Api.Models;

public sealed class AuditEvent
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public DateTime TimestampUtc { get; init; } = DateTime.UtcNow;
    public string ActorUserId { get; init; } = "system";
    public string ActorDisplayName { get; init; } = "System";
    public string Action { get; init; } = string.Empty;
    public string TargetType { get; init; } = string.Empty;
    public string TargetId { get; init; } = string.Empty;
    public string Details { get; init; } = string.Empty;
}
