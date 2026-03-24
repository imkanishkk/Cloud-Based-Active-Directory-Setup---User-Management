using CloudDirectory.Api.CloudIntegration;
using CloudDirectory.Api.Contracts.Groups;
using CloudDirectory.Api.Models;

namespace CloudDirectory.Api.Services;

public interface IGroupService
{
    IReadOnlyCollection<DirectoryGroup> GetAll();
    Task<DirectoryGroup> CreateAsync(CreateGroupRequest request, CancellationToken cancellationToken);
    Task<DirectoryGroup> AddMemberAsync(string groupId, string userId, CancellationToken cancellationToken);
    Task<DirectoryGroup> RemoveMemberAsync(string groupId, string userId, CancellationToken cancellationToken);
}

public sealed class GroupService : IGroupService
{
    private readonly DirectoryStore _store;
    private readonly ICloudDirectoryService _cloudDirectoryService;
    private readonly IAuditService _auditService;

    public GroupService(DirectoryStore store, ICloudDirectoryService cloudDirectoryService, IAuditService auditService)
    {
        _store = store;
        _cloudDirectoryService = cloudDirectoryService;
        _auditService = auditService;
    }

    public IReadOnlyCollection<DirectoryGroup> GetAll()
    {
        return _store.Groups
            .OrderBy(group => group.Name)
            .ToList();
    }

    public async Task<DirectoryGroup> CreateAsync(CreateGroupRequest request, CancellationToken cancellationToken)
    {
        var group = new DirectoryGroup
        {
            Name = request.Name
        };

        group.Permissions.AddRange(request.Permissions.Distinct(StringComparer.OrdinalIgnoreCase));
        _store.Groups.Add(group);

        _auditService.WriteSystemEvent("GroupCreated", "Group", group.Id, $"Created group {group.Name}.");
        await _cloudDirectoryService.SyncGroupMembershipAsync(group.Id, group.MemberIds, cancellationToken);

        return group;
    }

    public async Task<DirectoryGroup> AddMemberAsync(string groupId, string userId, CancellationToken cancellationToken)
    {
        var group = FindGroup(groupId);
        var user = _store.Users.Single(item => item.Id == userId);

        if (!group.MemberIds.Contains(userId))
        {
            group.MemberIds.Add(userId);
        }

        if (!user.GroupIds.Contains(groupId))
        {
            user.GroupIds.Add(groupId);
        }

        _auditService.WriteSystemEvent("GroupMemberAdded", "Group", group.Id, $"Added {user.DisplayName} to {group.Name}.");
        await _cloudDirectoryService.SyncGroupMembershipAsync(group.Id, group.MemberIds, cancellationToken);

        return group;
    }

    public async Task<DirectoryGroup> RemoveMemberAsync(string groupId, string userId, CancellationToken cancellationToken)
    {
        var group = FindGroup(groupId);
        var user = _store.Users.Single(item => item.Id == userId);

        group.MemberIds.Remove(userId);
        user.GroupIds.Remove(groupId);

        _auditService.WriteSystemEvent("GroupMemberRemoved", "Group", group.Id, $"Removed {user.DisplayName} from {group.Name}.");
        await _cloudDirectoryService.SyncGroupMembershipAsync(group.Id, group.MemberIds, cancellationToken);

        return group;
    }

    private DirectoryGroup FindGroup(string groupId)
    {
        return _store.Groups.Single(item => item.Id == groupId);
    }
}
