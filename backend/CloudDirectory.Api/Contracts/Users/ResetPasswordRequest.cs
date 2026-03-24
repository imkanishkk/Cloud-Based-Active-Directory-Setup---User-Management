namespace CloudDirectory.Api.Contracts.Users;

public sealed class ResetPasswordRequest
{
    public string NewPassword { get; init; } = string.Empty;
}
