namespace CloudDirectory.Api.Contracts.Auth;

public sealed class LoginResponse
{
    public bool Succeeded { get; init; }
    public string Message { get; init; } = string.Empty;
    public string? Token { get; init; }
    public bool RequiresMfa { get; init; }
    public int FailedAttemptsRemaining { get; init; }
}
