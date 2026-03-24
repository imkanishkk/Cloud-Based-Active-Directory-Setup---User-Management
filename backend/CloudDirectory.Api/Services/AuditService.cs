using CloudDirectory.Api.Models;

namespace CloudDirectory.Api.Services;

public interface IAuditService
{
    IReadOnlyCollection<AuditEvent> GetAll();
    void Write(string actorUserId, string actorDisplayName, string action, string targetType, string targetId, string details);
    void WriteSystemEvent(string action, string targetType, string targetId, string details);
}

public sealed class AuditService : IAuditService
{
    private readonly DirectoryStore _store;

    public AuditService(DirectoryStore store)
    {
        _store = store;
    }

    public IReadOnlyCollection<AuditEvent> GetAll()
    {
        return _store.AuditEvents
            .OrderByDescending(item => item.TimestampUtc)
            .ToList();
    }

    public void Write(string actorUserId, string actorDisplayName, string action, string targetType, string targetId, string details)
    {
        _store.AuditEvents.Add(new AuditEvent
        {
            ActorUserId = actorUserId,
            ActorDisplayName = actorDisplayName,
            Action = action,
            TargetType = targetType,
            TargetId = targetId,
            Details = details
        });
    }

    public void WriteSystemEvent(string action, string targetType, string targetId, string details)
    {
        Write("system", "System", action, targetType, targetId, details);
    }
}
