using CloudDirectory.Api.Contracts.Auth;
using CloudDirectory.Api.Models;
using CloudDirectory.Api.Security;
using Microsoft.Extensions.Options;

namespace CloudDirectory.Api.Services;

public interface IAuthService
{
    LoginResponse Login(LoginRequest request);
}

public sealed class AuthService : IAuthService
{
    private readonly DirectoryStore _store;
    private readonly ITokenService _tokenService;
    private readonly IAuditService _auditService;
    private readonly SecurityPolicyOptions _policy;

    public AuthService(
        DirectoryStore store,
        ITokenService tokenService,
        IAuditService auditService,
        IOptions<SecurityPolicyOptions> policy)
    {
        _store = store;
        _tokenService = tokenService;
        _auditService = auditService;
        _policy = policy.Value;
    }

    public LoginResponse Login(LoginRequest request)
    {
        var user = _store.Users.SingleOrDefault(item => item.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase));
        if (user is null)
        {
            _auditService.WriteSystemEvent("LoginFailed", "User", "unknown", $"Unknown account attempted login for {request.Email}.");
            return new LoginResponse { Message = "Invalid credentials." };
        }

        if (user.Status == UserStatus.Disabled)
        {
            return new LoginResponse { Message = "Account is disabled." };
        }

        if (user.LockoutEndUtc.HasValue && user.LockoutEndUtc > DateTime.UtcNow)
        {
            return new LoginResponse
            {
                Message = $"Account locked until {user.LockoutEndUtc:O}.",
                FailedAttemptsRemaining = 0
            };
        }

        if (!PasswordHasher.Verify(request.Password, user.PasswordHash))
        {
            user.FailedAccessAttempts++;
            var remaining = Math.Max(_policy.MaxFailedAccessAttempts - user.FailedAccessAttempts, 0);
            if (user.FailedAccessAttempts >= _policy.MaxFailedAccessAttempts)
            {
                user.LockoutEndUtc = DateTime.UtcNow.AddMinutes(_policy.LockoutMinutes);
                user.Status = UserStatus.Locked;
            }

            _auditService.Write(user.Id, user.DisplayName, "LoginFailed", "User", user.Id, "Invalid password.");

            return new LoginResponse
            {
                Message = remaining == 0 ? "Account locked due to repeated failures." : "Invalid credentials.",
                FailedAttemptsRemaining = remaining
            };
        }

        if (user.RequireMfa && !request.MfaCompleted)
        {
            return new LoginResponse
            {
                Message = "MFA required.",
                RequiresMfa = true,
                FailedAttemptsRemaining = _policy.MaxFailedAccessAttempts - user.FailedAccessAttempts
            };
        }

        user.FailedAccessAttempts = 0;
        user.LockoutEndUtc = null;
        user.Status = UserStatus.Active;

        var token = _tokenService.Generate(user);
        _auditService.Write(user.Id, user.DisplayName, "LoginSucceeded", "User", user.Id, "User signed in successfully.");

        return new LoginResponse
        {
            Succeeded = true,
            Message = "Login successful.",
            Token = token,
            FailedAttemptsRemaining = _policy.MaxFailedAccessAttempts
        };
    }
}
