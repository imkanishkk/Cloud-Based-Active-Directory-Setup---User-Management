using CloudDirectory.Api.CloudIntegration;
using CloudDirectory.Api.Contracts.Users;
using CloudDirectory.Api.Models;
using CloudDirectory.Api.Security;

namespace CloudDirectory.Api.Services;

public interface IUserService
{
    IReadOnlyCollection<DirectoryUser> GetAll();
    Task<DirectoryUser> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken);
    DirectoryUser Update(string userId, UpdateUserRequest request);
    Task<DirectoryUser> DisableAsync(string userId, CancellationToken cancellationToken);
    DirectoryUser ResetPassword(string userId, ResetPasswordRequest request);
}

public sealed class UserService : IUserService
{
    private readonly DirectoryStore _store;
    private readonly IPasswordPolicyService _passwordPolicyService;
    private readonly ICloudDirectoryService _cloudDirectoryService;
    private readonly IAuditService _auditService;

    public UserService(
        DirectoryStore store,
        IPasswordPolicyService passwordPolicyService,
        ICloudDirectoryService cloudDirectoryService,
        IAuditService auditService)
    {
        _store = store;
        _passwordPolicyService = passwordPolicyService;
        _cloudDirectoryService = cloudDirectoryService;
        _auditService = auditService;
    }

    public IReadOnlyCollection<DirectoryUser> GetAll()
    {
        return _store.Users
            .OrderBy(user => user.DisplayName)
            .ToList();
    }

    public async Task<DirectoryUser> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken)
    {
        _passwordPolicyService.Validate(request.Password);

        var user = new DirectoryUser
        {
            DisplayName = request.DisplayName,
            Email = request.Email,
            PasswordHash = PasswordHasher.Hash(request.Password),
            RequireMfa = request.RequireMfa,
            Roles = request.Roles.Distinct(StringComparer.OrdinalIgnoreCase).ToList()
        };

        _store.Users.Add(user);

        _auditService.WriteSystemEvent("UserCreated", "User", user.Id, $"Created user {user.DisplayName}.");
        await _cloudDirectoryService.ProvisionUserAsync(user.Id, user.Email, cancellationToken);

        return user;
    }

    public DirectoryUser Update(string userId, UpdateUserRequest request)
    {
        var user = FindUser(userId);
        user.DisplayName = request.DisplayName;
        user.RequireMfa = request.RequireMfa;
        user.Roles = request.Roles.Distinct(StringComparer.OrdinalIgnoreCase).ToList();

        _auditService.WriteSystemEvent("UserUpdated", "User", user.Id, $"Updated profile for {user.DisplayName}.");
        return user;
    }

    public async Task<DirectoryUser> DisableAsync(string userId, CancellationToken cancellationToken)
    {
        var user = FindUser(userId);
        user.Status = UserStatus.Disabled;

        _auditService.WriteSystemEvent("UserDisabled", "User", user.Id, $"Disabled {user.DisplayName}.");
        await _cloudDirectoryService.DisableUserAsync(user.Id, cancellationToken);

        return user;
    }

    public DirectoryUser ResetPassword(string userId, ResetPasswordRequest request)
    {
        _passwordPolicyService.Validate(request.NewPassword);

        var user = FindUser(userId);
        user.PasswordHash = PasswordHasher.Hash(request.NewPassword);
        user.FailedAccessAttempts = 0;
        user.LockoutEndUtc = null;
        if (user.Status == UserStatus.Locked)
        {
            user.Status = UserStatus.Active;
        }

        _auditService.WriteSystemEvent("PasswordReset", "User", user.Id, $"Password reset for {user.DisplayName}.");
        return user;
    }

    private DirectoryUser FindUser(string userId)
    {
        return _store.Users.Single(item => item.Id == userId);
    }
}
