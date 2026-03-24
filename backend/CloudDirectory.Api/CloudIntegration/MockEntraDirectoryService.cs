using CloudDirectory.Api.Services;

namespace CloudDirectory.Api.CloudIntegration;

public sealed class MockEntraDirectoryService : ICloudDirectoryService
{
    private readonly IAuditService _auditService;

    public MockEntraDirectoryService(IAuditService auditService)
    {
        _auditService = auditService;
    }

    public Task ProvisionUserAsync(string userId, string email, CancellationToken cancellationToken = default)
    {
        _auditService.WriteSystemEvent("CloudProvision", "User", userId, $"Provisioned {email} in mock Entra directory.");
        return Task.CompletedTask;
    }

    public Task DisableUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        _auditService.WriteSystemEvent("CloudDisable", "User", userId, "Disabled user in mock Entra directory.");
        return Task.CompletedTask;
    }

    public Task SyncGroupMembershipAsync(string groupId, IReadOnlyCollection<string> memberIds, CancellationToken cancellationToken = default)
    {
        _auditService.WriteSystemEvent("CloudGroupSync", "Group", groupId, $"Synced {memberIds.Count} members to mock Entra directory.");
        return Task.CompletedTask;
    }
}
