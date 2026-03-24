namespace CloudDirectory.Api.Models;

public sealed class DirectoryUser
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool RequireMfa { get; set; }
    public string Status { get; set; } = UserStatus.Active;
    public List<string> Roles { get; set; } = new();
    public List<string> GroupIds { get; init; } = new();
    public int FailedAccessAttempts { get; set; }
    public DateTime? LockoutEndUtc { get; set; }
    public DateTime CreatedUtc { get; init; } = DateTime.UtcNow;
}
