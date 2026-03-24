using CloudDirectory.Api.Security;
using Microsoft.Extensions.Options;

namespace CloudDirectory.Api.Services;

public interface IPasswordPolicyService
{
    void Validate(string password);
}

public sealed class PasswordPolicyService : IPasswordPolicyService
{
    private readonly SecurityPolicyOptions _options;

    public PasswordPolicyService(IOptions<SecurityPolicyOptions> options)
    {
        _options = options.Value;
    }

    public void Validate(string password)
    {
        if (password.Length < _options.MinimumPasswordLength)
        {
            throw new InvalidOperationException($"Password must be at least {_options.MinimumPasswordLength} characters.");
        }

        if (_options.RequireUppercase && !password.Any(char.IsUpper))
        {
            throw new InvalidOperationException("Password must include an uppercase letter.");
        }

        if (_options.RequireLowercase && !password.Any(char.IsLower))
        {
            throw new InvalidOperationException("Password must include a lowercase letter.");
        }

        if (_options.RequireDigit && !password.Any(char.IsDigit))
        {
            throw new InvalidOperationException("Password must include a digit.");
        }

        if (_options.RequireSpecialCharacter && password.All(char.IsLetterOrDigit))
        {
            throw new InvalidOperationException("Password must include a special character.");
        }
    }
}
