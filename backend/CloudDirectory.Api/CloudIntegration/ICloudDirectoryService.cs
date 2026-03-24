namespace CloudDirectory.Api.CloudIntegration;

public interface ICloudDirectoryService
{
    Task ProvisionUserAsync(string userId, string email, CancellationToken cancellationToken = default);
    Task DisableUserAsync(string userId, CancellationToken cancellationToken = default);
    Task SyncGroupMembershipAsync(string groupId, IReadOnlyCollection<string> memberIds, CancellationToken cancellationToken = default);
}
