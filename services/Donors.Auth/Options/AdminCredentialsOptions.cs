namespace Donors.Auth.Options;

public sealed class AdminCredentialsOptions
{
    public string Login { get; init; } = string.Empty;
    public string PasswordHash { get; init; } = string.Empty;
}
